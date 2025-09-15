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
    internal class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.HasOne(d => d.Instructor)
                   .WithOne(i => i.Department)
                   .HasForeignKey<Department>(d => d.Ins_ID)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.Property(p => p.Name).HasMaxLength(100).IsRequired();
            builder.HasIndex(p=> p.Name).IsUnique();
            builder.ToTable(p => p.HasCheckConstraint("Check_HiringDate_Constraint", "HiringDate <= GETDATE()"));
        }
    }
}
