using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public enum JobTitle
    {
        [Display(Name = "Fullstack Developer")]
        FullstackDeveloper,
        [Display(Name = "Backend Developer")]
        BackendDeveloper,
        [Display(Name = "Frontend Developer")]
        FrontendDeveloper,
        [Display(Name = "UX/UI Designer")]
        UXUIDesigner

    };
    public class Instructor
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [MinLength(100)]
        public string Description { get; set; }
        [Required]
        public string ImageUrl { get; set; }     
        public string ImagePublicId { get; set; } 
        [Required]
        public JobTitle JobTitle { get; set; }
        [Range(1, 5)]
        public decimal Rate { get; set; }
        public ICollection<Course>? Courses { get; set; } = new List<Course>();
    }
}
