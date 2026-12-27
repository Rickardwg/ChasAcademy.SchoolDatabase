namespace SchoolDatabase.Dtos;

internal sealed record StaffEmploymentDto(
    string FirstName,
    string LastName,
    string JobTitle,
    string DepartmentName,
    int YearsEmployed);
