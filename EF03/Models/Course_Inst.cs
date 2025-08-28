using EF03.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace EF03.Models
{
    [PrimaryKey(nameof(Inst_Id), nameof(Course_Id))]
    internal class Course_Inst
    {
        [ForeignKey(nameof(Course))]
        public int Course_Id { get; set; }
        public Course Course { get; set; }
        [ForeignKey(nameof(Instructor))]
        public int Inst_Id { get; set; }
        public Instructor Instructor { get; set; }

        public int Evaluate { get; set; }

        public override string ToString()
        {
            return $"Course_Id: {Course_Id}, Inst_Id: {Inst_Id}, Evaluate: {Evaluate}";
        }
    }
}
