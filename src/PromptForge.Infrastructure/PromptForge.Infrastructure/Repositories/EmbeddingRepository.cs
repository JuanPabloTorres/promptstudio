using Microsoft.EntityFrameworkCore;
using PromptForge.Core;

namespace PromptForge.Infrastructure.Repositories;

public class EmbeddingRepository
{
    private readonly PromptForgeDbContext _db;
    public EmbeddingRepository(PromptForgeDbContext db) => _db = db;

    public EmbeddingRecord? GetByEntity(string entityType, Guid entityId) =>
        _db.EmbeddingRecords.FirstOrDefault(e => e.EntityType == entityType && e.EntityId == entityId);

    public void AddOrUpdate(EmbeddingRecord record)
    {
        var existing = GetByEntity(record.EntityType, record.EntityId);
        if (existing != null)
        {
            existing.TextHash = record.TextHash;
            existing.VectorBlob = record.VectorBlob;
            existing.UpdatedAt = record.UpdatedAt;
            _db.EmbeddingRecords.Update(existing);
        }
        else
        {
            _db.EmbeddingRecords.Add(record);
        }
        _db.SaveChanges();
    }

    public List<EmbeddingRecord> GetAllForType(string entityType) =>
        _db.EmbeddingRecords.Where(e => e.EntityType == entityType).ToList();
}
