using AutoMapper;
using Domain.Consts;
using Domain.DTO;
using Domain.DTO.API.DTOs;
using Domain.DTO.API.DTOs.API.DTOs;
using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Services.Service.Interface;
using System.Threading.Tasks;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstructorController : ControllerBase
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICloudinaryService _cloudinaryService;

        public InstructorController(IUnitOfWork unitOfWork, IMapper mapper, ICloudinaryService cloudinaryService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cloudinaryService = cloudinaryService;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll(int page = 1, int pageSize = 5, string? name = null, JobTitle? jobTitle = null)
        {
            var query = (await _unitOfWork.Instructors.GetAllAsync()).AsQueryable();

            if (!string.IsNullOrEmpty(name))
                query = query.Where(x => (x.Name).Contains(name));

            if (jobTitle.HasValue)
                query = query.Where(x => x.JobTitle == jobTitle.Value);

            var total = query.Count();
            var instructors = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var result = _mapper.Map<IEnumerable<InstructorReadDto>>(instructors);

            return Ok(new { total, page, pageSize, data = result });
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var instructor = await _unitOfWork.Instructors.GetByIdAsync(id);
            if (instructor == null) return NotFound();

            return Ok(_mapper.Map<InstructorReadDto>(instructor));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] InstructorCreateDto dto) // 👈 خديها FromForm علشان تقدر تقرأ IFormFile
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var instructor = _mapper.Map<Instructor>(dto);

            if (dto.Image != null && dto.Image.Length > 0)
            {
                using var ms = new MemoryStream();
                await dto.Image.CopyToAsync(ms);
                var fileBytes = ms.ToArray();

                var (url, publicId) = await _cloudinaryService.UploadFileAsync(fileBytes, dto.Image.FileName, "ByWay/Instructors");

                instructor.ImageUrl = url;     
                instructor.ImagePublicId = publicId;
            }

            await _unitOfWork.Instructors.AddAsync(instructor);
            await _unitOfWork.SaveAsync();

            var result = _mapper.Map<InstructorReadDto>(instructor);
            return CreatedAtAction(nameof(GetById), new { id = instructor.Id }, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] InstructorUpdateDto dto)
        {
            if (id != dto.Id) return BadRequest("ID mismatch");

            var instructor = await _unitOfWork.Instructors.GetByIdAsync(id);
            if (instructor == null) return NotFound();

            _mapper.Map(dto, instructor);

            if (dto.Image != null && dto.Image.Length > 0)
            {
                if (!string.IsNullOrEmpty(instructor.ImagePublicId))
                {
                    await _cloudinaryService.DeleteFileAsync(instructor.ImagePublicId);
                }

                using var ms = new MemoryStream();
                await dto.Image.CopyToAsync(ms);
                var fileBytes = ms.ToArray();

                var (url, publicId) = await _cloudinaryService.UploadFileAsync(fileBytes, dto.Image.FileName, "ByWay/Instructors");
                instructor.ImageUrl = url;
                instructor.ImagePublicId = publicId;
            }

            await _unitOfWork.Instructors.UpdateAsync(instructor);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var instructor = await _unitOfWork.Instructors.FindAsync(
                i => i.Id == id,
                new string[] { "Courses" }
            );

            if (instructor == null)
                return NotFound();
            if (instructor.Courses != null && instructor.Courses.Any())
                return BadRequest("Cannot delete instructor assigned to courses.");

            if (!string.IsNullOrEmpty(instructor.ImagePublicId))
            {
                await _cloudinaryService.DeleteFileAsync(instructor.ImagePublicId);
            }

            await _unitOfWork.Instructors.DeleteAsync(instructor);
            await _unitOfWork.SaveAsync();

            return NoContent();
        }

        [HttpGet("Count")]
        public async Task<IActionResult> Count()
        {
            var count = await _unitOfWork.Instructors.CountAsync();
            return Ok(count);
        }
        [HttpGet("CountCourses/{instructorId}")]
        public async Task<IActionResult> CountCourses(int instructorId)
        {
            var count = await _unitOfWork.Courses
                .CountAsync(c => c.InstructorId == instructorId);

            return Ok(count);
        }
        [HttpGet("CountStudents/{instructorId}")]
        public async Task<IActionResult> CountStudents(int instructorId)
        {
            var courses = await _unitOfWork.Courses.GetAllAsync(new string[] { "Students" });

            var totalStudents = courses
                .Where(c => c.InstructorId == instructorId)
                .SelectMany(c => c.Students)
                .Select(s => s.Id)
                .Distinct()
                .Count();

            return Ok(totalStudents);
        }

        [HttpGet("Top10")]
        public async Task<IActionResult> GetTop10()
        {
            var topInstructors = await _unitOfWork.Instructors.GetAllQueryable()
                .OrderByDescending(i => i.Rate)
                .Take(10)
                .ToListAsync();

            var result = _mapper.Map<IEnumerable<InstructorReadDto>>(topInstructors);
            return Ok(result);
        }

    }
}
