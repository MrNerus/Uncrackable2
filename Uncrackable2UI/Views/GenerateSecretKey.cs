using Spectre.Console;
using Uncrackable2.Services;

namespace Uncrackable2UI.Views;

public class GenerateSecretKey
{
    public static void Show()
    {
        AnsiConsole.MarkupLine("[bold]Generate Secret Key[/]");
        string? lengthInput = Utility.PromptOrCancel("Enter length (optional, default 20):");
        if (lengthInput == null) return;

        int length = 20;
        if (!string.IsNullOrWhiteSpace(lengthInput) && int.TryParse(lengthInput, out int l))
        {
            length = l;
        }

        try
        {
            string key = CryptoService.GenerateSecretKey(length);
            AnsiConsole.MarkupLine($"Generated Key: [green]{key}[/]");
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Error: {ex.Message}[/]");
        }

        AnsiConsole.MarkupLine("Press any key to continue...");
        Console.ReadKey(true);
    }
}