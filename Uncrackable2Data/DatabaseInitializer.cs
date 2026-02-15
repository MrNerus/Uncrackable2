using Dapper;
using Microsoft.Data.Sqlite;

namespace Uncrackable2Data;

public class DatabaseInitializer
{
    private readonly string _connectionString;

    public DatabaseInitializer(string dbPath, string password)
    {
        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = dbPath,
            Password = password,
        };
        _connectionString = builder.ToString();
        
        SQLitePCL.Batteries_V2.Init();
    }

    public void Initialize()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        
        var createSitesTable = @"
            CREATE TABLE IF NOT EXISTS Sites (
                site_id INTEGER PRIMARY KEY AUTOINCREMENT,
                site_name TEXT NOT NULL,
                site_url TEXT,
                notes_encrypted BLOB,
                created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
                last_modified DATETIME DEFAULT CURRENT_TIMESTAMP
            );";

        var createSitesLogTable = @"
            CREATE TABLE IF NOT EXISTS SitesLog (
                log_id INTEGER PRIMARY KEY AUTOINCREMENT,
                site_id INTEGER NOT NULL,
                site_name TEXT NOT NULL,
                site_url TEXT,
                notes_encrypted BLOB,
                created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
                last_modified DATETIME DEFAULT CURRENT_TIMESTAMP,
                logged_at DATETIME DEFAULT CURRENT_TIMESTAMP,
                log_type TEXT DEFAULT 'UPDATE'
            );";

        var createAccountsTable = @"
            CREATE TABLE IF NOT EXISTS Accounts (
                account_id INTEGER PRIMARY KEY AUTOINCREMENT,
                site_id INTEGER NOT NULL,
                username TEXT NOT NULL,
                display_name TEXT,
                password_encrypted BLOB,
                totp_secret_encrypted BLOB,
                totp_url_encrypted BLOB,
                is_active BOOLEAN DEFAULT 1,
                created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
                last_modified DATETIME DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY (site_id) REFERENCES Sites(site_id) ON DELETE CASCADE
            );";

        var createAccountsLogTable = @"
             CREATE TABLE IF NOT EXISTS AccountsLog (
                log_id INTEGER PRIMARY KEY AUTOINCREMENT,
                account_id INTEGER NOT NULL,
                site_id INTEGER NOT NULL,
                username TEXT NOT NULL,
                display_name TEXT,
                password_encrypted BLOB,
                totp_secret_encrypted BLOB, 
                totp_url_encrypted BLOB,
                is_active BOOLEAN DEFAULT 1,
                created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
                last_modified DATETIME DEFAULT CURRENT_TIMESTAMP,
                logged_at DATETIME DEFAULT CURRENT_TIMESTAMP,
                log_type TEXT DEFAULT 'UPDATE',
                FOREIGN KEY (site_id) REFERENCES Sites(site_id) ON DELETE CASCADE
            );";

        connection.Execute(createSitesTable);
        connection.Execute(createSitesLogTable);
        connection.Execute(createAccountsTable);
        connection.Execute(createAccountsLogTable);
        
        // Migration: Check if password_encrypted exists in Accounts, if not add it.
        // Simple check: PRAGMA table_info(Accounts)
        var columns = connection.Query<string>("SELECT name FROM pragma_table_info('Accounts')");
        if (!columns.Contains("password_encrypted"))
        {
            connection.Execute("ALTER TABLE Accounts ADD COLUMN password_encrypted BLOB");
        }
        
        var logColumns = connection.Query<string>("SELECT name FROM pragma_table_info('AccountsLog')");
        if (!logColumns.Contains("password_encrypted"))
        {
            connection.Execute("ALTER TABLE AccountsLog ADD COLUMN password_encrypted BLOB");
        }
    }
    
    public string ConnectionString => _connectionString;
}
