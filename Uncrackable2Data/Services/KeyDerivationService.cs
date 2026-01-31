using System.Security.Cryptography;
using System.Text;

namespace Uncrackable2Data.Services;

public class KeyDerivationService
{


    public static string DeriveKey(string masterPassword, string? envVarName = null, string? defaultSalt = null)
    {
        string? deviceKey = null;
        if (!string.IsNullOrEmpty(envVarName))
        {
            deviceKey = Environment.GetEnvironmentVariable(envVarName);
        }
        
        // Salt logic: Use Device Key as salt if available, otherwise default.
        // Convert string to bytes.
        byte[] salt = Encoding.UTF8.GetBytes(deviceKey ?? defaultSalt ?? "UNCRACKABLE2_FALLBACK_SALT");
        
        // Ensure salt is at least 8 bytes for RFC2898. 
        // If device key is user provided string, it might be short.
        // Let's hash the salt to ensure it's distinct and proper length (e.g. 32 bytes).
        using (var sha = SHA256.Create())
        {
            salt = sha.ComputeHash(salt);
        }

        // Use PBKDF2 to derive the final key.
        // 100,000 iterations is a decent starting point for interactive login.
        // We need a string output for SQLCipher password (usually). 
        // SQLCipher `PRAGMA key` can take a hex string or raw string.
        // We will return a Base64 string of the derived bytes to ensure it handles arbitrary bytes safely as a "text password"
        // provided to the connection string.
        
        byte[] finalKeyBytes = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(masterPassword),
            salt,
            100_000,
            HashAlgorithmName.SHA256,
            32 // 256-bit key
        );

        return Convert.ToBase64String(finalKeyBytes);
    }
}
