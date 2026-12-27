using System;
using System.Collections.Generic;

namespace SchoolDatabase.Models;

public partial class CourseRegistration
{
    public int CourseRegistrationId { get; set; }

    public DateOnly RegistrationDate { get; set; }

    public DateOnly? CompletionDate { get; set; }

    public bool IsCompleted { get; set; }

    public int StudentId { get; set; }

    public int CourseId { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual Grade? Grade { get; set; }

    public virtual Student Student { get; set; } = null!;
}
