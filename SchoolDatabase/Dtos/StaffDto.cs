namespace SchoolDatabase.Dtos;

internal sealed record StaffDto(
    string FirstName,
    string LastName,
    string SocialSecurityNumber,
    string Position);
