using Dapper;
using Microsoft.Data.Sqlite;
using Uncrackable2.Services;
using Uncrackable2Data.Entities;

namespace Uncrackable2Data.Repositories;

public class AccountRepository
{
    private readonly string _connectionString;
    private readonly string _fieldEncryptionPassword;

    public AccountRepository(string connectionString, string fieldEncryptionPassword)
    {
        _connectionString = connectionString;
        _fieldEncryptionPassword = fieldEncryptionPassword;
    }

    public long CreateAccount(long siteId, string username, string? displayName, string? plainPassword, string? plainTotpSecret, string? plainTotpUrl, bool isActive = true)
    {
        var account = new Account
        {
            SiteId = siteId,
            Username = username,
            DisplayName = displayName,
            PasswordEncrypted = CryptoService.AesEncrypt(plainPassword ?? "", _fieldEncryptionPassword),
            TotpSecretEncrypted = CryptoService.AesEncrypt(plainTotpSecret ?? "", _fieldEncryptionPassword),
            TotpUrlEncrypted = CryptoService.AesEncrypt(plainTotpUrl ?? "", _fieldEncryptionPassword),
            IsActive = isActive,
            CreatedAt = DateTime.UtcNow,
            LastModified = DateTime.UtcNow
        };

        using var connection = new SqliteConnection(_connectionString);
        var sql = @"
            INSERT INTO Accounts (site_id, username, display_name, password_encrypted, totp_secret_encrypted, totp_url_encrypted, is_active, created_at, last_modified)
            VALUES (@SiteId, @Username, @DisplayName, @PasswordEncrypted, @TotpSecretEncrypted, @TotpUrlEncrypted, @IsActive, @CreatedAt, @LastModified);
            SELECT last_insert_rowid();
        ";
        return connection.ExecuteScalar<long>(sql, account);
    }

    public IEnumerable<Account> GetBySiteId(long siteId)
    {
        using var connection = new SqliteConnection(_connectionString);
        return connection.Query<Account>("SELECT account_id AccountId, site_id SiteId, username Username, display_name DisplayName, password_encrypted PasswordEncrypted, totp_secret_encrypted TotpSecretEncrypted, totp_url_encrypted TotpUrlEncrypted, is_active IsActive, created_at CreatedAt, last_modified LastModified FROM Accounts WHERE site_id = @SiteId", new { SiteId = siteId });
    }
    
    public string DecryptPassword(Account account)
    {
         return CryptoService.AesDecrypt(account.PasswordEncrypted ?? "", _fieldEncryptionPassword);
    }
    
    public string DecryptTotpSecret(Account account)
    {
         return CryptoService.AesDecrypt(account.TotpSecretEncrypted ?? "", _fieldEncryptionPassword);
    }
    
    public string DecryptTotpUrl(Account account)
    {
         return CryptoService.AesDecrypt(account.TotpUrlEncrypted ?? "", _fieldEncryptionPassword);
    }
}
