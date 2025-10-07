using Domain.Interfaces;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Repository.DBContext;
using Repository.Repositories;

namespace Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDBContext _context;

        public IBaseRepository<Instructor> Instructors { get; private set; }
        public IBaseRepository<Student> Students { get; private set; }
        public IBaseRepository<Cart> Carts { get; private set; }
        public IOrderRepository Orders { get; private set; }
        public ICourseRepository Courses { get; private set; }
        public IBaseRepository<Category> Categories { get; private set; }
        public IBaseRepository<CourseContent> CourseContents { get; private set; }
        public IBaseRepository<Payment> Payments { get; private set; }

        public UnitOfWork(AppDBContext context)
        {
            _context = context;
            Instructors = new BaseRepository<Instructor>(_context);
            Students = new BaseRepository<Student>(_context);
            Carts = new BaseRepository<Cart>(_context);
            Orders = new OrderRepository(_context);
            Courses = new CourseRepository(_context);
            Categories = new BaseRepository<Category>(_context);
            CourseContents = new BaseRepository<CourseContent>(_context);
            Payments = new BaseRepository<Payment>(_context);
        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
