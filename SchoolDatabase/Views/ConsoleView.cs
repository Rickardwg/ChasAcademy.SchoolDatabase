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
}
