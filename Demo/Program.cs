using Demo.CompanyDbcontext;
using Demo.Models;

namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ////var numbers = new[] { 1, 2, 3 };
            ////var words = new[] { "one", "two", "three" };


            ////var joined = numbers.Join(words,
            ////    num => num,
            ////    word => word.Length,
            ////    (num, word) => new { num, word });



            #region Many - Many relationship 

            //using comanyDbContext dbContext = new comanyDbContext();
            //dbContext.Students.Add(new Models.Student()
            //    {
            //     SName = "Amr"

            //    });

            //dbContext.Courses.AddRange(new Models.Course()
            //{
            //    CName = "ASP.NET", 

            //});
            //dbContext.Courses.AddRange(new Models.Course()
            //{
            //    CName = "C#", 

            //});

            //dbContext.SaveChanges();


            //var student01 = dbContext.Students.FirstOrDefault(s => s.StudentId == 1);

            //var course01 = dbContext.Courses.FirstOrDefault(c => c.CourseId == 2);

            //if (student01 is not null && course01 is not null)
            //{
            //    student01.courses.Add(course01);

            //}

            //dbContext.SaveChanges();
            #endregion
            #region Manual Data Seeding 

            //using comanyDbContext dbContext = new comanyDbContext();
            //List<Project> projects = new List<Project>()
            //{
            //    new Project () {Pname = "p01"},
            //    new Project () {Pname = "p02"},
            //    new Project () {Pname = "p03"},
            //    new Project () {Pname = "p04"},
            //};

            //if (!dbContext.Set<Project>().Any())
            //{
            //    dbContext.Set<Project>().AddRange(projects);

            //    dbContext.SaveChanges();
            //}


            #endregion

            #region Dynamic Data Seed

            //comanyDbContext dbContext = new comanyDbContext();
            //bool flag =CompanyDbcontextSeeding.Dataseeding(dbContext);

            //if (flag)
            //{
            //    Console.WriteLine("succes");
            //}

            //else 
            //{
            //    Console.WriteLine("faild");
            //}



            #endregion




        }
    }
}
