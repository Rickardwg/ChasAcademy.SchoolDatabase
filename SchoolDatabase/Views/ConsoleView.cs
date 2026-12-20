using SchoolDatabase.Models;
using Spectre.Console;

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
        table.AddColumn("[white]Position[/]");
        table.AddColumn("[white]SSN[/]");

        foreach (Staff staff in staffMembers)
        {
            table.AddRow(
                $"[white]{Markup.Escape($"{staff.FirstName} {staff.LastName}")}[/]",
                $"[white]{Markup.Escape(staff.Position)}[/]",
                $"[white]{Markup.Escape(staff.SocialSecurityNumber)}[/]");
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

    public string? ReadPositionFilter()
    {
        string choice = AnsiConsole.Prompt(new SelectionPrompt<string>()
            .Title("[bold white]Staff:[/]")
            .HighlightStyle("bold black on white")
            .AddChoices("All staff", "Teachers", "Administrators", "Principal"));

        return choice switch
        { 
            "Teachers" => "Teacher",
            "Administrators" => "Administrator",
            "Principal" => "Principal",
            _ => null
        };
    }

    public string ReadString(string prompt)
    {
        return AnsiConsole.Prompt(new TextPrompt<string>($"[bold white]{prompt}[/]")).Trim();
    }
}
