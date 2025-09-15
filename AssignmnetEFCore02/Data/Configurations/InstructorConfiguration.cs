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
    internal class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.Property(p => p.Name).HasMaxLength(100).IsRequired();
            builder.Property(p => p.Address).HasMaxLength(150);
            builder.ToTable(p => p.HasCheckConstraint("Check_Salary_Constraint", "Salary > 0"));
            builder.Property(builder => builder.Salary).HasPrecision(10, 2);
            builder.ToTable(p => p.HasCheckConstraint("Check_HourRate_Constraint", "HourRate > 0"));
            builder.Property(builder => builder.HourRate).HasPrecision(10, 2).HasDefaultValue(0);
            builder.HasOne(i => i.Department)
                   .WithOne(d => d.Instructor)
                   .HasForeignKey<Instructor>(i => i.Dept_ID)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
