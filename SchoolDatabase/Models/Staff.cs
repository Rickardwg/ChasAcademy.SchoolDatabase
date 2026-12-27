using System;
using System.Collections.Generic;

namespace SchoolDatabase.Models;

public partial class Staff
{
    public int StaffId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string SocialSecurityNumber { get; set; } = null!;

    public DateOnly EmploymentDate { get; set; }

    public decimal MonthlySalary { get; set; }

    public int JobTitleId { get; set; }

    public int DepartmentId { get; set; }

    public virtual Department Department { get; set; } = null!;

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();

    public virtual JobTitle JobTitle { get; set; } = null!;

    public virtual ICollection<SchoolClass> SchoolClasses { get; set; } = new List<SchoolClass>();
}
