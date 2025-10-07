using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Cart
    {
        public int Id { get; set; }
        public Student Student { get; set; }
        [Required]
        public int StudentId { get; set; }
        public ICollection<Course> Courses { get; set; } = new List<Course>();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
