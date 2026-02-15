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

            // Calculate widths
            int idWidth = sites.Max(s => s.SiteId.ToString().Length);
            int nameWidth = Math.Max(sites.Max(s => s.SiteName.Length), 4); // "Name".Length
            int urlWidth = Math.Max(sites.Max(s => (s.SiteUrl ?? "").Length), 3); // "URL".Length
            
            // Limit widths to avoid wrapping too aggressively if really long
            nameWidth = Math.Min(nameWidth, 30);
            urlWidth = Math.Min(urlWidth, 40);

            // Header for context (since SelectionPrompt doesn't have sticky headers)
            var headerFormat = $"{{0,-{idWidth}}}  {{1,-{nameWidth}}}  {{2,-{urlWidth}}}  {{3}}";
            AnsiConsole.MarkupLine($"[grey]{string.Format(headerFormat, "ID", "Name", "URL", "Last Modified")}[/]");
            AnsiConsole.WriteLine();

            // Create selectable options
            var options = new List<SiteOption>();
            foreach (var site in sites)
            {
                options.Add(new SiteOption(site, idWidth, nameWidth, urlWidth));
            }

            var prompt = new SelectionPrompt<SiteOption>()
                .Title("Select a site to view details:")
                .PageSize(15)
                .AddChoices(options);
            
            // Add a special "Back" option
            var backOption = new SiteOption(null, 0, 0, 0) { IsBack = true };
            prompt.AddChoice(backOption);

            var selection = AnsiConsole.Prompt(prompt);

            if (selection.IsBack)
                return;

            if (selection.Site != null)
            {
                ShowDetails(selection.Site);
            }
        }
    }

    private class SiteOption
    {
        public Site? Site { get; }
        public bool IsBack { get; init; }
        
        private readonly string _display;

        public SiteOption(Site? site, int idW, int nameW, int urlW)
        {
            Site = site;
            if (site != null)
            {
                // Format: ID  Name  URL  LastMod
                // Truncate if necessary to fit the fixed widths we chose
                string id = site.SiteId.ToString().PadRight(idW);
                string name = Truncate(site.SiteName, nameW).PadRight(nameW);
                string url = Truncate(site.SiteUrl ?? "", urlW).PadRight(urlW);
                string mod = site.LastModified.ToLocalTime().ToString("g");

                _display = $"{id}  {name}  {url}  {mod}";
            }
            else
            {
                _display = "Back";
            }
        }

        private static string Truncate(string s, int max)
        {
            if (s.Length <= max) return s;
            return s.Substring(0, max - 3) + "...";
        }

        public override string ToString() => _display;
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

            if (!accounts.Any())
            {
                AnsiConsole.MarkupLine("[gray]No accounts linked.[/]");
                AnsiConsole.WriteLine();
            }

            // Interactive Account Selector
            // Calculate widths for account columns
            int userWidth = accounts.Any() ? Math.Max(accounts.Max(a => a.Username.Length), 8) : 8; // "Username"
            int dispWidth = accounts.Any() ? Math.Max(accounts.Max(a => (a.DisplayName ?? "").Length), 7) : 7; // "Display"
            
            // Limit widths
            userWidth = Math.Min(userWidth, 30);
            dispWidth = Math.Min(dispWidth, 30);

            if (accounts.Any())
            {
                var acctHeaderFormat = $"{{0,-{userWidth}}}  {{1,-{dispWidth}}}  {{2}}";
                AnsiConsole.MarkupLine($"[grey]{string.Format(acctHeaderFormat, "Username", "Display", "Added")}[/]");
            }
            AnsiConsole.WriteLine();

            var acctOptions = new List<AccountOption>();
            foreach (var acc in accounts)
            {
                acctOptions.Add(new AccountOption(acc, userWidth, dispWidth));
            }

            var acctPrompt = new SelectionPrompt<AccountOption>()
                .Title("Select an account to view details or choose an action:")
                .PageSize(10)
                .AddChoices(acctOptions);

            // Add Actions
            var addOption = new AccountOption("Add New Account") { IsAction = true };
            var backOption = new AccountOption("Back") { IsAction = true, IsBack = true };
            
            acctPrompt.AddChoice(addOption);
            acctPrompt.AddChoice(backOption);

            var selection = AnsiConsole.Prompt(acctPrompt);

            if (selection.IsBack) return;

            if (selection.IsAction && selection.Label == "Add New Account")
            {
                AccountViews.ShowCreate(site.SiteId);
                // Loop will refresh list
            }
            else if (selection.Account != null)
            {
                AccountViews.ShowDetails(selection.Account);
            }
        }
    }

    private class AccountOption
    {
        public Account? Account { get; }
        public bool IsAction { get; init; }
        public bool IsBack { get; init; }
        public string? Label { get; }
        
        private readonly string _display;

        public AccountOption(Account account, int userW, int dispW)
        {
            Account = account;
            string user = Truncate(account.Username, userW).PadRight(userW);
            string disp = Truncate(account.DisplayName ?? "", dispW).PadRight(dispW);
            string date = account.CreatedAt.ToLocalTime().ToString("d");
            _display = $"{user}  {disp}  {date}";
        }

        public AccountOption(string label)
        {
            Label = label;
            _display = label;
        }

        private static string Truncate(string s, int max)
        {
            if (s.Length <= max) return s;
            return s.Substring(0, max - 3) + "...";
        }

        public override string ToString() => _display;
    }
}
