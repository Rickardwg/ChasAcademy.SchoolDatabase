using System;
using System.Collections.Generic;

namespace SchoolDatabase.Models;

public partial class Grade
{
    public int GradeId { get; set; }

    public DateOnly GradeDate { get; set; }

    public string GradeLetter { get; set; } = null!;

    public int CourseRegistrationId { get; set; }

    public int TeacherId { get; set; }

    public virtual CourseRegistration CourseRegistration { get; set; } = null!;

    public virtual GradeScale GradeLetterNavigation { get; set; } = null!;

    public virtual Staff Teacher { get; set; } = null!;
}
