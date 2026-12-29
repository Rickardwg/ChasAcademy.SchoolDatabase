using SchoolDatabase.Dtos;
using SchoolDatabase.Models;
using Spectre.Console;
using System.Globalization;

namespace SchoolDatabase.Views;

internal class ConsoleView
{
    public MenuAction ShowMainMenu()
    {
        AnsiConsole.Clear();

        return AnsiConsole.Prompt(new SelectionPrompt<MenuAction>()
            .Title("[bold white]School Database[/]")
            .HighlightStyle("bold black on white")
            .AddChoices(Enum.GetValues<MenuAction>())
            .AddCancelResult(MenuAction.Exit)
            .UseConverter(action => action.GetDisplayName()));
    }

    public void ShowAllStudents(IReadOnlyList<Student> students)
    {
        var table = new Table()
            .Title("[bold white]Students[/]")
            .BorderColor(Color.White)
            .RoundedBorder();
        table.AddColumn("[white]Name[/]");
        table.AddColumn("[white]Class[/]");
        table.AddColumn("[white]SSN[/]");

        foreach (Student student in students)
        {
            table.AddRow(
                $"[white]{Markup.Escape($"{student.FirstName} {student.LastName}")}[/]",
                $"[white]{Markup.Escape(student.Class.Name)}[/]",
                $"[white]{Markup.Escape(student.SocialSecurityNumber)}[/]");
        }

        AnsiConsole.Write(table);
        Console.ReadKey();
    }

    public void ShowStaff(IReadOnlyList<Staff> staffMembers)
    {
        var table = new Table()
            .Title("[bold white]Staff[/]")
            .BorderColor(Color.White)
            .RoundedBorder();
        table.AddColumn("[white]Name[/]");
        table.AddColumn("[white]Job title[/]");
        table.AddColumn("[white]SSN[/]");

        foreach (Staff staff in staffMembers)
        {
            table.AddRow(
                $"[white]{Markup.Escape($"{staff.FirstName} {staff.LastName}")}[/]",
                $"[white]{Markup.Escape(staff.JobTitle.Name)}[/]",
                $"[white]{Markup.Escape(staff.SocialSecurityNumber)}[/]");
        }

        AnsiConsole.Write(table);
        Console.ReadKey();
    }

    public void ShowStudentCountPerClass(IReadOnlyList<ClassStudentCountDto> dtos)
    {
        var table = new Table()
            .Title("[bold white]Staff[/]")
            .BorderColor(Color.White)
            .RoundedBorder();
        table.AddColumn("[white]Class[/]");
        table.AddColumn("[white]Students[/]");
        table.AddColumn("[white]Mentor[/]");

        foreach (ClassStudentCountDto dto in dtos)
        {
            table.AddRow(
                $"[white]{Markup.Escape(dto.ClassName)}[/]",
                $"[white]{dto.StudentCount}[/]",
                $"[white]{Markup.Escape(dto.MentorName)}[/]");
        }

        AnsiConsole.Write(table);
        Console.ReadKey();
    }

    public void ShowCourseStatistics(IReadOnlyList<CourseStatisticsDto> dtos)
    {
        var table = new Table()
            .Title("[bold white]Staff[/]")
            .BorderColor(Color.White)
            .RoundedBorder();
        table.AddColumn("[white]Course[/]");
        table.AddColumn("[white]Average grade[/]");
        table.AddColumn("[white]Highest grade[/]");
        table.AddColumn("[white]Lowest grade[/]");

        foreach (CourseStatisticsDto dto in dtos)
        {
            table.AddRow(
                $"[white]{Markup.Escape(dto.CourseName)}[/]",
                $"[white]{dto.AverageGrade:0.00}[/]",
                $"[white]{Markup.Escape(dto.HighestGrade ?? "-")}[/]",
                $"[white]{Markup.Escape(dto.LowestGrade ?? "-")}[/]");
        }

        AnsiConsole.Write(table);
        Console.ReadKey();
    }

    public void ShowTeacherCountPerDepartment(IReadOnlyList<DepartmentTeacherCountDto> dtos)
    {
        var table = new Table()
            .Title("[bold white]Teachers per department[/]")
            .BorderColor(Color.White)
            .RoundedBorder();
        table.AddColumn("[white]Department[/]");
        table.AddColumn("[white]Teachers[/]");

        foreach (DepartmentTeacherCountDto dto in dtos)
        {
            table.AddRow(
                $"[white]{Markup.Escape(dto.DepartmentName)}[/]",
                $"[white]{dto.TeacherCount}[/]");
        }

        AnsiConsole.Write(table);
        Console.ReadKey();
    }

    public void ShowStudentsWithCourseInfo(IReadOnlyList<Student> students)
    {
        var table = new Table()
            .Title("[bold white]Student information[/]")
            .BorderColor(Color.White)
            .RoundedBorder();
        table.AddColumn("[white]Name[/]");
        table.AddColumn("[white]Class[/]");
        table.AddColumn("[white]Course[/]");
        table.AddColumn("[white]Grade[/]");

        foreach (Student student in students)
        {
            string name = Markup.Escape($"{student.FirstName} {student.LastName}");
            string className = Markup.Escape(student.Class.Name);

            if (student.CourseRegistrations.Count == 0)
            {
                table.AddRow(
                $"[white]{name}[/]",
                $"[white]{className}[/]",
                "[white]-[/]",
                "[white]-[/]");

                continue;
            }

            foreach (CourseRegistration registration in student.CourseRegistrations
                .OrderBy(r => r.Course.Name))
            {
                table.AddRow(
                $"[white]{name}[/]",
                $"[white]{className}[/]",
                $"[white]{Markup.Escape(registration.Course.Name)}[/]",
                $"[white]{Markup.Escape(registration.Grade?.GradeLetter ?? "-")}[/]");
            }

            
        }

        AnsiConsole.Write(table);
        Console.ReadKey();
    }

    public void ShowAllActiveCourses(IReadOnlyList<Course> courses)
    {
        var table = new Table()
            .Title("[bold white]Active courses[/]")
            .BorderColor(Color.White)
            .RoundedBorder();
        table.AddColumn("[white]Course[/]");

        foreach (Course course in courses)
        {
            table.AddRow($"[white]{Markup.Escape(course.Name)}[/]");
        }

        AnsiConsole.Write(table);
        Console.ReadKey();
    }

    public void ShowStaffEmployment(IReadOnlyList<StaffEmploymentDto> dtos)
    {
        var table = new Table()
            .Title("[bold white]Staff employment[/]")
            .BorderColor(Color.White)
            .RoundedBorder();
        table.AddColumn("[white]Name[/]");
        table.AddColumn("[white]Job title[/]");
        table.AddColumn("[white]Department[/]");
        table.AddColumn("[white]Years employed[/]");

        foreach (StaffEmploymentDto dto in dtos)
        {
            table.AddRow(
                $"[white]{Markup.Escape($"{dto.FirstName} {dto.LastName}")}[/]",
                $"[white]{Markup.Escape(dto.JobTitle)}[/]",
                $"[white]{Markup.Escape(dto.DepartmentName)}[/]",
                $"[white]{dto.YearsEmployed}[/]");
        }

        AnsiConsole.Write(table);
        Console.ReadKey();
    }

    public void ShowStudentsAwaitingGrades(IReadOnlyList<StudentAwaitingGradeDto> dtos)
    {
        var table = new Table()
            .Title("[bold white]Students awaiting grades[/]")
            .BorderColor(Color.White)
            .RoundedBorder();
        table.AddColumn("[white]Student[/]");
        table.AddColumn("[white]Class[/]");
        table.AddColumn("[white]Course[/]");

        foreach (StudentAwaitingGradeDto dto in dtos)
        {
            table.AddRow(
                $"[white]{Markup.Escape($"{dto.FirstName} {dto.LastName}")}[/]",
                $"[white]{Markup.Escape(dto.ClassName)}[/]",
                $"[white]{Markup.Escape(dto.CourseName)}[/]");
        }

        AnsiConsole.Write(table);
        Console.ReadKey();
    }

    public void ShowDepartmentCosts(IReadOnlyList<DepartmentCostsDto> dtos)
    {
        var table = new Table()
            .Title("[bold white]Department costs[/]")
            .BorderColor(Color.White)
            .RoundedBorder();
        table.AddColumn("[white]Department[/]");
        table.AddColumn("[white]Total salary[/]");
        table.AddColumn("[white]Average salary[/]");
        table.AddColumn("[white]Employees[/]");

        foreach (DepartmentCostsDto dto in dtos)
        {
            table.AddRow(
                $"[white]{Markup.Escape(dto.DepartmentName)}[/]",
                $"[white]{dto.TotalMonthlySalary:0.00}[/]",
                $"[white]{dto.AverageSalary?.ToString("0.00") ?? "-"}[/]",
                $"[white]{dto.EmployeeCount}[/]");
        }

        AnsiConsole.Write(table);
        Console.ReadKey();
    }

    public void ShowTeacherGradeCounts(IReadOnlyList<TeacherGradeCountDto> dtos)
    {
        var table = new Table()
            .Title("[bold white]Grades per teacher[/]")
            .BorderColor(Color.White)
            .RoundedBorder();
        table.AddColumn("[white]Teacher[/]");
        table.AddColumn("[white]Grades[/]");

        foreach (TeacherGradeCountDto dto in dtos)
        {
            table.AddRow(
                $"[white]{Markup.Escape($"{dto.FirstName} {dto.LastName}")}[/]",
                $"[white]{dto.GradeCount}[/]");
        }

        AnsiConsole.Write(table);
        Console.ReadKey();
    }

    public StudentSortKey ReadStudentSortKey()
    {
        return AnsiConsole.Prompt(new SelectionPrompt<StudentSortKey>()
            .Title("[bold white]Sort by:[/]")
            .HighlightStyle("bold black on white")
            .AddChoices(Enum.GetValues<StudentSortKey>())
            .UseConverter(sortKey => sortKey.GetDisplayName()));
    }

    public SortDirection ReadSortDirection()
    {
        return AnsiConsole.Prompt(new SelectionPrompt<SortDirection>()
            .Title("[bold white]Sort by:[/]")
            .HighlightStyle("bold black on white")
            .AddChoices(Enum.GetValues<SortDirection>())
            .UseConverter(direction => direction.GetDisplayName()));
    }

    public SchoolClass ReadClass(IReadOnlyList<SchoolClass> classes)
    {
        return AnsiConsole.Prompt(new SelectionPrompt<SchoolClass>()
            .Title("[bold white]Class:[/]")
            .HighlightStyle("bold black on white")
            .AddChoices(classes)
            .UseConverter(schoolClass => schoolClass.Name));
    }

    public string? ReadJobTitleFilter(IReadOnlyList<JobTitle> jobTitles)
    {
        string[] choices =
        [
            "All staff",
            .. jobTitles.Select(j => j.Name)
        ];

        string choice = AnsiConsole.Prompt(new SelectionPrompt<string>()
            .Title("[bold white]Staff:[/]")
            .HighlightStyle("bold black on white")
            .AddChoices(choices));

        return choice == "All staff" ? null : choice;
    }

    public string ReadString(string prompt)
    {
        return AnsiConsole.Prompt(new TextPrompt<string>($"[bold white]{prompt}[/]")).Trim();
    }

    public string ReadSocialSecurityNumber()
    {
        return AnsiConsole.Prompt(new TextPrompt<string>("[bold white]SSN (yyyyMMdd-XXXX):[/]")
            .Validate(input => input.Length == 13
                && input[8] == '-'
                && input.Remove(8, 1).All(char.IsDigit)
                && DateTime.TryParseExact(input.Substring(0, 8), "yyyyMMdd", null, DateTimeStyles.None, out _)
                    ? ValidationResult.Success()
                    : ValidationResult.Error("Use the format yyyyMMdd-XXXX.")));
    }

    public JobTitle ReadJobTitle(IReadOnlyList<JobTitle> jobTitles)
    {
        return AnsiConsole.Prompt(new SelectionPrompt<JobTitle>()
            .Title("[bold white]Job title:[/]")
            .HighlightStyle("bold black on white")
            .AddChoices(jobTitles)
            .UseConverter(j => j.Name));
    }

    public Department ReadDepartment(IReadOnlyList<Department> departments)
    {
        return AnsiConsole.Prompt(new SelectionPrompt<Department>()
            .Title("[bold white]Department:[/]")
            .HighlightStyle("bold black on white")
            .AddChoices(departments)
            .UseConverter(d => d.Name));
    }

    public DateOnly ReadDate(string prompt)
    {
        string dateInput = AnsiConsole.Prompt(new TextPrompt<string>($"[bold white]{prompt} (yyyy-MM-dd):[/]")
            .Validate(input => DateOnly.TryParseExact(input, "yyyy-MM-dd", null, DateTimeStyles.None, out _)
                ? ValidationResult.Success()
                : ValidationResult.Error("Use the format yyyy-MM-dd.")));

        return DateOnly.ParseExact(dateInput, "yyyy-MM-dd", null);
    }

    public decimal ReadPositiveDecimal(string prompt)
    {
        return AnsiConsole.Prompt(new TextPrompt<decimal>($"[bold white]{prompt}[/]")
            .Validate(n => n >= 0
            ? ValidationResult.Success()
            : ValidationResult.Error("Cannot be negative.")));
    }
}
