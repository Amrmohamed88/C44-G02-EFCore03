using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    internal class Student
    {
        public int StudentId { get; set; }

        public string? SName { get; set; }
        //public ICollection<Course> courses { get; set; } = new HashSet<Course>();


        // navagation prop 

        [InverseProperty(nameof(Student))]
        public ICollection<Stud_Crs> studs { get; set; } = new HashSet<Stud_Crs>();


    }
}
