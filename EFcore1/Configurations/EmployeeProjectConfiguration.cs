using EFcore1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFcore1.Configurations
{
    internal class EmployeeProjectConfiguration : IEntityTypeConfiguration<EmployeeProject>
    {
        public void Configure(EntityTypeBuilder<EmployeeProject> builder)
        {
            builder.HasKey(ep => ep.EmpId);

            builder.HasOne(ep => ep.Employee)
                .WithOne(e => e.Project)
                .HasForeignKey<EmployeeProject>(ep => ep.EmpId);

            builder.HasOne(ep => ep.project)
                .WithMany(p => p.Employees)
                .HasForeignKey(ep=>ep.ProjectId);
                
        }
    }
}
