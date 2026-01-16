using Microsoft.EntityFrameworkCore;
using PromptForge.Core;
using System.Text.Json;

namespace PromptForge.Infrastructure;

public class PromptForgeDbContext : DbContext
{
    public DbSet<PromptDocument> PromptDocuments { get; set; } = null!;
    public DbSet<PromptOption> PromptOptions { get; set; } = null!;
    public DbSet<PromptTemplate> PromptTemplates { get; set; } = null!;
    public DbSet<EmbeddingRecord> EmbeddingRecords { get; set; } = null!;

    public PromptForgeDbContext(DbContextOptions<PromptForgeDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // PromptOption FTS5
        modelBuilder.Entity<PromptOption>()
            .ToTable("PromptOptions");
        modelBuilder.Entity<PromptOption>()
            .HasIndex(o => o.UpdatedAt);
        modelBuilder.Entity<PromptOption>()
            .HasIndex(o => o.Category);
        modelBuilder.Entity<PromptOption>()
            .HasIndex(o => o.Title);
        modelBuilder.Entity<PromptOption>()
            .Property(o => o.Tags)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>()
            );

        // PromptDocument FTS5
        modelBuilder.Entity<PromptDocument>()
            .ToTable("PromptDocuments");
        modelBuilder.Entity<PromptDocument>()
            .HasIndex(d => d.UpdatedAt);
        modelBuilder.Entity<PromptDocument>()
            .HasIndex(d => d.Title);
        modelBuilder.Entity<PromptDocument>()
            .HasIndex(d => d.IsFavorite);
        modelBuilder.Entity<PromptDocument>()
            .Property(d => d.Tags)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>()
            );
        modelBuilder.Entity<PromptDocument>()
            .Ignore(d => d.Sections); // Sections handled separately

        // PromptTemplate
        modelBuilder.Entity<PromptTemplate>()
            .ToTable("PromptTemplates");
        modelBuilder.Entity<PromptTemplate>()
            .Property(t => t.Sections)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<PromptSection>>(v, (JsonSerializerOptions?)null) ?? new List<PromptSection>()
            );

        // EmbeddingRecord
        modelBuilder.Entity<EmbeddingRecord>()
            .ToTable("EmbeddingRecords");
        modelBuilder.Entity<EmbeddingRecord>()
            .HasIndex(e => new { e.EntityType, e.EntityId });
    }
}
