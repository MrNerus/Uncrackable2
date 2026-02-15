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
        
        // New Password Prompt
        var password = AnsiConsole.Prompt(new TextPrompt<string>("Password (optional):").Secret().AllowEmpty());
        
        var secret = AnsiConsole.Prompt(new TextPrompt<string>("TOTP Secret (Base32, optional):").Secret().AllowEmpty());
        if (!string.IsNullOrWhiteSpace(secret))
        {
            secret = secret.Replace(" ", "").ToUpperInvariant();
        }

        var url = AnsiConsole.Prompt(new TextPrompt<string>("TOTP URL (otpauth://... optional):").AllowEmpty());

        try
        {
            VaultContext.CurrentVault!.Accounts!.CreateAccount(
                siteId, 
                username, 
                string.IsNullOrWhiteSpace(displayName) ? null : displayName,
                string.IsNullOrWhiteSpace(password) ? null : password,
                string.IsNullOrWhiteSpace(secret) ? null : secret,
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
    public static void ShowDetails(Uncrackable2Data.Entities.Account account)
    {
        while (true)
        {
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine($"[bold blue]Account Details: {account.Username}[/]");

            var grid = new Grid();
            grid.AddColumn();
            grid.AddColumn();
            grid.AddRow("[bold]Username:[/]", account.Username);
            grid.AddRow("[bold]Display Name:[/]", account.DisplayName ?? "-");
            grid.AddRow("[bold]Created:[/]", account.CreatedAt.ToLocalTime().ToString("g"));
            
            // Masked Secrets
            grid.AddRow("[bold]Password:[/]", "******");
            grid.AddRow("[bold]TOTP Secret:[/]", "******");
            
            AnsiConsole.Write(grid);
            AnsiConsole.WriteLine();

            var action = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Actions:")
                    .AddChoices(new[]
                    {
                        "Show Password",
                        "Copy Password",
                        "Show TOTP Secret",
                        "Copy TOTP Secret",
                        "Back"
                    }));

            if (action == "Back") return;

            // Handle Actions
            try
            {
                if (action == "Show Password")
                {
                    // Decrypt password
                    var pass = VaultContext.CurrentVault!.Accounts!.DecryptPassword(account);
                    if (!string.IsNullOrEmpty(pass))
                        AnsiConsole.MarkupLine($"[green]Password: {pass}[/]");
                    else
                        AnsiConsole.MarkupLine("[yellow]No password stored.[/]");
                }
                else if (action == "Copy Password")
                {
                    var pass = VaultContext.CurrentVault!.Accounts!.DecryptPassword(account);
                    if (!string.IsNullOrEmpty(pass))
                    {
                        TextCopy.ClipboardService.SetText(pass);
                        AnsiConsole.MarkupLine("[green]Password copied to clipboard![/]");
                    }
                    else
                    {
                        AnsiConsole.MarkupLine("[yellow]No password stored.[/]");
                    }
                }
                else if (action == "Show TOTP Secret")
                {
                    var secret = VaultContext.CurrentVault!.Accounts!.DecryptTotpSecret(account);
                     if (!string.IsNullOrEmpty(secret))
                        AnsiConsole.MarkupLine($"[green]TOTP Secret: {secret}[/]");
                    else
                        AnsiConsole.MarkupLine("[yellow]No TOTP secret stored.[/]");
                }
                else if (action == "Copy TOTP Secret")
                {
                    var secret = VaultContext.CurrentVault!.Accounts!.DecryptTotpSecret(account);
                    if (!string.IsNullOrEmpty(secret))
                    {
                        TextCopy.ClipboardService.SetText(secret);
                        AnsiConsole.MarkupLine("[green]TOTP Secret copied to clipboard![/]");
                    }
                    else
                    {
                        AnsiConsole.MarkupLine("[yellow]No TOTP secret stored.[/]");
                    }
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Error: {ex.Message}[/]");
            }
            
            if (action.StartsWith("Show") || action.StartsWith("Copy"))
            {
                AnsiConsole.MarkupLine("Press any key to continue...");
                Console.ReadKey(true);
            }
        }
    }
}
