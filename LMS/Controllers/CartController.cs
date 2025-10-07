using AutoMapper;
using Domain.DTO;
using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Repository.Repositories;
using System;
using System.Linq;
using System.Threading.Tasks;


namespace YourNamespace.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CartController(IUnitOfWork unitOfWork, IMapper mapper)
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

        // GET: api/Cart
        [HttpGet]
        public async Task<ActionResult<CartDto>> GetCart()
        {
            try
            {
                var studentId = GetCurrentStudentId();

                var cart = await _unitOfWork.Carts.FindAsync(
                    c => c.StudentId == studentId,
                    new string[] { "Courses", "Courses.Instructor" }
                );

                if (cart == null || cart.Courses == null || !cart.Courses.Any())
                {
                    return Ok(new CartDto
                    {
                        StudentId = studentId,
                        SubTotal = 0,
                        Tax = 0,
                        Total = 0,
                        ItemCount = 0
                    });
                }

                var cartDto = _mapper.Map<CartDto>(cart);
               // var cartItem = _mapper.Map<CartItem>(cart);

                // Calculate subtotal
                cartDto.SubTotal = cart.Courses.Sum(c => c.Cost);

                // Calculate 15% tax
                cartDto.Tax = cartDto.SubTotal * 0.15m;

                // Calculate total
                cartDto.Total = cartDto.SubTotal + cartDto.Tax;

                // Set item count
                cartDto.ItemCount = cart.Courses.Count;

                return Ok(cartDto);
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
                    Message = "Error fetching cart",
                    Data = ex.Message
                });
            }
        }

        // POST: api/Cart/add/{courseId}
        [HttpPost("add/{courseId}")]
        public async Task<ActionResult<CartDto>> AddToCart(int courseId)
        {
            try
            {
                var studentId = GetCurrentStudentId();

                var cart = await _unitOfWork.Carts.FindAsync(
                    c => c.StudentId == studentId,
                    new string[] { "Courses" }
                );

                if (cart == null)
                {
                    cart = new Cart { StudentId = studentId };
                    await _unitOfWork.Carts.AddAsync(cart);
                    await _unitOfWork.SaveAsync();

                    // Reload cart with tracking
                    cart = await _unitOfWork.Carts.FindAsync(
                        c => c.StudentId == studentId,
                        new string[] { "Courses" }
                    );
                }
                

                    // Check if student already owns this course
                    var ownedCourses = await _unitOfWork.Orders.FindAllAsync(
                        o => o.StudentId == studentId,
                        new string[] { "Courses" }
                    );

                    var alreadyOwns = ownedCourses
                        .SelectMany(o => o.Courses)
                        .Any(c => c.Id == courseId);

                    if (alreadyOwns)
                    {
                        return BadRequest(new ApiResponseDto
                        {
                            Success = false,
                            Message = "You already own this course and cannot purchase it again."
                        });
                    }
                    var course = await _unitOfWork.Courses.GetByIdAsync(courseId);
                if (course == null)
                {
                    return NotFound(new ApiResponseDto
                    {
                        Success = false,
                        Message = $"Course with ID {courseId} not found."
                    });
                }

                if (cart.Courses.Any(c => c.Id == courseId))
                {
                    return BadRequest(new ApiResponseDto
                    {
                        Success = false,
                        Message = "Course is already in the cart."
                    });
                }

                cart.Courses.Add(course);
                await _unitOfWork.SaveAsync();

                return await GetCart();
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
                    Message = "Error adding course to cart",
                    Data = ex.Message
                });
            }
        }

        // DELETE: api/Cart/remove/{courseId}
        [HttpDelete("remove/{courseId}")]
        public async Task<ActionResult<CartDto>> RemoveFromCart(int courseId)
        {
            try
            {
                var studentId = GetCurrentStudentId();

                var cart = await _unitOfWork.Carts.FindAsync(
                    c => c.StudentId == studentId,
                    new string[] { "Courses" }
                );

                if (cart == null)
                {
                    return NotFound(new ApiResponseDto
                    {
                        Success = false,
                        Message = "Cart not found."
                    });
                }

                var courseToRemove = cart.Courses.FirstOrDefault(c => c.Id == courseId);
                if (courseToRemove == null)
                {
                    return NotFound(new ApiResponseDto
                    {
                        Success = false,
                        Message = $"Course with ID {courseId} not found in cart."
                    });
                }

                cart.Courses.Remove(courseToRemove);
                await _unitOfWork.SaveAsync();

                return await GetCart();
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
                    Message = "Error removing course from cart",
                    Data = ex.Message
                });
            }
        }
    }
}