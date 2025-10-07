using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Threading.Tasks;
using Repository.Repositories;
using Domain.Models;

namespace Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IBaseRepository<Instructor> Instructors { get; }
        IBaseRepository<Student> Students { get; }
        IBaseRepository<Cart> Carts { get; }
        IOrderRepository Orders { get; }
        ICourseRepository Courses { get; }
        IBaseRepository<Category> Categories { get; }
        IBaseRepository<CourseContent> CourseContents { get; }
        IBaseRepository<Payment> Payments { get; }

        Task<int> SaveAsync();
    }
}
