using Domain.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Service.Interface
{
    public interface ICartService
    {
        Task<CartDto> GetCartAsync(int studentId);
        Task AddCourseAsync(int studentId, int courseId);
        Task RemoveCourseAsync(int studentId, int courseId);
        Task ClearCartAsync(int studentId);
      
    }

}
