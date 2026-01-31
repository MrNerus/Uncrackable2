namespace Uncrackable2Data.Entities;

public class Site
{
    public long SiteId { get; set; }
    public string SiteName { get; set; } = string.Empty;
    public string? SiteUrl { get; set; }
    public string? NotesEncrypted { get; set; } // Base64 Encrypted BLOB/Text
    public DateTime CreatedAt { get; set; }
    public DateTime LastModified { get; set; }
}
