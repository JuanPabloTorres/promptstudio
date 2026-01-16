using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PromptForge.Core;
using PromptForge.Infrastructure.Embeddings;
using PromptForge.Infrastructure.Repositories;

namespace PromptForge.Infrastructure;

public static class DbInitializer
{
    public static void Initialize(PromptForgeDbContext db)
    {
        db.Database.EnsureCreated();
        EnableFts5(db);
        SeedData(db);
        CreateFts5Triggers(db);
        PopulateFts5(db);
    }

    public static void LogDiagnostics(PromptForgeDbContext db, ILogger logger)
    {
        try
        {
            var conn = db.Database.GetDbConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT name FROM sqlite_master WHERE type='table' ORDER BY name";
            using var reader = cmd.ExecuteReader();
            var tables = new List<string>();
            while (reader.Read()) tables.Add(reader.GetString(0));
            logger.LogInformation("SQLite tables: {Tables}", string.Join(", ", tables));
            reader.Close();

            int Count(string table)
            {
                using var c2 = conn.CreateCommand();
                c2.CommandText = $"SELECT COUNT(*) FROM {table}";
                try { return Convert.ToInt32(c2.ExecuteScalar()); }
                catch { return -1; }
            }

            logger.LogInformation("Counts - PromptOptions={PromptOptions}, PromptDocuments={PromptDocuments}, PromptOptions_fts={PromptOptionsFts}, PromptDocuments_fts={PromptDocumentsFts}",
                Count("PromptOptions"), Count("PromptDocuments"), Count("PromptOptions_fts"), Count("PromptDocuments_fts"));
            conn.Close();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Db diagnostics failed");
        }
    }

    private static void EnableFts5(PromptForgeDbContext db)
    {
        // Create FTS5 virtual tables if not exist
        var conn = db.Database.GetDbConnection();
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            CREATE VIRTUAL TABLE IF NOT EXISTS PromptOptions_fts USING fts5(Id UNINDEXED, Title, Content, Tags, Category);
            CREATE VIRTUAL TABLE IF NOT EXISTS PromptDocuments_fts USING fts5(Id UNINDEXED, Title, Description, Tags);
        ";
        cmd.ExecuteNonQuery();
        conn.Close();
    }

    private static void CreateFts5Triggers(PromptForgeDbContext db)
    {
        // Create FTS5 sync triggers for PromptOptions
        var conn = db.Database.GetDbConnection();
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            DROP TRIGGER IF EXISTS PromptOptions_ai;
            DROP TRIGGER IF EXISTS PromptOptions_ad;
            DROP TRIGGER IF EXISTS PromptOptions_au;
            
            CREATE TRIGGER PromptOptions_ai AFTER INSERT ON PromptOptions BEGIN
              INSERT INTO PromptOptions_fts(Id, Title, Content, Tags, Category) VALUES (new.Id, new.Title, new.Content, new.Tags, new.Category);
            END;
            
            CREATE TRIGGER PromptOptions_ad AFTER DELETE ON PromptOptions BEGIN
              DELETE FROM PromptOptions_fts WHERE Id = old.Id;
            END;
            
            CREATE TRIGGER PromptOptions_au AFTER UPDATE ON PromptOptions BEGIN
              UPDATE PromptOptions_fts SET Title = new.Title, Content = new.Content, Tags = new.Tags, Category = new.Category WHERE Id = new.Id;
            END;

            DROP TRIGGER IF EXISTS PromptDocuments_ai;
            DROP TRIGGER IF EXISTS PromptDocuments_ad;
            DROP TRIGGER IF EXISTS PromptDocuments_au;
            
            CREATE TRIGGER PromptDocuments_ai AFTER INSERT ON PromptDocuments BEGIN
              INSERT INTO PromptDocuments_fts(Id, Title, Description, Tags) VALUES (new.Id, new.Title, new.Description, new.Tags);
            END;
            
            CREATE TRIGGER PromptDocuments_ad AFTER DELETE ON PromptDocuments BEGIN
              DELETE FROM PromptDocuments_fts WHERE Id = old.Id;
            END;
            
            CREATE TRIGGER PromptDocuments_au AFTER UPDATE ON PromptDocuments BEGIN
              UPDATE PromptDocuments_fts SET Title = new.Title, Description = new.Description, Tags = new.Tags WHERE Id = new.Id;
            END;
        ";
        cmd.ExecuteNonQuery();
        conn.Close();
    }

    private static void SeedData(PromptForgeDbContext db)
    {
        if (!db.PromptOptions.Any())
        {
            db.PromptOptions.Add(new PromptOption
            {
                Id = Guid.NewGuid(),
                Title = "Summarize Text",
                Content = "Summarize the following text in clear, concise language.",
                Category = "Task",
                Tags = new List<string> { "summary", "text" },
                Compatibility = null,
                UpdatedAt = DateTime.UtcNow
            });
        }
        if (!db.PromptTemplates.Any())
        {
            db.PromptTemplates.Add(new PromptTemplate
            {
                Id = Guid.NewGuid(),
                Name = "General Purpose",
                Description = "A starter template for general prompts.",
                Sections = new List<PromptSection>()
            });
        }
        db.SaveChanges();
    }

    private static void PopulateFts5(PromptForgeDbContext db)
    {
        // Populate FTS5 tables with existing data
        var conn = db.Database.GetDbConnection();
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO PromptOptions_fts(Id, Title, Content, Tags, Category)
            SELECT Id, Title, Content, Tags, Category FROM PromptOptions
            WHERE Id NOT IN (SELECT Id FROM PromptOptions_fts);
            
            INSERT INTO PromptDocuments_fts(Id, Title, Description, Tags)
            SELECT Id, Title, Description, Tags FROM PromptDocuments
            WHERE Id NOT IN (SELECT Id FROM PromptDocuments_fts);
        ";
        cmd.ExecuteNonQuery();
        conn.Close();
    }
}
