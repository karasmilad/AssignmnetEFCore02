using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmnetEFCore02.Data.Models
{
    public class Instructor
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Bouns { get; set; }
        public decimal Salary { get; set; }
        public string? Address { get; set; }
        public decimal HourRate { get; set; }
        public int Dept_ID { get; set; }
        public Department Department { get; set; } = null!;
        [InverseProperty(nameof(Course_Inst.Instructor))]
        public ICollection<Course_Inst> Course_inst { get; set; } = new HashSet<Course_Inst>();
    }
}
