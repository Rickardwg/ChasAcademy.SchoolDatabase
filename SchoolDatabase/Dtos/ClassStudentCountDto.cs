namespace SchoolDatabase.Dtos;

internal sealed record ClassStudentCountDto(
    string ClassName,
    int StudentCount,
    string MentorName);
