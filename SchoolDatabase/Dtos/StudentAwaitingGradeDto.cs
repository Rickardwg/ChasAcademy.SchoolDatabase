namespace SchoolDatabase.Dtos;

internal sealed record StudentAwaitingGradeDto(
    string FirstName,
    string LastName,
    string ClassName,
    string CourseName);
