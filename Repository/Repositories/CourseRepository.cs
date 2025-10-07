using Domain.Interfaces;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Repository.DBContext;

namespace Repository.Repositories
{
    public class CourseRepository : BaseRepository<Course>, ICourseRepository
    {
        private readonly AppDBContext _context;

        public CourseRepository(AppDBContext context) : base(context)
        {
            _context = context;
        }
        public async Task<(IEnumerable<Course>, int)> SearchAsync(
      string? name,
      List<string>? categories,
      decimal? minPrice,
      decimal? maxPrice,
      decimal? rating,
      int? minLectures,
      int? maxLectures,
      string? level,
      int pageNumber,
      int pageSize)
        {
            var query = _context.Courses
                .Include(c => c.Category)
                .Include(c => c.Instructor)
                .Include(c => c.Contents)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(c => c.Name.ToLower().Contains(name.ToLower()));

            if (categories != null && categories.Any())
                query = query.Where(c => categories.Contains(c.Category.Name));

            if (minPrice.HasValue)
                query = query.Where(c => c.Cost >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(c => c.Cost <= maxPrice.Value);

            if (rating.HasValue)
                query = query.Where(c => c.Rate >= rating.Value);


            if (minLectures.HasValue || maxLectures.HasValue)
            {
                query = query.Where(c =>
                    c.Contents.Sum(ct => ct.LecturesNumber) >= (minLectures ?? 0) &&
                    c.Contents.Sum(ct => ct.LecturesNumber) <= (maxLectures ?? int.MaxValue));
            }

          
            if (!string.IsNullOrWhiteSpace(level) && Enum.TryParse<Level>(level, true, out var parsedLevel))
            
                query = query.Where(c => c.Level == parsedLevel);

            var totalCount = await query.CountAsync();
            var orderedQuery = query
       .OrderBy(c => c.CreatedAt)
       .AsNoTracking();
            var courses = await orderedQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (courses, totalCount);
        }

        public async Task<Course?> GetCourseWithContentsAsync(int id)
        {
            return await _context.Courses
                .Include(c => c.Contents)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

    }
}

