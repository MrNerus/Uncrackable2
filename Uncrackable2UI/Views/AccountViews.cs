using Spectre.Console;
using Uncrackable2UI.Services;

namespace Uncrackable2UI.Views;

public class AccountViews
{
    public static void ShowCreate(long siteId)
    {
        AnsiConsole.MarkupLine("[bold green]Add New Account[/]");

        var username = AnsiConsole.Ask<string>("Username:");
        var displayName = AnsiConsole.Prompt(new TextPrompt<string>("Display Name (optional):").AllowEmpty());
        var secret = AnsiConsole.Prompt(new TextPrompt<string>("TOTP Secret (Base32):").Secret());
        // Basic validation/cleaning of secret could be good here (remove spaces)
        secret = secret.Replace(" ", "").ToUpperInvariant();

        var url = AnsiConsole.Prompt(new TextPrompt<string>("TOTP URL (otpauth://... optional):").AllowEmpty());

        try
        {
            VaultContext.CurrentVault!.Accounts!.CreateAccount(
                siteId, 
                username, 
                string.IsNullOrWhiteSpace(displayName) ? null : displayName,
                secret,
                string.IsNullOrWhiteSpace(url) ? null : url
            );
            
            AnsiConsole.MarkupLine("[green]Account added successfully![/]");
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Error adding account: {ex.Message}[/]");
        }
        
        AnsiConsole.MarkupLine("Press any key to return...");
        Console.ReadKey(true);
    }
}
