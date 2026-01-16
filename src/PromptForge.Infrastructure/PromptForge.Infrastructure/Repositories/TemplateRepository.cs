using Microsoft.EntityFrameworkCore;
using PromptForge.Core;

namespace PromptForge.Infrastructure.Repositories;

public class TemplateRepository : ITemplateRepository
{
    private readonly PromptForgeDbContext _db;
    public TemplateRepository(PromptForgeDbContext db) => _db = db;

    public PromptTemplate? GetById(Guid id) => _db.PromptTemplates.Find(id);
    public List<PromptTemplate> GetAll() => _db.PromptTemplates.ToList();
    public void Add(PromptTemplate entity) { _db.PromptTemplates.Add(entity); _db.SaveChanges(); }
    public void Update(PromptTemplate entity) { _db.PromptTemplates.Update(entity); _db.SaveChanges(); }
    public void Delete(Guid id) { var e = _db.PromptTemplates.Find(id); if (e != null) { _db.PromptTemplates.Remove(e); _db.SaveChanges(); } }
}
