namespace SchoolDatabase.Dtos;

internal sealed record StaffDto(
    string FirstName,
    string LastName,
    string SocialSecurityNumber,
    DateOnly EmploymentDate,
    decimal MonthlySalary,
    int JobTitleId,
    int DepartmentId);
