using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EF03.Models
{
    internal class Instructor
    {
        [Key]
        public int InsId { get; set; }

        [Required]
        [StringLength(50)]
        [Column(TypeName = "varchar")]
        public string? Name { get; set; }

        [Column(TypeName = "decimal")]
        public decimal Bonus { get; set; }

        [Column(TypeName = "decimal")]
        public decimal Salary { get; set; }

        [StringLength(100)]
        [Column(TypeName = "varchar")]
        public string? Address { get; set; }

        public int Hour_Rate { get; set; }

        public int? Dept_ID { get; set; }

        [ForeignKey(nameof(Dept_ID))]
        [InverseProperty(nameof(Department.Instructors))]
        public Department Department { get; set; }

        [InverseProperty(nameof(Department.Manager))]
        public Department? ManagedDepartment { get; set; }

        [InverseProperty(nameof(Course_Inst.Instructor))]
        public ICollection<Course_Inst> Courses { get; set; } = new HashSet<Course_Inst>();

        public override string ToString()
        {
            return $"Id: {InsId}, Name: {Name}, Salary: {Salary}, Bonus: {Bonus}, Address: {Address}, Hour_Rate: {Hour_Rate}, Dept_Id: {Dept_ID}";
        }
    }
}
