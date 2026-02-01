using Spectre.Console;

namespace Uncrackable2UI.Views;

public class SetupUncrackable2
{
    public static void Show()
    {
        AnsiConsole.MarkupLine("[bold]Setup Uncrackable2[/]");
        AnsiConsole.MarkupLine("Press any key to continue...");
        Console.ReadKey(true);
    }
}