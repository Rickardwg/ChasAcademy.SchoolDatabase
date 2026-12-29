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

    public IReadOnlyList<JobTitle> GetAllJobTitles()
    {
        return [.. _context.JobTitles.OrderBy(j => j.Name)];
    }

    public IReadOnlyList<Department> GetAllDepartments()
    {
        return [.. _context.Departments.OrderBy(d => d.Name)];
    }

    public IReadOnlyList<DepartmentTeacherCountDto> GetTeacherCountPerDepartment()
    {
        return [.. _context.Departments
            .OrderBy(d => d.Name)
            .Select(d => new DepartmentTeacherCountDto(
                d.Name,
                d.Staff.Count(s => s.JobTitle.IsTeacher)))];
    }

    public IReadOnlyList<Student> GetStudentsWithCourseInfo()
    {
        return [.. _context.Students
            .Include(s => s.Class)
            .Include(s => s.CourseRegistrations)
                .ThenInclude(cr => cr.Course)
            .Include(s => s.CourseRegistrations)
                .ThenInclude(cr => cr.Grade)
            .OrderBy(s => s.LastName)
            .ThenBy(s => s.FirstName)];
    }

    public IReadOnlyList<Course> GetAllActiveCourses()
    {
        return [.. _context.Courses
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)];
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
            SELECT Course.Name AS CourseName,
                AVG(GradeScale.GradeValue) AS AverageGrade,
                MIN(Grade.GradeLetter) AS HighestGrade,
                MAX(Grade.GradeLetter) AS LowestGrade
            FROM dbo.Course
            LEFT JOIN dbo.CourseRegistration
                ON CourseRegistration.CourseId = Course.CourseId
            LEFT JOIN dbo.Grade
                ON Grade.CourseRegistrationId = CourseRegistration.CourseRegistrationId
            LEFT JOIN dbo.GradeScale
                On GradeScale.GradeLetter = Grade.GradeLetter
            GROUP BY Course.CourseId, Course.Name
            ORDER BY CourseName;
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

    public IReadOnlyList<StaffEmploymentDto> GetStaffEmploymentInfo()
    {
        const string sql =
        """
        SELECT
            Staff.FirstName,
            Staff.LastName,
            JobTitle.Name AS JobTitle,
            Department.Name AS DepartmentName,
            DATEDIFF(YEAR, Staff.EmploymentDate, GETDATE()) AS YearsEmployed
        FROM dbo.Staff
        INNER JOIN dbo.JobTitle
            ON JobTitle.JobTitleId = Staff.JobTitleId
        INNER JOIN dbo.Department
            ON Department.DepartmentId = Staff.DepartmentId
        ORDER BY Staff.LastName, Staff.FirstName;
        """;

        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        using var command = new SqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        List<StaffEmploymentDto> dtos = [];

        while (reader.Read())
        {
            dtos.Add(new StaffEmploymentDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetInt32(4)));
        }

        return dtos;
    }

    public IReadOnlyList<StudentAwaitingGradeDto> GetStudentsAwaitingGrades()
    {
        const string sql =
            """
            SELECT
                Student.FirstName,
                Student.LastName,
                SchoolClass.Name AS ClassName,
                Course.Name AS CourseName
            FROM dbo.CourseRegistration
            INNER JOIN dbo.Student
                ON Student.StudentId = CourseRegistration.StudentId
            INNER JOIN dbo.SchoolClass
                ON SchoolClass.ClassId = Student.ClassId
            INNER JOIN dbo.Course
                ON Course.CourseId = CourseRegistration.CourseId
            LEFT JOIN dbo.Grade
                ON Grade.CourseRegistrationId = CourseRegistration.CourseRegistrationId
            WHERE CourseRegistration.IsCompleted = 0
                AND Grade.GradeId IS NULL
            ORDER BY Student.LastName, Student.FirstName, Course.Name;
            """;

        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        using var command = new SqlCommand(sql, connection);
        using SqlDataReader reader = command.ExecuteReader();

        List<StudentAwaitingGradeDto> dtos = [];

        while (reader.Read())
        {
            dtos.Add(new StudentAwaitingGradeDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3)));
        }

        return dtos;
    }

    public IReadOnlyList<DepartmentCostsDto> GetDepartmentCosts()
    {
        const string sql =
            """
            SELECT
                Department.Name AS DepartmentName,
                SUM(Staff.MonthlySalary) AS TotalMonthlySalary,
                AVG(Staff.MonthlySalary) AS AverageSalary,
                COUNT(Staff.StaffId) AS EmployeeCount
            FROM dbo.Department
            LEFT JOIN dbo.Staff
                ON Staff.DepartmentId = Department.DepartmentId
            GROUP BY Department.DepartmentId, Department.Name
            ORDER BY Department.Name;
            """;

        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        using var command = new SqlCommand(sql, connection);
        using SqlDataReader reader = command.ExecuteReader();

        List<DepartmentCostsDto> dtos = [];

        while (reader.Read())
        {
            dtos.Add(new DepartmentCostsDto(
                reader.GetString(0),
                reader.IsDBNull(1) ? 0 : reader.GetDecimal(1),
                reader.IsDBNull(2) ? null : reader.GetDecimal(2),
                reader.GetInt32(3)));
        }

        return dtos;
    }

    public IReadOnlyList<TeacherGradeCountDto> GetTeacherGradeCounts()
    {
        const string sql =
            """
            SELECT
                Staff.FirstName,
                Staff.LastName,
                COUNT(Grade.GradeId) AS GradeCount
            FROM dbo.Staff
            INNER JOIN dbo.JobTitle
                ON JobTitle.JobTitleId = Staff.JobTitleId
                AND JobTitle.IsTeacher = 1
            LEFT JOIN dbo.Grade
                ON Grade.TeacherId = Staff.StaffId
            GROUP BY Staff.StaffId, Staff.FirstName, Staff.LastName
            ORDER BY Staff.LastName, Staff.FirstName;
            """;

        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        using var command = new SqlCommand(sql, connection);
        using SqlDataReader reader = command.ExecuteReader();

        List<TeacherGradeCountDto> dtos = [];

        while (reader.Read())
        {
            dtos.Add(new TeacherGradeCountDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt32(2)));
        }

        return dtos;
    }
}
