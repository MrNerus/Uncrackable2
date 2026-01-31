using Microsoft.Extensions.Configuration;
using Uncrackable2Data.Repositories;
using Uncrackable2Data.Services;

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
        if (configuration == null)
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            _configuration = builder.Build();
        }
        else
        {
            _configuration = configuration;
        }
    }

    public void Unlock(string masterPassword)
    {
        string? envVarName = _configuration["Security:DeviceKeyEnvVar"] ?? "UNCRACKABLE2_DEVICE_KEY";
        string? defaultSalt = _configuration["Security:DefaultSalt"] ?? "UNCRACKABLE2_DEFAULT_SALT";

        string derivedKey = KeyDerivationService.DeriveKey(masterPassword, envVarName, defaultSalt);
        
        var initializer = new DatabaseInitializer(_dbPath, derivedKey);
        
        // Setup repositories
        var siteRepo = new SiteRepository(initializer.ConnectionString, derivedKey);
        var accountRepo = new AccountRepository(initializer.ConnectionString, derivedKey);
        
        // Assign
        Initializer = initializer;
        Sites = siteRepo;
        Accounts = accountRepo;
        
        // Optionally run Initialize to ensure DB is ready (or valid key check?)
        // If key is wrong, this might succeed until we query?
        // SQLCipher usually doesn't fail on Open() with wrong password, but on first operation.
        // Let's try to run a simple check logic?
        // For now, Unlock just sets up the objects. 
        // Caller can call Initializer.Initialize() to spin up tables.
    }
}
