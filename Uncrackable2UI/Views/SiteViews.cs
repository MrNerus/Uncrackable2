using Spectre.Console;
using Uncrackable2Data.Entities;
using Uncrackable2UI.Services;

namespace Uncrackable2UI.Views;

public class SiteViews
{
    public static void ShowList()
    {
        while (true)
        {
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[bold blue]Stored Sites[/]");

            var sites = VaultContext.CurrentVault!.Sites!.GetAll().ToList();

            if (!sites.Any())
            {
                AnsiConsole.MarkupLine("[yellow]No sites found.[/]");
                AnsiConsole.MarkupLine("Press any key to go back...");
                Console.ReadKey(true);
                return;
            }

            var table = new Table();
            table.AddColumn("ID");
            table.AddColumn("Name");
            table.AddColumn("URL");
            table.AddColumn("Last Modified");

            foreach (var site in sites)
            {
                table.AddRow(
                    site.SiteId.ToString(), 
                    site.SiteName, 
                    site.SiteUrl ?? "", 
                    site.LastModified.ToLocalTime().ToString("g"));
            }

            AnsiConsole.Write(table);
            AnsiConsole.WriteLine();

            // Interactive Selector
            var choices = sites.Select(s => $"{s.SiteId}: {s.SiteName}").ToList();
            choices.Add("Back");

            var selection = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select a site to view details:")
                    .PageSize(15)
                    .AddChoices(choices));

            if (selection == "Back")
                return;

            // Extract ID
            var idPart = selection.Split(':')[0];
            if (long.TryParse(idPart, out var siteId))
            {
                var selectedSite = sites.FirstOrDefault(s => s.SiteId == siteId);
                if (selectedSite != null)
                {
                    ShowDetails(selectedSite);
                }
            }
        }
    }

    public static void ShowCreate()
    {
        AnsiConsole.Clear();
        AnsiConsole.MarkupLine("[bold green]Create New Site[/]");

        var name = AnsiConsole.Ask<string>("Site Name:");
        var url = AnsiConsole.Prompt(new TextPrompt<string>("Site URL (optional):").AllowEmpty());
        var notes = AnsiConsole.Prompt(new TextPrompt<string>("Notes (encrypted, optional):").AllowEmpty());

        try
        {
            VaultContext.CurrentVault!.Sites!.CreateSite(name, string.IsNullOrWhiteSpace(url) ? null : url, notes);
            AnsiConsole.MarkupLine("[green]Site created successfully![/]");
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Error creating site: {ex.Message}[/]");
        }
        
        Thread.Sleep(1000);
    }

    public static void ShowDetails(Site site)
    {
        while (true)
        {
            AnsiConsole.Clear();
            AnsiConsole.MarkupLine($"[bold blue]Site Details: {site.SiteName}[/]");
            
            var grid = new Grid();
            grid.AddColumn();
            grid.AddColumn();
            grid.AddRow("[bold]URL:[/]", site.SiteUrl ?? "-");
            grid.AddRow("[bold]Last Mod:[/]", site.LastModified.ToLocalTime().ToString("g"));
            
            // Decrypt Notes
            try 
            {
                var decryptedNotes = VaultContext.CurrentVault!.Sites!.DecryptNotes(site);
                if (!string.IsNullOrEmpty(decryptedNotes))
                {
                    grid.AddRow("[bold]Notes:[/]", decryptedNotes);
                }
            }
            catch
            {
                grid.AddRow("[bold]Notes:[/]", "[red]Decryption Failed[/]");
            }
            
            AnsiConsole.Write(grid);
            AnsiConsole.WriteLine();
            
            // List Accounts
            AnsiConsole.MarkupLine("[bold]Accounts[/]");
            var accounts = VaultContext.CurrentVault!.Accounts!.GetBySiteId(site.SiteId).ToList();

            if (accounts.Any())
            {
                var acctTable = new Table();
                acctTable.AddColumn("User");
                acctTable.AddColumn("Display");
                acctTable.AddColumn("Added");
                
                foreach (var acc in accounts)
                {
                    acctTable.AddRow(
                        acc.Username, 
                        acc.DisplayName ?? "", 
                        acc.CreatedAt.ToLocalTime().ToString("d"));
                }
                AnsiConsole.Write(acctTable);
            }
            else
            {
                AnsiConsole.MarkupLine("[gray]No accounts linked.[/]");
            }
            AnsiConsole.WriteLine();

            // Actions
            var action = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Actions:")
                    .AddChoices(new[] { "Add Account", "Back" }));

            if (action == "Back") return;

            if (action == "Add Account")
            {
                AccountViews.ShowCreate(site.SiteId);
                // Reload site info might be good if we track count, but here we just re-loop
            }
        }
    }
}
