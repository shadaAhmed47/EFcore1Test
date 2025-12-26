using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EFcore1.Models
{
    public class Student
    {
        [Key]
        public int StdId { get; set; }
        public string StudentName { get; set; } = null!;

        public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new HashSet<StudentCourse>();
    }
}
