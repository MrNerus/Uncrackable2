namespace Uncrackable2Data.Entities;

public class Account
{
    public long AccountId { get; set; }
    public long SiteId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public string? PasswordEncrypted { get; set; }
    public string? TotpSecretEncrypted { get; set; }
    public string? TotpUrlEncrypted { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime LastModified { get; set; }
}
