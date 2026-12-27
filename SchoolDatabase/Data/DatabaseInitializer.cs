using Microsoft.Data.SqlClient;

namespace SchoolDatabase.Data;

internal class DatabaseInitializer
{
    private readonly string _connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Database=SchoolDb;Integrated Security=True;Trust Server Certificate=True;";

    public void Initialize()
    {
        CreateDatabase();
        CreateTables();
        Seed();
    }

    private void CreateDatabase()
    {
        string master = _connectionString.Replace("Database=SchoolDb", "Database=master");

        using var connection = new SqlConnection(master);
        connection.Open();

        const string checkSql = "SELECT DB_ID(N'SchoolDb')";
        using var checkCommand = new SqlCommand(checkSql, connection);

        if (checkCommand.ExecuteScalar() != DBNull.Value)
        {
            return;
        }

        const string createSql = "CREATE DATABASE [SchoolDb]";
        using var createCommand = new SqlCommand(createSql, connection);
        createCommand.ExecuteNonQuery();
    }

    private void CreateTables()
    {
        string[] tables =
        [
            """
            IF OBJECT_ID(N'dbo.Department', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Department(
                    DepartmentId INT IDENTITY(1,1) PRIMARY KEY,
                    Name NVARCHAR(50) NOT NULL UNIQUE
                );
            END;
            """,
            """
            IF OBJECT_ID(N'dbo.JobTitle', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.JobTitle(
                    JobTitleId INT IDENTITY(1,1) PRIMARY KEY,
                    Name NVARCHAR(50) NOT NULL UNIQUE,
                    IsTeacher BIT NOT NULL DEFAULT(0)
                );
            END;
            """,
            """
            IF OBJECT_ID(N'dbo.Staff', N'U') IS NULL
            BEGIN
            	CREATE TABLE dbo.Staff(
            		StaffId INT IDENTITY(1,1) PRIMARY KEY,
            		FirstName NVARCHAR(50) NOT NULL,
                    LastName NVARCHAR(50) NOT NULL,
                    SocialSecurityNumber VARCHAR(13) NOT NULL UNIQUE,
                    EmploymentDate DATE NOT NULL,
                    MonthlySalary DECIMAL(10,2) NOT NULL,
                    JobTitleId INT NOT NULL,
                        CONSTRAINT FK_Staff_JobTitle
                        FOREIGN KEY (JobTitleId)
                        REFERENCES dbo.JobTitle(JobTitleId),
                    DepartmentId INT NOT NULL,
                        CONSTRAINT FK_Staff_Department
                        FOREIGN KEY (DepartmentId)
                        REFERENCES dbo.Department(DepartmentId)
            	);
            END;
            """,
            """
            IF OBJECT_ID(N'dbo.SchoolClass', N'U') IS NULL
            BEGIN
            	CREATE TABLE dbo.SchoolClass(
            		ClassId INT IDENTITY(1,1) PRIMARY KEY,
                    Name NVARCHAR(20) NOT NULL UNIQUE,
                    MentorId INT NOT NULL,
                        CONSTRAINT FK_Class_Staff
                        FOREIGN KEY (MentorId)
                        REFERENCES dbo.Staff(StaffId)
            	);
            END;
            """,
            """
            IF OBJECT_ID(N'dbo.Student', N'U') IS NULL
            BEGIN
            	CREATE TABLE dbo.Student(
            		StudentId INT IDENTITY(1,1) PRIMARY KEY,
            		FirstName NVARCHAR(50) NOT NULL,
                    LastName NVARCHAR(50) NOT NULL,
                    SocialSecurityNumber VARCHAR(13) NOT NULL UNIQUE,
                    ClassId INT NOT NULL,
                        CONSTRAINT FK_Student_Class
                        FOREIGN KEY (ClassId)
                        REFERENCES dbo.SchoolClass(ClassId)
            	);
            END;
            """,
            """
            IF OBJECT_ID(N'dbo.Course', N'U') IS NULL
            BEGIN
            	CREATE TABLE dbo.Course(
            		CourseId INT IDENTITY(1,1) PRIMARY KEY,
            		Name NVARCHAR(100) NOT NULL UNIQUE,
                    IsActive BIT NOT NULL DEFAULT(1)
            	);
            END;
            """,
            """
            IF OBJECT_ID(N'dbo.GradeScale', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.GradeScale(
                    GradeLetter CHAR(1) PRIMARY KEY,
                    GradeValue DECIMAL(3,1) NOT NULL UNIQUE
                );
            END;
            """,
            """
            IF OBJECT_ID(N'dbo.CourseRegistration', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.CourseRegistration(
                    CourseRegistrationId INT IDENTITY(1,1) PRIMARY KEY,
                    RegistrationDate DATE NOT NULL,
                    CompletionDate DATE NULL,
                    IsCompleted BIT NOT NULL DEFAULT(0),
                    StudentId INT NOT NULL,
                        CONSTRAINT FK_CourseRegistration_Student
                        FOREIGN KEY (StudentId)
                        REFERENCES dbo.Student(StudentId),
                    CourseId INT NOT NULL,
                        CONSTRAINT FK_CourseRegistration_Course
                        FOREIGN KEY (CourseId)
                        REFERENCES dbo.Course(CourseId),
                    UNIQUE (StudentId, CourseId)
                );
            END;
            """,
            """
            IF OBJECT_ID(N'dbo.Grade', N'U') IS NULL
            BEGIN
            	CREATE TABLE dbo.Grade(
            		GradeId INT IDENTITY(1,1) PRIMARY KEY,
                    GradeDate DATE NOT NULL,
            		GradeLetter CHAR(1) NOT NULL,
                        CONSTRAINT FK_Grade_GradeScale
                        FOREIGN KEY (GradeLetter)
                        REFERENCES dbo.GradeScale(GradeLetter),
                    CourseRegistrationId INT NOT NULL,
                        CONSTRAINT FK_Grade_CourseRegistration
                        FOREIGN KEY (CourseRegistrationId)
                        REFERENCES dbo.CourseRegistration(CourseRegistrationId),
                    TeacherId INT NOT NULL,
                        CONSTRAINT FK_Grade_Staff
                        FOREIGN KEY (TeacherId)
                        REFERENCES dbo.Staff(StaffId),
                    UNIQUE (CourseRegistrationId)
            	);
            END;
            """
        ];

        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        foreach (string sql in tables)
        {
            using var command = new SqlCommand(sql, connection);
            command.ExecuteNonQuery();
        }
    }

    private void Seed()
    {
        string[] inserts =
        [
            """
            INSERT INTO dbo.Department(Name)
            VALUES
                (N'Administration'),
                (N'Science'),
                (N'Language'),
                (N'Social Studies');
            """,
            """
            INSERT INTO dbo.JobTitle(Name, IsTeacher)
            VALUES
                (N'Principal', 0),
                (N'Administrator', 0),
                (N'Teacher', 1);
            """,
            """
            INSERT INTO dbo.Staff(FirstName, LastName, SocialSecurityNumber, EmploymentDate, MonthlySalary, DepartmentId, JobTitleId)
            VALUES
                (N'Anna', N'Andersson', '19950318-0906', '2016-09-17', 80000.00, 1, 1),
                (N'Bert', N'Bengtsson', '19730922-3455', '2015-11-13', 23000.00, 1, 2),
                (N'Casper', N'Carlsson', '19881130-9132', '2020-03-04', 35000.00, 2, 3),
                (N'Daniella', N'Danielsson', '19770211-2222', '2021-07-07', 37000.00, 3, 3),
                (N'Elvira', N'Ek', '20001212-1212', '2026-02-01', 36000.00, 3, 3),
                (N'Oskar', N'Oskarsson', '19891217-1000', '2015-11-20', 30000, 2, 3);
            """,
            """
            INSERT INTO dbo.SchoolClass(Name, MentorId)
            VALUES
                (N'NA26', 3),
                (N'TE26', 4),
                (N'EK26', 5),
                (N'SA26', 3);
            """,
            """
            INSERT INTO dbo.Student(FirstName, LastName, SocialSecurityNumber, ClassId)
            VALUES
                (N'Fredrik', N'Fredriksson', '20090619-3146', 1),
                (N'Gunilla', N'Gustavsson', '20090723-4456', 2),
                (N'Hanna', N'Hansson', '20091212-9843', 3),
                (N'Isak', N'Isaksson', '20090101-1111', 4),
                (N'Jesper', N'Jakobsson', '20090823-7843', 4),
                (N'Karin', N'Karlsson', '20090723-4321', 3),
                (N'Liam', N'Larsson', '20090414-0987', 2),
                (N'Martin', N'Mörk', '20090227-3724', 1);
            """,
            """
            INSERT INTO dbo.Course(Name, IsActive)
            VALUES
                (N'Matematik 1c', 1),
                (N'Svenska 1', 1),
                (N'Engelska 1', 1),
                (N'Samhällskunskap 1b', 0);
            """,
            """
            INSERT INTO dbo.GradeScale(GradeLetter, GradeValue)
            VALUES
                ('A', 20.0),
                ('B', 17.5),
                ('C', 15.0),
                ('D', 12.5),
                ('E', 10.0),
                ('F', 0.0);
            """,
            """
            INSERT INTO dbo.CourseRegistration(RegistrationDate, CompletionDate, IsCompleted, StudentId, CourseId)
            VALUES
                ('2026-08-31', '2026-12-23', 1, 1, 1),
                ('2026-08-31', '2026-12-23', 1, 1, 2),
                ('2026-08-31', '2026-12-23', 1, 1, 3),
                ('2026-08-31', '2026-12-23', 1, 1, 4),
                ('2026-08-31', '2026-12-23', 1, 2, 1),
                ('2026-08-31', '2026-12-23', 1, 2, 2),
                ('2026-08-31', '2026-12-23', 1, 2, 3),
                ('2026-08-31', '2026-12-23', 1, 2, 4),
                ('2026-08-31', '2026-12-23', 1, 3, 1),
                ('2026-08-31', '2026-12-23', 1, 3, 2),
                ('2026-08-31', '2026-12-23', 1, 3, 3),
                ('2026-08-31', '2026-12-23', 1, 3, 4),
                ('2026-08-31', '2026-12-23', 1, 4, 1),
                ('2026-08-31', '2026-12-23', 1, 4, 2),
                ('2026-08-31', '2026-12-23', 1, 4, 3),
                ('2026-08-31', '2026-12-23', 1, 4, 4),
                ('2026-08-31', '2026-12-23', 1, 5, 1),
                ('2026-08-31', '2026-12-23', 1, 5, 2),
                ('2026-08-31', '2026-12-23', 1, 5, 3),
                ('2026-08-31', '2026-12-23', 1, 5, 4),
                ('2026-08-31', '2026-12-23', 1, 6, 1),
                ('2026-08-31', '2026-12-23', 1, 6, 2),
                ('2026-08-31', '2026-12-23', 1, 6, 3),
                ('2026-08-31', '2026-12-23', 1, 6, 4),
                ('2026-08-31', '2026-12-23', 1, 7, 1),
                ('2026-08-31', '2026-12-23', 1, 7, 2),
                ('2026-08-31', '2026-12-23', 1, 7, 3),
                ('2026-08-31', '2026-12-23', 1, 7, 4),
                ('2026-08-31', '2026-12-23', 1, 8, 1),
                ('2026-08-31', '2026-12-23', 1, 8, 2),
                ('2026-08-31', '2026-12-23', 1, 8, 3),
                ('2026-08-31', NULL, 0, 8, 4);
            """,
            """
            INSERT INTO dbo.Grade(GradeLetter, GradeDate, CourseRegistrationId, TeacherId)
            VALUES
            ('A', '2026-11-19', 1, 3),
            ('B', '2026-11-28', 2, 5),
            ('D', '2026-12-14', 3, 4),
            ('F', '2026-12-11', 4, 5),
            ('F', '2026-11-18', 5, 3),
            ('E', '2026-12-02', 6, 5),
            ('C', '2026-12-14', 7, 4),
            ('C', '2026-12-13', 8, 5),
            ('A', '2026-11-17', 9, 3),
            ('D', '2026-11-29', 10, 5),
            ('C', '2026-12-09', 11, 4),
            ('E', '2026-12-09', 12, 5),
            ('F', '2026-11-21', 13, 3),
            ('E', '2026-11-30', 14, 5),
            ('E', '2026-12-19', 15, 4),
            ('E', '2026-12-17', 16, 5),
            ('D', '2026-11-22', 17, 3),
            ('E', '2026-11-28', 18, 5),
            ('C', '2026-12-13', 19, 4),
            ('B', '2026-12-12', 20, 5),
            ('F', '2026-11-16', 21, 3),
            ('E', '2026-11-28', 22, 5),
            ('C', '2026-12-11', 23, 4),
            ('A', '2026-12-18', 24, 5),
            ('B', '2026-11-29', 25, 3),
            ('B', '2026-11-29', 26, 5),
            ('E', '2026-12-10', 27, 4),
            ('E', '2026-12-10', 28, 5),
            ('C', '2026-11-19', 29, 3),
            ('D', '2026-11-28', 30, 5),
            ('C', '2026-12-14', 31, 4);
            """
        ];

        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        string checkSql = "SELECT COUNT(*) FROM dbo.Staff";
        using var checkCommand = new SqlCommand(checkSql, connection);

        if ((int)checkCommand.ExecuteScalar() > 0)
        {
            return;
        }

        foreach (string sql in inserts)
        {
            using var command = new SqlCommand(sql, connection);
            command.ExecuteNonQuery();
        }
    }
}
