using EF03.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace EF03.Models
{
    [PrimaryKey(nameof(Stud_Id), nameof(Course_Id))]
    internal class Stud_Course
    {
        [ForeignKey(nameof(Student))]
        public int Stud_Id { get; set; }
        public Student Student { get; set; } = null!;
        [ForeignKey(nameof(Course))]
        public int Course_Id { get; set; }
        public Course Course { get; set; } = null!;

        public decimal Grade { get; set; }

        public override string ToString()
        {
            return $"Student_Id: {Stud_Id}, Course_Id: {Course_Id}, Grade: {Grade}";
        }
    }
}
