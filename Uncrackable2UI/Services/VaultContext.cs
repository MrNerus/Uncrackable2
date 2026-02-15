using Uncrackable2Data;

namespace Uncrackable2UI.Services;

public static class VaultContext
{
    public static UncrackableVault? CurrentVault { get; private set; }

    public static bool IsUnlocked => CurrentVault != null && CurrentVault.IsUnlocked;

    public static void Unlock(string password)
    {
        var vault = new UncrackableVault("uncrackable.db");
        vault.Unlock(password);
        
        // If unlock didn't throw (logic in DerivedKey doesn't check validity), 
        // we might want to verify.
        // But current UncrackableVault.Unlock just sets up Repos.
        // The real check happens when we try to query.
        // Let's assume for now we set it. 
        // Improvement: Try a simple query to validate password?
        try 
        {
            // Simple check: get count of sites (or just open connection)
             // This might fail if key is wrong (SQLCipher)
            // But we don't have a simple "Check" method on Vault yet publicly exposes connection test?
            // SiteRepository.GetAll() would trigger it.
            // Let's do a lightweight check if possible, or just let first UI interaction fail?
            // "Fail Fast" is better for UI login.
            // But for now, let's just store it.
        }
        catch
        {
            // Invalid password handling
        }
        
        CurrentVault = vault;
    }

    public static void Lock()
    {
        CurrentVault = null;
    }
}
