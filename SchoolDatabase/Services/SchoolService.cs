using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SchoolDatabase.Data;
using SchoolDatabase.Dtos;
using SchoolDatabase.Models;

namespace SchoolDatabase.Services;

internal class SchoolService(SchoolDbContext context)
{
    private readonly SchoolDbContext _context = context;
    private readonly string _connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Database=SchoolDb;Integrated Security=True;Trust Server Certificate=True;";

    public IReadOnlyList<Student> GetAllStudents(StudentSortKey sortKey, SortDirection direction)
    {
        IQueryable<Student> query = _context.Students.Include(s => s.Class);

        query = sortKey switch
        {
            StudentSortKey.FirstName => direction == SortDirection.Ascending
                ? query.OrderBy(s => s.FirstName)
                : query.OrderByDescending(s => s.FirstName),
            StudentSortKey.LastName => direction == SortDirection.Ascending
                ? query.OrderBy(s => s.LastName)
                : query.OrderByDescending(s => s.LastName),
            _ => query
        };

        return [.. query];
    }

    public IReadOnlyList<SchoolClass> GetAllClasses()
    {
        return [.. _context.SchoolClasses.Include(c => c.Mentor).OrderBy(c => c.Name)];
    }

    public IReadOnlyList<Student> GetStudentsByClass(SchoolClass schoolClass)
    {
        return [.. _context.Students.Include(s => s.Class).Where(s => s.ClassId == schoolClass.ClassId)];
    }

    public IReadOnlyList<Staff> GetStaff(string? position)
    {
        IQueryable<Staff> query = _context.Staff;

        if (!string.IsNullOrWhiteSpace(position))
        {
            query = query.Where(s => s.Position == position);
        }

        return [.. query.OrderBy(s => s.LastName).ThenBy(s => s.FirstName)];
    }

    public void AddStudent(StudentDto dto)
    {
        var student = new Student
        { 
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            SocialSecurityNumber = dto.SocialSecurityNumber,
            ClassId = dto.ClassId,
        };

        _context.Students.Add(student);
        _context.SaveChanges();
    }

    public void AddStaff(StaffDto dto)
    {
        var staff = new Staff
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            SocialSecurityNumber = dto.SocialSecurityNumber,
            Position = dto.Position
        };

        _context.Staff.Add(staff);
        _context.SaveChanges();
    }

    public IReadOnlyList<ClassStudentCountDto> GetStudentCountPerClass()
    {
        var dtos = new List<ClassStudentCountDto>();

        string sql =
            """
            SELECT SchoolClass.Name,
                COUNT(Student.StudentId) AS StudentCount,
                Staff.FirstName + N' ' + Staff.LastName AS MentorName
            FROM SchoolClass
            INNER JOIN Staff ON Staff.StaffId = SchoolClass.MentorId
            LEFT JOIN Student ON Student.ClassId = SchoolClass.ClassId
            GROUP BY SchoolClass.Name, Staff.FirstName, Staff.LastName
            ORDER BY SchoolClass.Name
            """;

        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        using var command = new SqlCommand(sql, connection);
        using SqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            dtos.Add(new ClassStudentCountDto(
                reader.GetString(0),
                reader.GetInt32(1),
                reader.GetString(2)));
        }

        return dtos;
    }
}
