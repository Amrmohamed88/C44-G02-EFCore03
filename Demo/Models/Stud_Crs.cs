using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    internal class Stud_Crs
    {
        public int StudentId { get; set; }
        //  [InverseProperty (nameof(Student))]
        public Student student { get; set; } = null!;
        public int CourseId { get; set; }

        //[InverseProperty (nameof(Course))]
        public Course course { get; set; } = null!;
        public int Grade { get; set; }
    }
}
