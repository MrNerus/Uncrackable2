using Spectre.Console;

namespace Uncrackable2UI.Views;

public class MainMenu
{
    public static void Show()
    {
        while (true)
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(new FigletText("Uncrackable2").Color(Color.Red));

            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select an option:")
                .PageSize(10)
                .AddChoices(new[] {
                    "Manual 2FA", "Saved 2FA", "Setup Uncrackable2", "Exit"
                }));

            switch (choice)
            {
                case "Manual 2FA":
                    Manual2FaMenu.Show();
                    break;
                case "Saved 2FA":
                    Saved2FaMenu.Show();
                    break;
                case "Setup Uncrackable2":
                    SetupUncrackable2.Show();
                    break;
                case "Exit":
                    return;
            }
        }
    }
}