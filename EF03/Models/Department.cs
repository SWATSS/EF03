using EF03.Models;

namespace EF03.Models
{
    internal class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime Hiring_Date { get; set; }

        public int Ins_ID { get; set; }
        public Instructor Manager { get; set; }
        public ICollection<Student> Students { get; set; } = new HashSet<Student>();
        public ICollection<Instructor> Instructors { get; set; } = new HashSet<Instructor>();

        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Hiring_Date: {Hiring_Date}, ManagerId: {Ins_ID}";
        }
    }
}
