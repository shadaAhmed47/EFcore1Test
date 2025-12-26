using System;
using System.Collections.Generic;
using System.Text;

namespace EFcore1.Models
{
    public class Car
    {
        public int CarID { get; set; }
        public string Model { get; set; }
        public virtual EmployeeCar EmpCar { get; set; }
    }
}
