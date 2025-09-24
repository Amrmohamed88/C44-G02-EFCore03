using Demo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.ModelConfiguration
{
    internal class EmployeeCarConfigruation : IEntityTypeConfiguration<EmployeeCar>
    {
        public void Configure(EntityTypeBuilder<EmployeeCar> builder)
        {
            #region ONE - ONE (OPATIONAL) REALATIONSHIP EEmployeecar
            builder.HasOne(ec => ec.employee).WithOne().HasForeignKey<EmployeeCar>(ec => ec.EmployeeId);
            builder.HasOne(ec => ec.car).WithOne().HasForeignKey<EmployeeCar>(ec => ec.CarId);
            builder.HasKey(ec => ec.EmployeeId); 
            #endregion
        }
    }
}
