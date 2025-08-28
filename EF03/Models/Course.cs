using EF03.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF03.Models
{
    internal class Course
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int Duration { get; set; }
        public string? Description { get; set; }
        public int TopicId { get; set; }
        public Topic Topic { get; set; }
        public ICollection<Course_Inst> Instructors { get; set; } = new HashSet<Course_Inst>();
        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Duration: {Duration}, Description: {Description}, Top_Id: {TopicId}";
        }
    }
}
