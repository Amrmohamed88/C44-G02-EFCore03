using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    internal class EmployeeProject
    {
        //[Key]
        //[ForeignKey(nameof(Employee))]
        public int EmployeeId { get; set; }
        //[InverseProperty(nameof(Employee.employeeProject))]
        public Employee employeee { get; set; } = null!;

        //[ForeignKey(nameof(Project))]
        public int ProjectId { get; set; }

       // [InverseProperty(nameof(Project.employeeProjects))]
        public Project project { get; set; } = null!;
    }
}
