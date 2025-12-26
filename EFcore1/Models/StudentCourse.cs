using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFcore1.Models
{
    [PrimaryKey(nameof(StdId),nameof(CId))]
    public class StudentCourse
    {
        public int StdId { get; set; }
        public virtual Student StudentName { get; set; } = null!;

        public int CId { get; set; }
        public virtual Course CourseName { get; set; } = null!;

        public int Grade { get; set; }
    }
}
