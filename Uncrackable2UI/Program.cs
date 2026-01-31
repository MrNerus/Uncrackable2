using Spectre.Console;
using Uncrackable2.Services;

namespace Uncrackable2UI;

internal class Program
{
    static void Main(string[] args)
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
                        "Manual 2FA", "Saved 2FA", "Exit"
                    }));

            switch (choice)
            {
                case "Manual 2FA":
                    ShowManual2FAMenu();
                    break;
                case "Saved 2FA":
                    AnsiConsole.MarkupLine("[yellow]Not implemented yet.[/]");
                    AnsiConsole.MarkupLine("Press any key to continue...");
                    Console.ReadKey(true);
                    break;
                case "Exit":
                    return;
            }
        }
    }

    static void ShowManual2FAMenu()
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
                    .AddChoices(new[] {
                        "Generate Secret Key", "Generate TOTP", "Validate TOTP", "Back"
                    }));

            switch (choice)
            {
                case "Generate Secret Key":
                    GenerateSecretKey();
                    break;
                case "Generate TOTP":
                    GenerateTotp();
                    break;
                case "Validate TOTP":
                    ValidateTotp();
                    break;
                case "Back":
                    back = true;
                    break;
            }
        }
    }

    static void GenerateSecretKey()
    {
        AnsiConsole.MarkupLine("[bold]Generate Secret Key[/]");
        string? lengthInput = PromptOrCancel("Enter length (optional, default 20):");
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

    static void GenerateTotp()
    {
        AnsiConsole.MarkupLine("[bold]Generate TOTP[/]");
        
        string? secret = PromptOrCancel("Enter Base32 Secret:");
        if (secret == null) return;
        
        if (string.IsNullOrWhiteSpace(secret))
        {
             AnsiConsole.MarkupLine("[red]Secret is required![/]");
             Console.ReadKey(true);
             return;
        }

        string? timeStepInput = PromptOrCancel("Enter TimeStep (optional, default 30):");
        if (timeStepInput == null) return;
        
        int timeStep = 30;
        if (!string.IsNullOrWhiteSpace(timeStepInput) && int.TryParse(timeStepInput, out int t)) timeStep = t;

        string? digitsInput = PromptOrCancel("Enter Digits (optional, default 6):");
        if (digitsInput == null) return;

        int digits = 6;
        if (!string.IsNullOrWhiteSpace(digitsInput) && int.TryParse(digitsInput, out int d)) digits = d;

        AnsiConsole.MarkupLine("Using [blue]DateTime.UtcNow[/].");
        DateTime utcTime = DateTime.UtcNow;

        try
        {
            string totp = TotpService.GenerateTotp(secret, timeStep, digits, utcTime);
            AnsiConsole.MarkupLine($"Generated TOTP: [green]{totp}[/]");
        }
        catch (Exception ex)
        {
             AnsiConsole.MarkupLine($"[red]Error: {ex.Message}[/]");
        }

        AnsiConsole.MarkupLine("Press any key to continue...");
        Console.ReadKey(true);
    }

    static void ValidateTotp()
    {
         AnsiConsole.MarkupLine("[bold]Validate TOTP[/]");
         
         string? secret = PromptOrCancel("Enter Base32 Secret:");
         if (secret == null) return;
         
         if (string.IsNullOrWhiteSpace(secret))
         {
             AnsiConsole.MarkupLine("[red]Secret is required![/]");
             Console.ReadKey(true);
             return;
         }

         string? totp = PromptOrCancel("Enter TOTP:");
         if (totp == null) return;
         
         if (string.IsNullOrWhiteSpace(totp))
         {
             AnsiConsole.MarkupLine("[red]TOTP is required![/]");
             Console.ReadKey(true);
             return;
         }

         // Defaults
         int timeStep = 30;
         int digits = 6;
         DateTime utcTime = DateTime.UtcNow;

         try
         {
             bool isValid = TotpService.ValidateTotp(secret, totp, timeStep, digits, utcTime);
             if(isValid)
                 AnsiConsole.MarkupLine("Result: [green]Valid[/]");
             else
                 AnsiConsole.MarkupLine("Result: [red]Invalid[/]");
         }
         catch (Exception ex)
         {
              AnsiConsole.MarkupLine($"[red]Error: {ex.Message}[/]");
         }
         
         AnsiConsole.MarkupLine("Press any key to continue...");
         Console.ReadKey(true);
    }

    /// <summary>
    /// Prompts the user for input. Returns null if the user cancels (types 'c' or 'exit').
    /// Returns empty string if the user presses Enter (meaning "default" or "empty").
    /// </summary>
    static string? PromptOrCancel(string promptText)
    {
        var input = AnsiConsole.Prompt(
            new TextPrompt<string>(promptText + " [grey](type 'c' to cancel)[/]")
                .AllowEmpty());

        if (input != null && (input.Equals("c", StringComparison.OrdinalIgnoreCase) || input.Equals("exit", StringComparison.OrdinalIgnoreCase)))
        {
            return null; // Cancelled
        }

        return input;
    }
}
