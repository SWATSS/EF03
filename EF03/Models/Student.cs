using EF03.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace EF03.Models
{
    internal class Student
    {
        public int Id { get; set; }
        public string? FName { get; set; }
        public string? LName { get; set; }
        public string? Address { get; set; }
        public int Age { get; set; }
        public int Dep_Id { get; set; }
        public Department Department { get; set; }
        public ICollection<Stud_Course> Courses { get; set; } = new HashSet<Stud_Course>();

        public override string ToString()
        {
            return $"Id: {Id}, Name: {FName} {LName}, Age: {Age}, Address: {Address}, Dept_Id: {Dep_Id}";
        }
    }
}
