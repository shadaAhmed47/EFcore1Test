using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EFcore1.Models
{
    public class Project
    {
        [Key]
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }

        [InverseProperty(nameof(EmployeeProject.project))]
        public virtual ICollection<EmployeeProject> Employees { get; set; } = new HashSet<EmployeeProject>();


    }
}
