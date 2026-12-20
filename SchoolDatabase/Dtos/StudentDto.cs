namespace SchoolDatabase.Dtos;

internal sealed record StudentDto(
    string FirstName,
    string LastName,
    string SocialSecurityNumber,
    int ClassId);
