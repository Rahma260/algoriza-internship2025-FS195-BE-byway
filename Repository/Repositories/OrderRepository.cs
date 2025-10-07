using Domain.Interfaces;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Repository.DBContext;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Repository.Repositories
{
   
    public class OrderRepository : BaseRepository<Order>, IOrderRepository 
    {
        public OrderRepository(AppDBContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Order>> GetStudentOrdersAsync(int studentId)
        {
            return await _context.Orders
                .Where(o => o.StudentId == studentId)
                .Include(o => o.Courses)
                    .ThenInclude(c => c.Instructor)
                .Include(o => o.Payment)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<Order> GetOrderWithDetailsAsync(int orderId)
        {
            return await _context.Orders
                .Include(o => o.Courses)
                    .ThenInclude(c => c.Instructor)
                .Include(o => o.Payment)
                .Include(o => o.Student)
                .FirstOrDefaultAsync(o => o.Id == orderId);
        }
    }
}