using AutoMapper;
using Domain.DTO;
using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles ="Student")]
public class OrderController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public OrderController(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    private int GetCurrentStudentId()
    {
        var uidClaim = User.FindFirst("uid")?.Value;
        if (string.IsNullOrEmpty(uidClaim) || !int.TryParse(uidClaim, out var studentId))
        {
            throw new UnauthorizedAccessException("Unable to retrieve student ID from authentication context.");
        }
        return studentId;
    }

    private async Task<List<int>> GetOwnedCourseIdsAsync(int studentId)
    {
        var orders = await _unitOfWork.Orders.FindAllAsync(
            o => o.StudentId == studentId,
            new string[] { "Courses" }
        );

        return orders.SelectMany(o => o.Courses)
                    .Select(c => c.Id)
                    .Distinct()
                    .ToList();
    }

    [HttpPost("Checkout")]
    public async Task<ActionResult<CheckoutResponseDto>> Checkout([FromBody] CreateOrderDto createOrderDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponseDto
                {
                    Success = false,
                    Message = "Validation failed",
                    Data = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))
                });
            }

            var studentId = GetCurrentStudentId();

            if (createOrderDto.Payment.Method == PaymentMethod.Credit)
            {
                if ( string.IsNullOrWhiteSpace(createOrderDto.Payment.CardName))
                {
                    return BadRequest(new ApiResponseDto
                    {
                        Success = false,
                        Message = "Card name is required for credit card payment"
                    });
                }

                if (string.IsNullOrWhiteSpace(createOrderDto.Payment.CardNumber))
                {
                    return BadRequest(new ApiResponseDto
                    {
                        Success = false,
                        Message = "Card number is required for credit card payment"
                    });
                }

                if (!createOrderDto.Payment.ExpiryDate.HasValue)
                {
                    return BadRequest(new ApiResponseDto
                    {
                        Success = false,
                        Message = "Expiry date is required for credit card payment"
                    });
                }

                // Check if card is not expired
                if (createOrderDto.Payment.ExpiryDate.Value < DateOnly.FromDateTime(DateTime.Now))
                {
                    return BadRequest(new ApiResponseDto
                    {
                        Success = false,
                        Message = "Card has expired"
                    });
                }

                if (!createOrderDto.Payment.CVV.HasValue)
                {
                    return BadRequest(new ApiResponseDto
                    {
                        Success = false,
                        Message = "CVV is required for credit card payment"
                    });
                }
            }

            var cart = await _unitOfWork.Carts.FindAsync(
                c => c.StudentId == studentId,
                new string[] { "Courses" }
            );

            if (cart == null || cart.Courses == null || !cart.Courses.Any())
            {
                return BadRequest(new ApiResponseDto
                {
                    Success = false,
                    Message = "Cart is empty"
                });
            }

            var ownedCourseIds = await GetOwnedCourseIdsAsync(studentId);
            var coursesInCart = cart.Courses.ToList();
            var alreadyOwnedCourses = coursesInCart.Where(c => ownedCourseIds.Contains(c.Id)).ToList();

            if (alreadyOwnedCourses.Any())
            {
                var ownedCourseNames = string.Join(", ", alreadyOwnedCourses.Select(c => c.Name));
                return BadRequest(new ApiResponseDto
                {
                    Success = false,
                    Message = $"You already own the following courses: {ownedCourseNames}. Please remove them from your cart."
                });
            }

            var subtotal = cart.Courses.Sum(c => c.Cost);
            var tax = subtotal * 0.15m;
            var total = subtotal + tax;

            var order = new Order
            {
                StudentId = studentId,
                Country = createOrderDto.Country,
                State = createOrderDto.State,
                CreatedAt = DateTime.UtcNow,
                Courses = cart.Courses.ToList() 
            };

            await _unitOfWork.Orders.AddAsync(order);
            await _unitOfWork.SaveAsync(); 

            var payment = _mapper.Map<Payment>(createOrderDto.Payment);
            payment.OrderId = order.Id;

            await _unitOfWork.Payments.AddAsync(payment);

            foreach (var course in order.Courses)
            {
                var dbCourse = await _unitOfWork.Courses.GetByIdAsync(course.Id);
                var student = await _unitOfWork.Students.GetByIdAsync(studentId);

                if (dbCourse != null && student != null)
                {
                    if (!dbCourse.Students.Any(s => s.Id == studentId))
                    {
                        dbCourse.Students.Add(student);
                    }
                }
            }
            cart.Courses.Clear();


            await _unitOfWork.SaveAsync();

            return Ok(new CheckoutResponseDto
            {
                Success = true,
                Message = "Order placed successfully!",
                OrderId = order.Id,
                TotalAmount = total,
                CoursesCount = order.Courses.Count
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new ApiResponseDto
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponseDto
            {
                Success = false,
                Message = "Error processing checkout",
                Data = ex.Message
            });
        }
    }

    [HttpGet("MyOrders")]
    public async Task<ActionResult<List<OrderDto>>> GetMyOrders()
    {
        try
        {
            var studentId = GetCurrentStudentId();

            var orders = await _unitOfWork.Orders.GetStudentOrdersAsync(studentId);
            var orderDtos = _mapper.Map<List<OrderDto>>(orders);

            return Ok(orderDtos);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new ApiResponseDto
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponseDto
            {
                Success = false,
                Message = "Error fetching orders",
                Data = ex.Message
            });
        }
    }

    [HttpGet("{orderId}")]
    public async Task<ActionResult<OrderDto>> GetOrderById(int orderId)
    {
        try
        {
            var studentId = GetCurrentStudentId();

            var order = await _unitOfWork.Orders.GetOrderWithDetailsAsync(orderId);

            if (order == null)
            {
                return NotFound(new ApiResponseDto
                {
                    Success = false,
                    Message = "Order not found"
                });
            }

            if (order.StudentId != studentId)
            {
                return Forbid();
            }

            var orderDto = _mapper.Map<OrderDto>(order);

            return Ok(orderDto);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new ApiResponseDto
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponseDto
            {
                Success = false,
                Message = "Error fetching order",
                Data = ex.Message
            });
        }
    }

    //[HttpGet("OwnsCourse/{courseId}")]
    //public async Task<ActionResult<bool>> CheckIfOwnsCourse(int courseId)
    //{
    //    try
    //    {
    //        var studentId = GetCurrentStudentId();
    //        var ownedCourseIds = await GetOwnedCourseIdsAsync(studentId);

    //        return Ok(new ApiResponseDto
    //        {
    //            Success = true,
    //            Data = ownedCourseIds.Contains(courseId)
    //        });
    //    }
    //    catch (UnauthorizedAccessException ex)
    //    {
    //        return Unauthorized(new ApiResponseDto
    //        {
    //            Success = false,
    //            Message = ex.Message
    //        });
    //    }
    //    catch (Exception ex)
    //    {
    //        return StatusCode(500, new ApiResponseDto
    //        {
    //            Success = false,
    //            Message = "Error checking course ownership",
    //            Data = ex.Message
    //        });
    //    }
    
}