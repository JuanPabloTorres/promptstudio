# Database Initialization & Migration Strategy

## Current Approach: EnsureCreated (MVP)

### Why EnsureCreated?
PromptForge MVP uses **EF Core `EnsureCreated()`** for database initialization instead of formal migrations. This approach:
- **Minimal setup**: No migration scaffolding required.
- **Single responsibility**: Schema is defined in `PromptForgeDbContext.cs` via `OnModelCreating()`.
- **Fast first run**: Database and FTS5 tables are created and seeded in one call.
- **Developer-friendly**: Changes to models are immediately reflected on next EnsureCreated call.

### How It Works

1. **Startup (`App.xaml.cs`)**:
   - DI creates `PromptForgeDbContext`.
   - `DbInitializer.Initialize(db)` is called once at application startup.

2. **DbInitializer.cs**:
   - `db.Database.EnsureCreated()` — creates SQLite file and tables if they do not exist.
   - `EnableFts5()` — creates FTS5 virtual tables for full-text search.
   - `SeedData()` — inserts starter PromptOptions and PromptTemplates (idempotent).

3. **Model Configuration (`PromptForgeDbContext.cs`)**:
   - Indexes are defined in `OnModelCreating()` for frequently queried fields.
   - JSON conversions are configured for List<T> properties.
   - Relationships are configured (e.g., Sections marked as Ignore if not persisted directly).

### Limitations & Future Path

**Current limitations:**
- **No version control**: Database schema changes are not tracked as migrations.
- **No rollback**: If schema changes break existing data, manual recovery is required.
- **Schema documentation**: The source of truth is code, not a migration file.

**Path to Migrations (Post-MVP)**

When the application enters production or requires versioned schema control:

1. **Create a migration**:
   ```bash
   dotnet ef migrations add InitialCreate --project src/PromptForge.Infrastructure/PromptForge.Infrastructure/
   ```

2. **Update DbInitializer to use Migrate()**:
   ```csharp
   public static void Initialize(PromptForgeDbContext db)
   {
       // db.Database.EnsureCreated(); // OLD: remove for migrations
       db.Database.Migrate(); // NEW: uses migration history
       EnableFts5(db);
       SeedData(db);
   }
   ```

3. **Create migrations for all future schema changes**:
   ```bash
   dotnet ef migrations add AddMyNewFeature --project src/PromptForge.Infrastructure/PromptForge.Infrastructure/
   ```

### Data Integrity

- **Seeding is idempotent**: `SeedData()` checks `!db.PromptOptions.Any()` before inserting starter data.
- **FTS5 is re-created safely**: `CREATE VIRTUAL TABLE IF NOT EXISTS` syntax prevents errors on re-runs.
- **No data loss**: `EnsureCreated()` does NOT drop tables if they exist.

### Local Development

Developers do NOT need to manage migrations during MVP. To reset the database:
```bash
# Delete the local database file
rm promptforge.db
# Next app run will recreate it
```

### Configuration

Database connection string is hardcoded in `App.xaml.cs`:
```csharp
options.UseSqlite("Data Source=promptforge.db")
```

For production or custom paths, this can be moved to `appsettings.json` later.

---

## Summary

| Aspect | Current (MVP) | Post-MVP (Recommended) |
|--------|---------------|------------------------|
| Schema control | EF Core code + EnsureCreated | Migrations |
| Version tracking | None | Migration history |
| Rollback | Manual | `dotnet ef database update <migration>` |
| Developer friction | Low | Medium (but safer) |

This strategy balances MVP speed with a clear path to production-grade database management.
