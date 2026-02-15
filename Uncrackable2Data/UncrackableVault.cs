using Microsoft.Extensions.Configuration;
using Uncrackable2.Services;
using Uncrackable2Data.Repositories;

namespace Uncrackable2Data;

public class UncrackableVault
{
    private readonly string _dbPath;
    
    private readonly IConfiguration _configuration;

    // Repositories are initialized after valid unlock
    public SiteRepository? Sites { get; private set; }
    public AccountRepository? Accounts { get; private set; }
    public DatabaseInitializer? Initializer { get; private set; }

    public bool IsUnlocked => Sites != null;

    /// <summary>
    /// Initializes the vault. Configuration is optional; if not provided, it attempts to read appsettings.json from the current directory.
    /// </summary>
    public UncrackableVault(string dbPath, IConfiguration? configuration = null)
    {
        _dbPath = dbPath;

        if (configuration != null)
        {
            _configuration = configuration;
            return;
        }

        var environment =
            Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
            ?? Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
            ?? "Production";

        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true);

        _configuration = builder.Build();
    }

    public void Unlock(string masterPassword)
    {
        string? deviceKey = _configuration["Security:DeviceKey"];

        if (string.IsNullOrEmpty(deviceKey))
        {
            throw new Exception("DeviceKey not found in configuration");
        }

        string derivedKey = CryptoService.DeriveKey(masterPassword, deviceKey);
        
        var initializer = new DatabaseInitializer(_dbPath, derivedKey);
        
        var siteRepo = new SiteRepository(initializer.ConnectionString, derivedKey);
        var accountRepo = new AccountRepository(initializer.ConnectionString, derivedKey);
        
        Initializer = initializer;
        Sites = siteRepo;
        Accounts = accountRepo;
        
    }
}
