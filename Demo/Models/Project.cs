using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    internal class Project
    {
        public int Id { get; set; }
        public string? Pname { get; set; }
        public ICollection<EmployeeProject> employeeProjects = new HashSet<EmployeeProject>();
    }
}
