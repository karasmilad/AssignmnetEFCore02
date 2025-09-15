using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmnetEFCore02.Data.Models
{
    public class Course_Inst
    {
        [ForeignKey(nameof(Instructor))]
        public int Inst_ID { get; set; }
        [InverseProperty(nameof(Instructor.Course_inst))]
        public Instructor Instructor { get; set; }= null!;
        [ForeignKey(nameof(Course))]
        public int Course_ID { get; set; }
        [InverseProperty(nameof(Course.Course_Insts))]
        public Course Course { get; set; }= null!;
        public int Evaluate { get; set; }
    }
}
