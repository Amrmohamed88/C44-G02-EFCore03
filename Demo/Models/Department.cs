using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    internal class Department
    {
        public int DeptID { get; set; }
        public string? DeotName { get; set; }
        public DateTime? Dateifceation { get; set; }
        public int Serial { get; set; }
        [ForeignKey(nameof(Manager))]
        public  int?  DeptMangerId { get; set; }
        public Employee Manager  { get; set; } = null!;

    }
}
