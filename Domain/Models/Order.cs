using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Order
    {
        public int Id { get; set; }
        public Student Student { get; set; }
        [Required]
        public int StudentId { get; set; }
        public ICollection<Course> Courses { get; set; } = new List<Course>();
        [Required, MaxLength(100)]
        public string Country { get; set; }
        [Required, MaxLength(100)]
        public string State { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Payment Payment { get; set; }
    }
}
