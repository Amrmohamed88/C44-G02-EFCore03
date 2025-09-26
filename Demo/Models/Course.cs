using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    internal class Course
    {
        public int CourseId { get; set; }
        public string? CName { get; set; }
        //public ICollection<Student> students { get; set; } = new HashSet<Student>();

        [InverseProperty(nameof(Course))]
        public ICollection<Stud_Crs> studs { get; set; } = new HashSet<Stud_Crs>();
    }
}
