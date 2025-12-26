using EFcore1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFcore1.Configurations
{
    internal class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.HasKey(e => e.EmpId);
            builder.Property(e => e.Salary)
                .HasColumnType("decimal(10,2)");

            builder.HasOne(e => e.ManagedDepartment)
                .WithOne(D => D.Manager)
                .OnDelete(DeleteBehavior.Restrict)
                .HasForeignKey<Department>(D => D.ManagerId);

            builder.HasOne(e => e.WorkedDepartment)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepId)
                .OnDelete(DeleteBehavior.NoAction);


        }
    }
}
