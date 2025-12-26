using EFcore1.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFcore1.Models
{
    public class EmployeeCar
    {
        public int EmpId { get; set; }
        public virtual Employee Employee { get; set; }

        public int CarID { get; set; }
        public virtual Car Car { get; set; }
    }
}

