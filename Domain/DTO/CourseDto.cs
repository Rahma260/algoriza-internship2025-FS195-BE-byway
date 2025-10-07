using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTOs
{
    public class CourseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public int CategoryId { get; set; }
        public int TotalHours { get; set; }
        public string Description { get; set; }
        public string Certification { get; set; }
        public int Cost { get; set; }
        public string Level { get; set; }
        public decimal Rate { get; set; }
        public int InstructorId { get; set; }
        public List<CourseContentDto> Contents { get; set; }

    }
    public class CourseContentDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int LecturesNumber { get; set; }
        public int Time { get; set; }
    }

    public class CourseCreateDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Required]
        public IFormFile Image { get; set; }
        [Required]
        public int CategoryId { get; set; }
        public int TotalHours { get; set; }
        [Required, MinLength(100)]
        public string Description { get; set; }
        [Required, MinLength(100)]
        public string Certification { get; set; }
        [Required, Range(0, int.MaxValue)]
        public int Cost { get; set; }
        public int Level { get; set; }
        [Range(1, 5)]
        public decimal Rate { get; set; }
        [Required]
        public int InstructorId { get; set; }
        public List<CourseContentCreateDto> Contents { get; set; }

    }
    public class CourseContentCreateDto
    {
        public string Name { get; set; }
        public int LecturesNumber { get; set; }
        public int Time { get; set; }
    }
    public class CourseContentUpdateDto
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public int LecturesNumber { get; set; }
        public int Time { get; set; }
    }
    public class CourseUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        public IFormFile? Image { get; set; }

        [Required]
        public int CategoryId { get; set; }

        public int TotalHours { get; set; }

        [Required, MinLength(100)]
        public string Description { get; set; }

        [Required, MinLength(100)]
        public string Certification { get; set; }

        [Required, Range(0, int.MaxValue)]
        public int Cost { get; set; }

        public int Level { get; set; }

        [Range(1, 5)]
        public decimal Rate { get; set; }

        [Required]
        public int InstructorId { get; set; }

        public List<CourseContentUpdateDto> Contents { get; set; }
    }
   
}
