using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmnetEFCore02.Data.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FName { get; set; } = null!;
        public string LName { get; set; } = null!;
        public string? Address { get; set; }
        public int Age { get; set; }
        [ForeignKey(nameof(Department))]
        public int Dept_ID { get; set; }
        [InverseProperty(nameof(Department.Students))]
        public Department Department { get; set; } = null!;
        [InverseProperty(nameof(Stud_Course.Student))]
        public ICollection<Stud_Course> Stud_Courses { get; set; } = new HashSet<Stud_Course>();
    }
}
