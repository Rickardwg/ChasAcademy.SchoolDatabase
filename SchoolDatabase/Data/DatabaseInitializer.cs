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

        string query = "SELECT DB_ID(N'SchoolDb')";
        using var check = new SqlCommand(query, connection);

        if (check.ExecuteScalar() == DBNull.Value)
        {
            query = "CREATE DATABASE [SchoolDb]";
            using var create = new SqlCommand(query, connection);
            create.ExecuteNonQuery();
        }
    }

    private void CreateTables()
    {
        string[] tables =
        [
            """
            IF OBJECT_ID(N'dbo.Staff', N'U') IS NULL
            BEGIN
            	CREATE TABLE dbo.Staff(
            		StaffId INT IDENTITY(1,1) PRIMARY KEY,
            		FirstName NVARCHAR(50) NOT NULL,
                    LastName NVARCHAR(50) NOT NULL,
                    SocialSecurityNumber VARCHAR(13) NOT NULL UNIQUE,
                    Position NVARCHAR(50) NOT NULL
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
            		Name NVARCHAR(100) NOT NULL UNIQUE
            	);
            END;
            """,
            """
            IF OBJECT_ID(N'dbo.Grade', N'U') IS NULL
            BEGIN
            	CREATE TABLE dbo.Grade(
            		GradeId INT IDENTITY(1,1) PRIMARY KEY,
            		GradeLetter VARCHAR(1) NOT NULL,
                    GradeDate DATE NOT NULL,
                    StudentId INT NOT NULL,
                        CONSTRAINT FK_Grade_Student
                        FOREIGN KEY (StudentId)
                        REFERENCES dbo.Student(StudentId),
                    CourseId INT NOT NULL,
                        CONSTRAINT FK_Grade_Course
                        FOREIGN KEY (CourseId)
                        REFERENCES dbo.Course(CourseId),
                    TeacherId INT NOT NULL,
                        CONSTRAINT FK_Grade_Staff
                        FOREIGN KEY (TeacherId)
                        REFERENCES dbo.Staff(StaffId),
                    UNIQUE (StudentId, CourseId)
            	);
            END;
            """
        ];

        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        foreach (string query in tables)
        {
            using var command = new SqlCommand(query, connection);
            command.ExecuteNonQuery();
        }
    }

    private void Seed()
    {

    }
}
