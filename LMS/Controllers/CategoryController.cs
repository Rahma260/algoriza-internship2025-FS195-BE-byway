using AutoMapper;
using Domain.DTO;
using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Services.Service.Interface;

[Route("api/[controller]")]
[ApiController]
public class CategoryController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICloudinaryService _cloudinaryService;

    public CategoryController(IUnitOfWork unitOfWork, IMapper mapper, ICloudinaryService cloudinaryService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _cloudinaryService = cloudinaryService;
    }

    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll(int page = 1, int pageSize = 10, string? name = null)
    {
        var query = (await _unitOfWork.Categories.GetAllAsync()).AsQueryable();

        if (!string.IsNullOrEmpty(name))
            query = query.Where(x => x.Name.Contains(name));

        var total = query.Count();
        var categories = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        var result = _mapper.Map<IEnumerable<CategoryReadDto>>(categories);
        return Ok(new { total, page, pageSize, data = result });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        if (category == null) return NotFound();

        return Ok(_mapper.Map<CategoryReadDto>(category));
    }
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CategoryCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var category = _mapper.Map<Category>(dto);

        if (dto.Image != null && dto.Image.Length > 0)
        {
            using var ms = new MemoryStream();
            await dto.Image.CopyToAsync(ms);
            var fileBytes = ms.ToArray();

            var (url, publicId) = await _cloudinaryService.UploadFileAsync(fileBytes, dto.Image.FileName, "ByWay/Categories");

            category.ImageUrl = url;
            category.ImagePublicId = publicId;
        }

        await _unitOfWork.Categories.AddAsync(category);
        await _unitOfWork.SaveAsync();

        var result = _mapper.Map<CategoryReadDto>(category);
        return CreatedAtAction(nameof(GetById), new { id = category.Id }, result);
    }
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromForm] CategoryUpdateDto dto)
    {
        if (id != dto.Id) return BadRequest("ID mismatch");

        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        if (category == null) return NotFound();

        _mapper.Map(dto, category);

        if (dto.Image != null && dto.Image.Length > 0)
        {
            if (!string.IsNullOrEmpty(category.ImagePublicId))
                await _cloudinaryService.DeleteFileAsync(category.ImagePublicId);

            using var ms = new MemoryStream();
            await dto.Image.CopyToAsync(ms);
            var fileBytes = ms.ToArray();

            var (url, publicId) = await _cloudinaryService.UploadFileAsync(fileBytes, dto.Image.FileName, "ByWay/Categories");

            category.ImageUrl = url;
            category.ImagePublicId = publicId;
        }

        await _unitOfWork.Categories.UpdateAsync(category);
        await _unitOfWork.SaveAsync();

        return NoContent();
    }


    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        if (category == null) return NotFound();

        if (category.Courses != null && category.Courses.Any())
            return BadRequest("Cannot delete category assigned to courses.");

        if (!string.IsNullOrEmpty(category.ImagePublicId))
            await _cloudinaryService.DeleteFileAsync(category.ImagePublicId);

        await _unitOfWork.Categories.DeleteAsync(category);
        await _unitOfWork.SaveAsync();

        return NoContent();
    }

    [HttpGet("Count")]
    public async Task<IActionResult> Count()
    {
        var count = await _unitOfWork.Categories.CountAsync();
        return Ok(count);
    }

    [HttpGet("TopCategoriesByCourses")]
    public async Task<IActionResult> GetTopCategoriesByCourses(int top = 4)
    {
        var categories = await _unitOfWork.Categories
            .GetAllQueryable()
            .Include(c => c.Courses)
            .ToListAsync();

        var topCategories = categories
            .Select(c => new
            {
                CategoryId = c.Id,
                CategoryName = c.Name,
                ImageUrl = c.ImageUrl,
                CoursesCount = c.Courses.Count
            })
            .OrderByDescending(x => x.CoursesCount)
            .Take(top)
            .ToList();

        return Ok(topCategories);
    }

}
