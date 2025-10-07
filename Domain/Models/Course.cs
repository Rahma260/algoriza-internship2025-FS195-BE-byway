using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public enum Level
    {
        AllLevels,
        Beginner,
        Intermediate,
        Expert
    }
    public class Course
    {
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; }
        public string ImageUrl { get; set; }    
        public string? ImagePublicId { get; set; } 
        [Required]
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public int TotalHours { get; set; }

        [Required, MinLength(100)]
        public string Description { get; set; }
        [Required, MinLength(100)]
        public string Certification { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        [Required, Range(0, int.MaxValue)]
        public decimal Cost { get; set; }
        public Level Level { get; set; }
        [Range(1, 5)]
        public decimal Rate { get; set; }
        public int InstructorId { get; set; }
        public Instructor Instructor { get; set; }
        public ICollection<Student>? Students { get; set; } = new List<Student>();
        public ICollection<CourseContent> Contents { get; set; } = new List<CourseContent>();
        public ICollection<Cart> Carts { get; set; } = new List<Cart>();
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
