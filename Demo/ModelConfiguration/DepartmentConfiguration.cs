using Demo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Demo.ModelConfiguration
{
    internal class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> D)
        {
            D.HasKey(D => D.DeptID);
                D.ToTable("DepartmentId");
                D.HasKey(D => D.DeptID);
                D.Property(D => D.DeptID).UseIdentityColumn(10, 10);
                D.Property(D => D.DeotName).HasColumnName("Departmentname").HasColumnType("varchar").HasMaxLength(50)
                .IsRequired(false);
                D.Property(D => D.Dateifceation).IsRequired(false).HasDefaultValueSql("GETDATE()");
                D.Ignore(D => D.Serial);


            #region Using Migration Data Seeding
            D.HasData(
                    new Department() { DeptID = 1, DeotName = "IT", Dateifceation = new DateTime(2025, 11, 12), Serial = 1000 },
                    new Department() { DeptID = 2, DeotName = "HR", Dateifceation = new DateTime(2025, 12, 12), Serial = 2000 },
                    new Department() { DeptID = 3, DeotName = "Payroll", Dateifceation = new DateTime(2025, 12, 12), Serial = 2500 }
                    ); 
            #endregion






        }
    }
}
