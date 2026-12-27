using System;
using System.Collections.Generic;

namespace SchoolDatabase.Models;

public partial class GradeScale
{
    public string GradeLetter { get; set; } = null!;

    public decimal GradeValue { get; set; }

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
}
