using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmnetEFCore02.Data.Models
{
    public class Stud_Course
    {
        [ForeignKey(nameof(Student))]
        public int Stud_ID { get; set; }
        [InverseProperty(nameof(Student.Stud_Courses))]
        public Student Student { get; set; } = null!;
        [ForeignKey(nameof(Course))]
        public int Course_ID { get; set; }
        [InverseProperty(nameof(Course.Stud_Courses))]
        public Course Course { get; set; } = null!;
        public int Grade { get; set; }
    }
}
