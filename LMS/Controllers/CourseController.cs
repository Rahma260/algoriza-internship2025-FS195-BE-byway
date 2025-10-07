using Domain.DTOs;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Service.Services;
using Services.Service.Interface;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _service;

        public CoursesController(ICourseService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
       [FromQuery] string? name,
       [FromQuery] List<string>? categories,     
       [FromQuery] decimal? minPrice,
       [FromQuery] decimal? maxPrice,
       [FromQuery] decimal? rating,
       [FromQuery] int? minLectures,
       [FromQuery] int? maxLectures,
       [FromQuery] string? level,
       [FromQuery] int pageNumber = 1,
       [FromQuery] int pageSize = 5)
        {
            var (data, count) = await _service.GetAllAsync(
                name, categories, minPrice, maxPrice, rating, minLectures, maxLectures, level, pageNumber, pageSize);

            return Ok(new
            {
                TotalCount = count,
                PageNumber = pageNumber,
                PageSize = pageSize,
                Data = data
            });
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var course = await _service.GetByIdAsync(id);
            if (course == null) return NotFound();
            return Ok(course);
        }

        [Authorize(Roles ="Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CourseCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var course = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = course.Id }, course);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] CourseUpdateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            
            var result = await _service.UpdateAsync(id, dto);
            if (!result) return BadRequest("Course cannot be updated.");

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result) return BadRequest("Course cannot be deleted.");

            return NoContent();
        }

        [HttpGet("Count")]
        public async Task<IActionResult> Count()
        {
            var count = await _service.Count();
            return Ok(count);
        }
        [HttpGet("Top10")]
        public async Task<IActionResult> GetTop10()
        {
            var courses = await _service.GetTopCoursesAsync(10);
            return Ok(courses);
        }

    }

}

