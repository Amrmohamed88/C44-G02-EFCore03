using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    internal class EmployeeCar
    {
        public int EmployeeId { get; set; }
        public Employee employee { get; set; }
        public int CarId { get; set; }
        public Car car { get; set; }
    }
}
