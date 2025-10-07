using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Required]
        public string ImageUrl { get; set; }   
        public string? ImagePublicId { get; set; }
        public ICollection<Course> Courses{ get; set; } = new List<Course>();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
