using AssignmnetEFCore02.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmnetEFCore02.Data.Configurations
{
    internal class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.Property(p=> p.FName).HasMaxLength(50).IsRequired();
            builder.Property(p=> p.LName).HasMaxLength(50).IsRequired();
            builder.Property(p=> p.Address).HasMaxLength(150);
            builder.ToTable(p=> p.HasCheckConstraint("Check_Age_Constraint","Age Between 18 AND 60"));
        }
    }
}
