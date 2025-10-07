using Domain.DTOs;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Service.Interface
{
    public interface ICourseService
    {
        Task<(IEnumerable<CourseDto>, int)> GetAllAsync(
     string? name,
     List<string>? categories,
     decimal? minPrice,
     decimal? maxPrice,
     decimal? rating,
     int? minLectures,
     int? maxLectures,
     string? level,
     int pageNumber,
     int pageSize);
        Task<CourseDto?> GetByIdAsync(int id);
        Task<CourseDto> CreateAsync(CourseCreateDto dto);
        Task<bool> UpdateAsync(int id, CourseUpdateDto dto);
        Task<bool> DeleteAsync(int id);
        Task<int> Count();
        Task<IEnumerable<CourseDto>> GetTopCoursesAsync(int count);

    }
}
