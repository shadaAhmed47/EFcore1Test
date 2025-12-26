
using EFcore1.Contexts;
using EFcore1.data;
using EFcore1.Models;
using Microsoft.EntityFrameworkCore;
namespace EFcore1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using CompanyDBContext dBContext = new CompanyDBContext();
            #region test
            //dBContext.Students.AddRange(new Student() { StudentName = "Ali" }, new Student() { StudentName = "Salma" });

            //dBContext.Courses.AddRange(
            //    new Course() { CName = "OOP" },
            //    new Course() { CName = "C++" },
            //    new Course() { CName = "JAVA" }
            //    );
            //dBContext.SaveChanges();

            //var std1 = dBContext.Students.FirstOrDefault(s => s.StdId == 1);
            //var crs1 = dBContext.Courses.FirstOrDefault(c => c.CId == 1);
            //var crs2 = dBContext.Courses.FirstOrDefault(c => c.CId == 2);
            //if (std1 != null && crs1 != null && crs2 != null)
            //{
            //    std1.StudentCourses.Add(new StudentCourse() { CourseName = crs1, Grade = 80 });
            //    std1.StudentCourses.Add(new StudentCourse() { CourseName = crs2, Grade = 90 });
            //}


            #endregion


            //if (!dBContext.Departments.Any())
            //{
            //    dBContext.Departments.AddRange(
            //        new Department {  DeptName = "IT" },
            //        new Department {  DeptName = "HR" },
            //        new Department {  DeptName = "Sales" }
            //    );
            //    dBContext.SaveChanges();
            //}

            //bool dataSeeded = CompanyDBcontextSeed.DataSeeding(dBContext);
            //if (dataSeeded)
            //{
            //    Console.WriteLine("Data Seeded Successfully");
            //}
            //else
            //{
            //    Console.WriteLine("Data hasn't been Seeded");
            //}

            //var department = dBContext.Departments.FirstOrDefault(d => d.Id == 2);
            //Console.WriteLine($"{department.Id} {department.DeptName}");
            //foreach(var emp in department.Employees)
            //{
            //    Console.WriteLine($"{emp.EmpName} {emp.Salary}");
            //}


            var Groups = dBContext.Departments
                 .GroupJoin(
                 dBContext.Employees,
                 (d => d.Id),
                 (e => e.DepId),
                 ((d, employees) => new
                 {
                     department = d,
                     employees
                 })
                 ).SelectMany(item => item.employees.DefaultIfEmpty(), (g, e) => new
                 {
                     DeptName = g.department.DeptName,
                     EmpName = e!= null ? e.EmpName : "not Found"
                 });

            foreach (var item in Groups)
            {
                Console.WriteLine($"{item.DeptName} -> {item.EmpName}");
                
                Console.WriteLine("=============");
            }
        }
    }
}
