using Domain.Models;
using Repository.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface ICourseRepository : IBaseRepository<Course>
    {
      Task<(IEnumerable<Course>, int)> SearchAsync(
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
      Task<Course?> GetCourseWithContentsAsync(int id);

    }

}

