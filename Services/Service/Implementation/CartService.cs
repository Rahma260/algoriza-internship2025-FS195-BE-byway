using AutoMapper;
using Domain.DTO;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Repository.DBContext;
using Repository.Repositories;
using Services.Service.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Service.Implementation
{
    public class CartService : ICartService
    {
        private readonly IBaseRepository<Cart> _cartRepo;
        private readonly IBaseRepository<CartItem> _cartItemRepo;
        private readonly IBaseRepository<Course> _courseRepo;
        private readonly IMapper _mapper;
        private readonly AppDBContext _context;

        public CartService(
            IBaseRepository<Cart> cartRepo,
            IBaseRepository<CartItem> cartItemRepo,
            IBaseRepository<Course> courseRepo,
            IMapper mapper,
            AppDBContext context)
        {
            _cartRepo = cartRepo;
            _cartItemRepo = cartItemRepo;
            _courseRepo = courseRepo;
            _mapper = mapper;
            _context = context;
        }

        public Task AddCourseAsync(int studentId, int courseId)
        {
            throw new NotImplementedException();
        }

        public Task ClearCartAsync(int studentId)
        {
            throw new NotImplementedException();
        }

        public Task<CartDto> GetCartAsync(int studentId)
        {
            throw new NotImplementedException();
        }

        public Task RemoveCourseAsync(int studentId, int courseId)
        {
            throw new NotImplementedException();
        }

        //public async Task<CartDto> GetCartAsync(int studentId)
        //{
        //    var cart = await _context.Carts
        //        .Include(c => c.Courses)
        //        .ThenInclude(i => i.Course)
        //        .FirstOrDefaultAsync(c => c.StudentId == studentId);

        //    if (cart == null)
        //        return new CartDto { StudentId = studentId };

        //    return _mapper.Map<CartDto>(cart);
        //}

        //public async Task AddCourseAsync(int studentId, int courseId)
        //{
        //    var cart = await _context.Carts
        //        .Include(c => c.Courses)
        //        .FirstOrDefaultAsync(c => c.StudentId == studentId);

        //    if (cart == null)
        //    {
        //        cart = new Cart { StudentId = studentId };
        //        await _cartRepo.AddAsync(cart);
        //        await _context.SaveChangesAsync();
        //    }

        //    if (!cart.Courses.Any(i => i.CourseId == courseId))
        //    {
        //        var course = await _courseRepo.GetByIdAsync(courseId);
        //        if (course != null)
        //        {
        //            cart.Items.Add(new CartItem
        //            {
        //                CourseId = courseId,
        //                Price = course.Cost
        //            });

        //            await _context.SaveChangesAsync();
        //        }
        //    }
        //}

        //public async Task RemoveCourseAsync(int studentId, int courseId)
        //{
        //    var cart = await _context.Carts
        //        .Include(c => c.Items)
        //        .FirstOrDefaultAsync(c => c.StudentId == studentId);

        //    if (cart == null) return;

        //    var item = cart.Items.FirstOrDefault(i => i.CourseId == courseId);
        //    if (item != null)
        //    {
        //        cart.Items.Remove(item);
        //        await _context.SaveChangesAsync();
        //    }
        //}

        //public async Task ClearCartAsync(int studentId)
        //{
        //    var cart = await _context.Carts
        //        .Include(c => c.Items)
        //        .FirstOrDefaultAsync(c => c.StudentId == studentId);

        //    if (cart != null)
        //    {
        //        _context.CartItems.RemoveRange(cart.Items);
        //        await _context.SaveChangesAsync();
        //    }
        //}
    }

}
