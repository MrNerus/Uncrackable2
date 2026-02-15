using Spectre.Console;
using Uncrackable2UI.Services;

namespace Uncrackable2UI.Views;

public class Saved2FaMenu
{
    public static void Show()
    {
        while (true)
        {
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[bold blue]Saved 2FA Management[/]");

            if (!VaultContext.IsUnlocked)
            {
                // Login Screen
                var password = AnsiConsole.Prompt(
                    new TextPrompt<string>("Enter Master Password (or leave empty to back):")
                        .Secret()
                        .AllowEmpty());

                if (string.IsNullOrEmpty(password))
                    return;

                try
                {
                    VaultContext.Unlock(password);
                    // Verify unlock by attempting a light operation?
                    // Let's try listing sites (just count)
                    try
                    {
                        var sites = VaultContext.CurrentVault?.Sites?.GetAll().ToList();
                        AnsiConsole.MarkupLine($"[green]Unlocked! Found {sites?.Count ?? 0} sites.[/]");
                        Thread.Sleep(800);
                    }
                    catch
                    {
                        AnsiConsole.MarkupLine("[red]Invalid Password or Corrupt Database.[/]");
                        VaultContext.Lock();
                        Thread.Sleep(1500);
                        continue;
                    }
                }
                catch (Exception ex)
                {
                    AnsiConsole.MarkupLine($"[red]Error: {ex.Message}[/]");
                    Thread.Sleep(2000);
                    continue;
                }
            }

            // Dashboard
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[bold blue]Saved 2FA Dashboard[/]");
            
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Choose an action:")
                    .AddChoices(new[]
                    {
                        "List All Sites",
                        "Create New Site",
                        "Lock Vault",
                        "Back"
                    }));

            switch (choice)
            {
                case "List All Sites":
                    SiteViews.ShowList();
                    break;
                case "Create New Site":
                    SiteViews.ShowCreate();
                    break;
                case "Lock Vault":
                    VaultContext.Lock();
                    break;
                case "Back":
                    return;
            }
        }
    }
}