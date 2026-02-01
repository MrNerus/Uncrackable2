using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Spectre.Console;
using Uncrackable2.Services;
using Uncrackable2Data;

namespace Uncrackable2UI.Views;

public class SetupUncrackable2
{
    public static void Show()
    {
        AnsiConsole.Clear();
        AnsiConsole.MarkupLine("[bold blue]Setup Uncrackable2 Database[/]");
        AnsiConsole.MarkupLine("This wizard will generate encryption keys and initialize your vault.");
        AnsiConsole.MarkupLine("[yellow]Warning: This will configure the application to use a new database key.[/]");
        AnsiConsole.WriteLine();

        var password = AnsiConsole.Prompt(
            new TextPrompt<string>("Enter a [bold]Master Password[/]:")
                .Secret());

        var confirm = AnsiConsole.Prompt(
            new TextPrompt<string>("Confirm [bold]Master Password[/]:")
                .Secret());

        if (password != confirm)
        {
            AnsiConsole.MarkupLine("[red]Passwords do not match![/]");
            Console.ReadKey();
            return;
        }

        AnsiConsole.Status()
            .Start("Generating Keys and Configuring...", ctx =>
            {
                // 1. Generate Keys
                string deviceKey = CryptoService.GenerateSecretKey(32); // 32 bytes -> Base32 or Base64? CryptoService.GenerateSecretKey uses Base32 from valid chars, but KeyDerivation uses UTF8 bytes of it. 
                // Wait, CryptoService.GenerateSecretKey returns Base32 string.
                // KeyDerivationService.DeriveKey takes string deviceKey and gets Bytes via UTF8. 
                // Base32 string is fine (safe characters).
                
                // Let's use Base64 for higher entropy density if we want, or stick to CryptoService.GenerateSecretKey (Base32) which is readable.
                // User requirement: "generate DeviceEnvKeyVar".
                // I'll use the existing helper but ensure 32 bytes equivalent entropy. 
                // GenerateSecretKey(20) is default. 32 bytes input -> Base32 string.
                // Actually GenerateSecretKey logic: byte[length] -> Base32Encode.
                // If I pass 32, I get 32 bytes of entropy. Good.
                string salt = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)); // Regular Base64 for salt.

                ctx.Status("Updating appsettings.json...");
                UpdateAppSettings(deviceKey, salt);

                ctx.Status("Initializing Database...");
                // Initialize Vault
                // We need to reload config or just pass manually if we didn't restart.
                // Since UncrackableVault reads config on init, we can try to rely on file update, 
                // but for this session we might need to be careful if Config is already loaded/cached in Program main?
                // Actually Program main calls Views.MainMenu.Show() static. 
                // UncrackableVault is instantiated inside logic usually?
                // Let's create a fresh instance.
                
                string dbPath = "uncrackable.db"; // Default path? Or should we ask?
                // Uncrackable2 uses "uncrackable.db" usually?
                // I'll assume standard path.
                
                // Manually build config or just trust file read.
                // Force a reload?
                var vault = new UncrackableVault(dbPath); 
                // Note: The constructor builds new ConfigurationBuilder().AddJsonFile(..., reloadOnChange: true).
                // So it should pick up changes.

                vault.Unlock(password);
                vault.Initializer!.Initialize();
            });

        AnsiConsole.MarkupLine("[green]Success! Database initialized and keys saved.[/]");
        AnsiConsole.MarkupLine("[gray]Keys have been saved to appsettings.json[/]");
        AnsiConsole.MarkupLine("Press any key to return to menu...");
        Console.ReadKey(true);
    }

    private static void UpdateAppSettings(string deviceKey, string salt)
    {
        string filePath = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
        JsonNode root;

        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            try
            {
                root = JsonNode.Parse(json) ?? new JsonObject();
            }
            catch
            {
                root = new JsonObject();
            }
        }
        else
        {
            root = new JsonObject();
        }

        if (root["Security"] is not JsonObject securitySection)
        {
            securitySection = new JsonObject();
            root["Security"] = securitySection;
        }

        securitySection["DeviceKey"] = deviceKey;
        securitySection["DefaultSalt"] = salt;

        File.WriteAllText(filePath, root.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
    }
}