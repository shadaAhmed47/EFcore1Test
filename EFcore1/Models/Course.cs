using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EFcore1.Models
{
    public class Course
    {
        [Key]
        public int CId { get; set; }
        public string CName { get; set; } = null!;

        public virtual ICollection<StudentCourse> CoursesofStudents { get; set; } = new HashSet<StudentCourse>();
    }
}
