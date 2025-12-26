using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EFcore1.Models
{
    public class Employee
    {
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public double Salary { get; set; }
        public string? Email { get; set; }
        public int ? DepId { get; set; }
        public virtual Department? ManagedDepartment { get; set; }
        public Address EmpAddress { get; set; }
        public virtual Department WorkedDepartment { get; set; }

        [InverseProperty(nameof(EmployeeProject.Employee))]
        public virtual EmployeeProject ? Project { get; set; }

        public override string ToString()
        {
            return $"{EmpId} {EmpName} {Salary} {EmpAddress.Country} {EmpAddress.City} ";
        }
    }
}
