using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Student : User
    {
        public ICollection<Course> EnrolledCourses { get; set; } = new List<Course>();
        public ICollection<Order>? Orders { get; set; } = new List<Order>();
        public Cart? Cart { get; set; }
    }
}
