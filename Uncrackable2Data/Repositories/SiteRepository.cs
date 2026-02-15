using Dapper;
using Microsoft.Data.Sqlite;
using Uncrackable2.Services;
using Uncrackable2Data.Entities;

namespace Uncrackable2Data.Repositories;

public class SiteRepository
{
    private readonly string _connectionString;
    private readonly string _fieldEncryptionPassword;

    public SiteRepository(string connectionString, string fieldEncryptionPassword)
    {
        _connectionString = connectionString;
        _fieldEncryptionPassword = fieldEncryptionPassword;
    }

    public void Add(Site site)
    {
        using var connection = new SqliteConnection(_connectionString);
        var sql = @"
            INSERT INTO Sites (site_name, site_url, notes_encrypted, created_at, last_modified)
            VALUES (@SiteName, @SiteUrl, @NotesEncrypted, @CreatedAt, @LastModified);
        ";

        connection.Execute(sql, site);
    }
    
    public long CreateSite(string name, string? url, string? plainNotes)
    {
        var site = new Site
        {
            SiteName = name,
            SiteUrl = url,
            NotesEncrypted = CryptoService.AesEncrypt(plainNotes ?? "", _fieldEncryptionPassword),
            CreatedAt = DateTime.UtcNow,
            LastModified = DateTime.UtcNow
        };

        using var connection = new SqliteConnection(_connectionString);
        var sql = @"
            INSERT INTO Sites (site_name, site_url, notes_encrypted, created_at, last_modified)
            VALUES (@SiteName, @SiteUrl, @NotesEncrypted, @CreatedAt, @LastModified);
            SELECT last_insert_rowid();
        ";
        return connection.ExecuteScalar<long>(sql, site);
    }

    public IEnumerable<Site> GetAll()
    {
        using var connection = new SqliteConnection(_connectionString);
        return connection.Query<Site>("SELECT site_id SiteId, site_name SiteName, site_url SiteUrl, notes_encrypted NotesEncrypted, created_at CreatedAt, last_modified LastModified FROM Sites");
    }
    
    public Site? GetById(long id)
    {
         using var connection = new SqliteConnection(_connectionString);
         return connection.QuerySingleOrDefault<Site>("SELECT * FROM Sites WHERE site_id = @Id", new { Id = id });
    }
    
    public string DecryptNotes(Site site)
    {
        return CryptoService.AesDecrypt(site.NotesEncrypted ?? "", _fieldEncryptionPassword);
    }
}
