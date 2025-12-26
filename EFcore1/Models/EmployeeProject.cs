using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EFcore1.Models
{
    public class EmployeeProject
    {
        public int EmpId { get; set; }

        public virtual Employee Employee { get; set; } = null!;

        public int ProjectId { get; set; }

        public virtual Project project { get; set; } = null!;
    }
}
