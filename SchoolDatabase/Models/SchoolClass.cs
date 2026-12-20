using System;
using System.Collections.Generic;

namespace SchoolDatabase.Models;

public partial class SchoolClass
{
    public int ClassId { get; set; }

    public string Name { get; set; } = null!;

    public int MentorId { get; set; }

    public virtual Staff Mentor { get; set; } = null!;

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
