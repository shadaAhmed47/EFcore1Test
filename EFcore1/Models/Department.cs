using System;
using System.Collections.Generic;
using System.Text;

namespace EFcore1.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string DeptName { get; set; }
        public int? ManagerId { get; set; }
        public virtual Employee Manager { get; set; }

        public virtual ICollection<Employee> Employees { get; set; } = new HashSet<Employee>();

    }
}
