namespace SchoolDatabase.Dtos;

internal sealed record CourseStatisticsDto(
    string CourseName,
    decimal? AverageGrade,
    string? HighestGrade,
    string? LowestGrade);
