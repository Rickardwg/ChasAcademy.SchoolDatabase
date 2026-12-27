using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SchoolDatabase.Data;
using SchoolDatabase.Dtos;
using SchoolDatabase.Models;
using System.Data;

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

    public IReadOnlyList<Staff> GetStaff(string? jobTitle)
    {
        IQueryable<Staff> query = _context.Staff.Include(s => s.JobTitle);

        if (!string.IsNullOrWhiteSpace(jobTitle))
        {
            query = query.Where(s => s.JobTitle.Name == jobTitle);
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
            EmploymentDate = dto.EmploymentDate,
            MonthlySalary = dto.MonthlySalary,
            JobTitleId = dto.JobTitleId,
            DepartmentId = dto.DepartmentId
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

    public IReadOnlyList<CourseStatisticsDto> GetCourseStatistics()
    {
        var dtos = new List<CourseStatisticsDto>();

        string sql =
            """
            SELECT CourseStats.CourseName,
                CourseStats.AverageGrade,
                CASE CourseStats.HighestGrade
                    WHEN 20 THEN 'A'
                    WHEN 17.5 THEN 'B'
                    WHEN 15 THEN 'C'
                    WHEN 12.5 THEN 'D'
                    WHEN 10 THEN 'E'
                    WHEN 0 THEN 'F'
                    END
                    AS HighestGrade,
                CASE CourseStats.LowestGrade
                    WHEN 20 THEN 'A'
                    WHEN 17.5 THEN 'B'
                    WHEN 15 THEN 'C'
                    WHEN 12.5 THEN 'D'
                    WHEN 10 THEN 'E'
                    WHEN 0 THEN 'F'
                    END
                    AS LowestGrade
            FROM (
                SELECT Course.Name AS CourseName,
                    AVG(CASE Grade.GradeLetter
                        WHEN 'A' THEN 20
                        WHEN 'B' THEN 17.5
                        WHEN 'C' THEN 15
                        WHEN 'D' THEN 12.5
                        WHEN 'E' THEN 10
                        WHEN 'F' THEN 0
                        END)
                        AS AverageGrade,
                    MAX(CASE Grade.GradeLetter
                        WHEN 'A' THEN 20
                        WHEN 'B' THEN 17.5
                        WHEN 'C' THEN 15
                        WHEN 'D' THEN 12.5
                        WHEN 'E' THEN 10
                        WHEN 'F' THEN 0
                        END)
                        AS HighestGrade,
                    MIN(CASE Grade.GradeLetter
                        WHEN 'A' THEN 20
                        WHEN 'B' THEN 17.5
                        WHEN 'C' THEN 15
                        WHEN 'D' THEN 12.5
                        WHEN 'E' THEN 10
                        WHEN 'F' THEN 0
                        END)
                        AS LowestGrade
                FROM Course
                LEFT JOIN Grade ON Grade.CourseId = Course.CourseId
                GROUP BY Course.Name
            ) AS CourseStats
            ORDER BY CourseStats.CourseName
            """;

        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        using var command = new SqlCommand(sql, connection);
        using SqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            dtos.Add(new CourseStatisticsDto(
                reader.GetString(0),
                reader.IsDBNull(1) ? null : reader.GetDecimal(1),
                reader.IsDBNull(2) ? null : reader.GetString(2),
                reader.IsDBNull(3) ? null : reader.GetString(3)));
        }

        return dtos;
    }
}
