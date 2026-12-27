using System;
using System.Collections.Generic;

namespace SchoolDatabase.Models;

public partial class Student
{
    public int StudentId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string SocialSecurityNumber { get; set; } = null!;

    public int ClassId { get; set; }

    public virtual SchoolClass Class { get; set; } = null!;

    public virtual ICollection<CourseRegistration> CourseRegistrations { get; set; } = new List<CourseRegistration>();
}
