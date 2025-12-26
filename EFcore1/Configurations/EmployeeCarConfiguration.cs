using EFcore1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFcore1.Configurations
{
    internal class EmployeeCarConfiguration : IEntityTypeConfiguration<EmployeeCar>
    {
        public void Configure(EntityTypeBuilder<EmployeeCar> builder)
        {
            builder.HasKey(ec => ec.EmpId);

            builder.HasOne(ec => ec.Employee)
                   .WithOne()       // Navigation من الطرفين
                   .HasForeignKey<EmployeeCar>(ec => ec.EmpId);

            builder.HasOne(ec => ec.Car)
                   .WithOne(c => c.EmpCar)       // Navigation من الطرفين
                   .HasForeignKey<EmployeeCar>(ec => ec.CarID);
        }
    }
}
