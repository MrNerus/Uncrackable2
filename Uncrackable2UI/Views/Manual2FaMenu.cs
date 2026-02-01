using Spectre.Console;

namespace Uncrackable2UI.Views;

public class Manual2FaMenu
{
    public static void Show()
    {
        bool back = false;
        while (!back)
        {
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[bold blue]Manual 2FA[/]");

            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select an action:")
                    .PageSize(10)
                    .AddChoices(new[]
                    {
                        "Generate Secret Key", "Generate TOTP", "Validate TOTP", "Back"
                    }));

            switch (choice)
            {
                case "Generate Secret Key":
                    GenerateSecretKey.Show();
                    break;
                case "Generate TOTP":
                    GenerateTotp.Show();
                    break;
                case "Validate TOTP":
                    ValidateTotp.Show();
                    break;
                case "Back":
                    back = true;
                    break;
            }
        }
    }
}