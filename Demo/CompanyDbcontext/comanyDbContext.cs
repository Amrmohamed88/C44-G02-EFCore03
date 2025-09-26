using Demo.ModelConfiguration;
using Demo.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.CompanyDbcontext
{
    public class comanyDbContext : DbContext
    {
        public comanyDbContext() : base()
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=Companytestsession03;Trusted_Connection=True;TrustServerCertificate=True");

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Employee Entity
            modelBuilder.Entity<Employee>().ToTable("EmployessTable");
            modelBuilder.Entity<Employee>().HasKey(E => E.EmpId);
            modelBuilder.Entity<Employee>().Property(E => E.EmpId).UseIdentityColumn(10, 10);
            modelBuilder.Entity<Employee>().Property(E => E.EmpName).HasColumnName("EmployeeName").HasColumnType("varchar");
            modelBuilder.Entity<Employee>().Property(E => E.Salary).HasPrecision(10, 2);
            modelBuilder.Entity<Employee>().ToTable(E => E.HasCheckConstraint("check emp age range ", "[Age] Between 22 and 40"));
            modelBuilder.Entity<Employee>().Property(E => E.Email).IsRequired();
            modelBuilder.Entity<Employee>().Ignore(E => E.UserName);
            #endregion
            modelBuilder.ApplyConfiguration(new DepartmentConfiguration());
            // modelBuilder.ApplyConfiguration<Employee>(new EmployeeConfiguration());
            //modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());


            #region  ✅ علاقة 1:1 بين Employee و Department (Manager)
            modelBuilder.Entity<Department>().HasOne(D => D.Manager).WithOne(E => E.MangedDepartment)
                   .HasForeignKey<Department>(D => D.DeptMangerId).OnDelete(DeleteBehavior.Restrict);

            #endregion
            //modelBuilder.Entity<Employee>().HasOne<Department>().WithOne()
            //.HasForeignKey<Department>(D => D.DeptMangerId); // مايسمحش بمسح الـ Department لو فيه Employees مربوطين بيه

            //  modelBuilder.Entity<Address>().ToTable("DepartmentId").HasKey(A=> A.EmpId);
            // modelBuilder.Entity<Employee>().HasOne(E => E.address).WithOne(A => A.employee)
            // .HasForeignKey<Address>(A => A.EmpId);

            //modelBuilder.Entity<Employee>().OwnsOne(E => E.address);

            modelBuilder.Entity<Stud_Crs>().HasKey(sc => new { sc.StudentId, sc.CourseId });




        }


         DbSet<Employee> employees { get; set; }
        // DbSet<Department> departments { get; set; }

         DbSet<Student> Students { get; set; }
         DbSet<Course> Courses { get; set; }
    }
}
