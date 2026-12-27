using System;
using System.Collections.Generic;

namespace SchoolDatabase.Models;

public partial class JobTitle
{
    public int JobTitleId { get; set; }

    public string Name { get; set; } = null!;

    public bool IsTeacher { get; set; }

    public virtual ICollection<Staff> Staff { get; set; } = new List<Staff>();
}
