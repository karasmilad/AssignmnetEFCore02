using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmnetEFCore02.Data.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Ins_ID { get; set; }
        public Instructor? Instructor { get; set; }
        public DateTime HiringDate { get; set; }
        [InverseProperty(nameof(Student.Department))]
        public ICollection<Student> Students { get; set; } = new HashSet<Student>();
    }
}
