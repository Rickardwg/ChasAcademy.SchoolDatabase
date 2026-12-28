namespace SchoolDatabase.Dtos;

internal sealed record DepartmentCostsDto(
    string DepartmentName,
    decimal TotalMonthlySalary,
    decimal? AverageSalary,
    int EmployeeCount);
