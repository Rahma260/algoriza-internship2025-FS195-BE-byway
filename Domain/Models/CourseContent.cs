using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class CourseContent
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int LecturesNumber { get; set; }
        public int Time { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; }

    }
}
