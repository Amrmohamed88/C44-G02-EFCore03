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
    internal class EmployeeProjectConfiguration : IEntityTypeConfiguration<EmployeeProject>
    {
        public void Configure(EntityTypeBuilder<EmployeeProject> builder)
        {
            builder.HasKey(ep => ep.EmployeeId);
            builder.HasOne(ep => ep.employeee).WithOne(e => e.employeeProject).
                HasForeignKey<EmployeeProject>(ep => ep.EmployeeId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ep => ep.project).WithMany(p => p.employeeProjects).HasForeignKey
                (ep => ep.ProjectId).OnDelete(DeleteBehavior.Restrict);
           
            
        }
    }
}
