using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmnetEFCore02.Data.Models
{
    public class Course
    {
        public int Id { get; set; }
        [Required]
        public int Duration { get; set; }
        [Required]
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        [InverseProperty(nameof(Topic.Courses))]
        [ForeignKey(nameof(Topic))]
        public int Topic_ID { get; set; }
        public required Topic Topic { get; set; }
        [InverseProperty(nameof(Stud_Course.Course))]
        public ICollection<Stud_Course> Stud_Courses { get; set; } = new HashSet<Stud_Course>();
        [InverseProperty(nameof(Course_Inst.Course))]
        public ICollection<Course_Inst> Course_Insts { get; set; } = new HashSet<Course_Inst>();
    }
}
