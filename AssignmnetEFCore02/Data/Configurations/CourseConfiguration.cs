using AssignmnetEFCore02.Data.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmnetEFCore02.Data.Configurations
{
    internal class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Course> builder)
        {
            builder.ToTable(p => p.HasCheckConstraint("CK_Course_Duration", "Duration > 0"));
            builder.HasIndex(p => p.Name).IsUnique();
            builder.Property(p => p.Name).HasMaxLength(100).HasColumnType("nvarchar");
            builder.Property(p => p.Description).HasMaxLength(255).HasColumnType("nvarchar");
        }
    }
}
