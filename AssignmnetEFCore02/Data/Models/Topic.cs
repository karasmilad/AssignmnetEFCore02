using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmnetEFCore02.Data.Models
{
    public class Topic
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        [InverseProperty(nameof(Course.Topic))]
        public ICollection<Course> Courses { get; set; } = new HashSet<Course>();
    }
}
