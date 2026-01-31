```sql
-- Main table for sites/services
CREATE TABLE Sites (
    site_id INTEGER PRIMARY KEY AUTOINCREMENT,
    site_name TEXT NOT NULL,              -- "GitHub"
    site_url TEXT,                        -- "https://github.com"
    notes_encrypted BLOB,                 -- encrypted notes
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
    last_modified DATETIME DEFAULT CURRENT_TIMESTAMP
);
```
```sql
-- Log table of Main table for sites/services
CREATE TABLE SitesLog (
    log_id INTEGER PRIMARY KEY AUTOINCREMENT,
    site_id INTEGER NOT NULL,
    site_name TEXT NOT NULL,              -- "GitHub"
    site_url TEXT,                        -- "https://github.com"
    notes_encrypted BLOB,                 -- encrypted notes
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
    last_modified DATETIME DEFAULT CURRENT_TIMESTAMP,
    logged_at DATETIME DEFAULT CURRENT_TIMESTAMP,
    log_type TEXT DEFAULT 'UPDATE',
);
```

```sql
-- Accounts per site (multiple accounts per site)
CREATE TABLE Accounts (
    account_id INTEGER PRIMARY KEY AUTOINCREMENT,
    site_id INTEGER NOT NULL,
    username TEXT NOT NULL,               -- "user1@email.com" or plaintext username
    display_name TEXT,                    -- optional: "Work Account", "Personal"
    totp_secret_encrypted BLOB,           -- encrypted TOTP secret
    totp_url_encrypted BLOB,              -- encrypted TOTP Url
    is_active BOOLEAN DEFAULT 1,          -- soft delete
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
    last_modified DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (site_id) REFERENCES Sites(site_id) ON DELETE CASCADE
);
```

```sql
-- Log table of Accounts
CREATE TABLE AccountsLog (
    log_id INTEGER PRIMARY KEY AUTOINCREMENT,
    account_id INTEGER NOT NULL,
    site_id INTEGER NOT NULL,
    username TEXT NOT NULL,               -- "user1@email.com" or plaintext username
    display_name TEXT,                    -- optional: "Work Account", "Personal"
    totp_secret_encrypted BLOB,           -- encrypted TOTP secret
    totp_url_encrypted BLOB,              -- encrypted TOTP Url
    is_active BOOLEAN DEFAULT 1,          -- soft delete
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP,
    last_modified DATETIME DEFAULT CURRENT_TIMESTAMP,
    logged_at DATETIME DEFAULT CURRENT_TIMESTAMP,
    log_type TEXT DEFAULT 'UPDATE',
    FOREIGN KEY (site_id) REFERENCES Sites(site_id) ON DELETE CASCADE
);
```