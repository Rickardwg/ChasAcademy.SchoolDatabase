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
}
