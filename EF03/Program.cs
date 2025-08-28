using EF03.Contexts;
using EF03.Models;
using System;
using System.Linq;

namespace EF03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new ITIDbContext();
            #region MyRegion

            //Console.WriteLine("=== Adding data ===");
            //context.Database.EnsureDeleted();
            //context.Database.EnsureCreated();

            //var t1 = new Topic { Name = "Programming" };
            //var t2 = new Topic { Name = "Databases" };
            //context.Topics.AddRange(t1, t2);
            //context.SaveChanges();
            //Console.WriteLine("Topics added.");

            //var c1 = new Course { Name = "C# Basics", Description = "Intro to C#", Duration = 40, TopicId = t1.Id };
            //var c2 = new Course { Name = "SQL Server", Description = "Intro to Databases", Duration = 30, TopicId = t2.Id };
            //context.Courses.AddRange(c1, c2);
            //context.SaveChanges();
            //Console.WriteLine("Courses added.");

            //var inst1 = new Instructor { Name = "Ali", Salary = 8000, Bonus = 500, Address = "Cairo", Hour_Rate = 200 };
            //var inst2 = new Instructor { Name = "Mona", Salary = 7500, Bonus = 600, Address = "Alex", Hour_Rate = 180 };
            //context.Instructors.AddRange(inst1, inst2);
            //context.SaveChanges();
            //Console.WriteLine("Instructors added.");

            //var dep1 = new Department { Name = "Computer Science", Hiring_Date = DateTime.Now, Ins_ID = inst1.InsId };
            //var dep2 = new Department { Name = "Information Systems", Hiring_Date = DateTime.Now, Ins_ID = inst2.InsId };
            //context.Departments.AddRange(dep1, dep2);
            //context.SaveChanges();
            //Console.WriteLine("Departments added.");

            //var s1 = new Student { FName = "Ahmed", LName = "Mohamed", Age = 20, Address = "Obour", Dep_Id = dep1.Id };
            //var s2 = new Student { FName = "Sara", LName = "Ali", Age = 21, Address = "Nasr City", Dep_Id = dep2.Id };
            //context.Students.AddRange(s1, s2);
            //context.SaveChanges();
            //Console.WriteLine("Students added.");

            //Console.WriteLine();
            //Console.WriteLine("=== Displaying All Data ===");
            //foreach (var t in context.Topics.ToList())
            //    Console.WriteLine(t);

            //foreach (var c in context.Courses.ToList())
            //    Console.WriteLine(c);

            //foreach (var i in context.Instructors.ToList())
            //    Console.WriteLine(i);

            //foreach (var d in context.Departments.ToList())
            //    Console.WriteLine(d);

            //foreach (var s in context.Students.ToList())
            //    Console.WriteLine($"Student: {s}");

            //Console.WriteLine();
            //Console.WriteLine("=== Updating Data ===");

            //var topicToUpdate = context.Topics.FirstOrDefault(t => t.Name == "Programming");
            //if (topicToUpdate != null)
            //{
            //    topicToUpdate.Name = "Advanced Programming";
            //    context.SaveChanges();
            //    Console.WriteLine($"Topic updated to: {topicToUpdate.Name}");
            //}

            //var courseToUpdate = context.Courses.FirstOrDefault(c => c.Name == "C# Basics");
            //if (courseToUpdate != null)
            //{
            //    courseToUpdate.Duration = 45;
            //    context.SaveChanges();
            //    Console.WriteLine($"Course {courseToUpdate.Name} duration updated to {courseToUpdate.Duration}");
            //}

            //var instructorToUpdate = context.Instructors.FirstOrDefault(i => i.Name == "Ali");
            //if (instructorToUpdate != null)
            //{
            //    instructorToUpdate.Salary = 9000;
            //    context.SaveChanges();
            //    Console.WriteLine($"Instructor {instructorToUpdate.Name} salary updated to {instructorToUpdate.Salary}");
            //}

            //var departmentToUpdate = context.Departments.FirstOrDefault(d => d.Name == "Computer Science");
            //if (departmentToUpdate != null)
            //{
            //    departmentToUpdate.Name = "CS Department";
            //    context.SaveChanges();
            //    Console.WriteLine($"Department updated to {departmentToUpdate.Name}");
            //}

            //var studentToUpdate = context.Students.FirstOrDefault(s => s.FName == "Ahmed");
            //if (studentToUpdate != null)
            //{
            //    studentToUpdate.Address = "Cairo";
            //    context.SaveChanges();
            //    Console.WriteLine($"Student {studentToUpdate.FName} address updated to {studentToUpdate.Address}");
            //}

            //Console.WriteLine();
            //Console.WriteLine("=== Deleting Data ===");

            //var topicToDelete = context.Topics.FirstOrDefault(t => t.Name == "Databases");
            //if (topicToDelete != null)
            //{
            //    context.Topics.Remove(topicToDelete);
            //    context.SaveChanges();
            //    Console.WriteLine($"Topic {topicToDelete.Name} deleted");
            //}

            //var courseToDelete = context.Courses.FirstOrDefault(c => c.Name == "SQL Server");
            //if (courseToDelete != null)
            //{
            //    context.Courses.Remove(courseToDelete);
            //    context.SaveChanges();
            //    Console.WriteLine($"Course {courseToDelete.Name} deleted");
            //}

            //var instructorToDelete = context.Instructors.FirstOrDefault(i => i.Name == "Mona");
            //if (instructorToDelete != null)
            //{
            //    context.Instructors.Remove(instructorToDelete);
            //    context.SaveChanges();
            //    Console.WriteLine($"Instructor {instructorToDelete.Name} deleted");
            //}

            //var departmentToDelete = context.Departments.FirstOrDefault(d => d.Name == "Information Systems");
            //if (departmentToDelete != null)
            //{
            //    context.Departments.Remove(departmentToDelete);
            //    context.SaveChanges();
            //    Console.WriteLine($"Department {departmentToDelete.Name} deleted");
            //}

            //var studentToDelete = context.Students.FirstOrDefault(s => s.FName == "Sara");
            //if (studentToDelete != null)
            //{
            //    context.Students.Remove(studentToDelete);
            //    context.SaveChanges();
            //    Console.WriteLine($"Student {studentToDelete.FName} deleted");
            //}
            //Console.WriteLine();
            //Console.WriteLine("=== Displaying Data (After Del) ===");
            //Console.WriteLine();
            //Console.WriteLine("= Topics =");
            //foreach (var t in context.Topics.ToList())
            //    Console.WriteLine(t);
            //Console.WriteLine();
            //Console.WriteLine("= Courses =");
            //foreach (var c in context.Courses.ToList())
            //    Console.WriteLine(c);
            //Console.WriteLine();
            //Console.WriteLine("= Instructors =");
            //foreach (var c in context.Instructors.ToList())
            //    Console.WriteLine(c); 
            #endregion
        }
    }
}
