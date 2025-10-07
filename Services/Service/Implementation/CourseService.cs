using AutoMapper;
using Domain.DTOs;
using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Services.Service.Interface;

namespace Service.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _repo;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinaryService;

        public CourseService(ICourseRepository repo, IMapper mapper, IUnitOfWork unitOfWork, ICloudinaryService cloudinaryService)
        {
            _repo = repo;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<(IEnumerable<CourseDto>, int)> GetAllAsync(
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
            var (courses, count) = await _repo.SearchAsync(
                name, categories, minPrice, maxPrice, rating, minLectures, maxLectures, level, pageNumber, pageSize);

            return (_mapper.Map<IEnumerable<CourseDto>>(courses), count);
        }

        public async Task<CourseDto?> GetByIdAsync(int id)
        {
            var course = await _unitOfWork.Courses.GetAllQueryable()
                .Include(c => c.Contents)
                .FirstOrDefaultAsync(c => c.Id == id);

            return course == null ? null : _mapper.Map<CourseDto>(course);
        }

        public async Task<CourseDto> CreateAsync(CourseCreateDto dto)
        {
            var course = _mapper.Map<Course>(dto);

            if (course.Contents != null && course.Contents.Any())
            {
                foreach (var content in course.Contents)
                {
                    content.Course = course; 
                }
            }

            if (dto.Image != null && dto.Image.Length > 0)
            {
                using var ms = new MemoryStream();
                await dto.Image.CopyToAsync(ms);
                var fileBytes = ms.ToArray();

                var (url, publicId) = await _cloudinaryService.UploadFileAsync(fileBytes, dto.Image.FileName, "ByWay/Courses");
                course.ImageUrl = url;
                course.ImagePublicId = publicId;
            }

            await _repo.AddAsync(course);
            await _unitOfWork.SaveAsync();

            var createdCourse = await _unitOfWork.Courses.GetCourseWithContentsAsync(course.Id);
            return _mapper.Map<CourseDto>(createdCourse);

        }


        public async Task<bool> UpdateAsync(int id, CourseUpdateDto dto)
        {
            var course = await _unitOfWork.Courses.GetAllQueryable()
                .Include(c => c.Contents)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null) return false;

            course.Name = dto.Name;
            course.CategoryId = dto.CategoryId;
            course.TotalHours = dto.TotalHours;
            course.Description = dto.Description;
            course.Certification = dto.Certification;
            course.Cost = dto.Cost;
            course.Level = (Level)dto.Level;
            course.Rate = dto.Rate;
            course.InstructorId = dto.InstructorId;

            if (dto.Image != null && dto.Image.Length > 0)
            {
  
                if (!string.IsNullOrEmpty(course.ImagePublicId))
                    await _cloudinaryService.DeleteFileAsync(course.ImagePublicId);

                using var ms = new MemoryStream();
                await dto.Image.CopyToAsync(ms);
                var fileBytes = ms.ToArray();

                var (url, publicId) = await _cloudinaryService.UploadFileAsync(
                    fileBytes,
                    dto.Image.FileName,
                    "ByWay/Courses"
                );

                course.ImageUrl = url;
                course.ImagePublicId = publicId;
            }

           
            if (dto.Contents != null && dto.Contents.Any())
            {
                
                var existingContentIds = course.Contents.Select(c => c.Id).ToList();
                var incomingContentIds = dto.Contents
                    .Where(c => c.Id.HasValue)
                    .Select(c => c.Id.Value)
                    .ToList();

                
                var contentsToRemove = course.Contents
                    .Where(c => !incomingContentIds.Contains(c.Id))
                    .ToList();

                foreach (var content in contentsToRemove)
                {
                    course.Contents.Remove(content);
                }

                foreach (var contentDto in dto.Contents)
                {
                    if (contentDto.Id.HasValue && contentDto.Id.Value > 0)
                    {
                       
                        var existingContent = course.Contents
                            .FirstOrDefault(c => c.Id == contentDto.Id.Value);

                        if (existingContent != null)
                        {
                            existingContent.Name = contentDto.Name;
                            existingContent.LecturesNumber = contentDto.LecturesNumber;
                            existingContent.Time = contentDto.Time;
                        }
                    }
                    else
                    {
                        
                        var newContent = new CourseContent
                        {
                            Name = contentDto.Name,
                            LecturesNumber = contentDto.LecturesNumber,
                            Time = contentDto.Time,
                            CourseId = course.Id
                        };
                        course.Contents.Add(newContent);
                    }
                }
            }

            await _repo.UpdateAsync(course);
            await _unitOfWork.SaveAsync();
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var course = await _repo.GetByIdAsync(id);
            if (course == null || (course.Students?.Any() ?? false)) return false;
            var hasStudents = await _unitOfWork.Students
               .GetAllQueryable()
              .AnyAsync(s => s.EnrolledCourses.Any(c => c.Id == id));

            if (hasStudents)
            {
                return false;
            }
            if (!string.IsNullOrEmpty(course.ImagePublicId))
                await _cloudinaryService.DeleteFileAsync(course.ImagePublicId);

            await _repo.DeleteAsync(course);
            await _unitOfWork.SaveAsync();
            return true;
        }
        public async Task<int> Count()
        {
            var count = await _unitOfWork.Courses.CountAsync();
            return count;
        }
        public async Task<IEnumerable<CourseDto>> GetTopCoursesAsync(int count)
        {
            var topCourses = await _unitOfWork.Courses.GetAllQueryable()
                .Include(c => c.Instructor)
                .Include(c => c.Category)
                .OrderByDescending(c => c.Rate)
                .Take(count)
                .ToListAsync();

            return _mapper.Map<IEnumerable<CourseDto>>(topCourses);
        }

    }

}
