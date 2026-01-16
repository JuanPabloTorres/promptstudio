using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PromptForge.Core;

namespace PromptForge.Infrastructure.Repositories;

public class PromptRepository : IPromptRepository
{
    private readonly PromptForgeDbContext _db;
    private readonly ILogger<PromptRepository> _logger;

    public PromptRepository(PromptForgeDbContext db, ILogger<PromptRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    // Async CRUD methods
    public async Task<PromptDocument?> GetByIdAsync(Guid id)
    {
        _logger.LogInformation("PromptRepository.GetByIdAsync Id={Id}", id);
        return await _db.PromptDocuments.FindAsync(id);
    }

    public async Task<List<PromptDocument>> GetAllAsync()
    {
        _logger.LogInformation("PromptRepository.GetAllAsync");
        return await _db.PromptDocuments.ToListAsync();
    }

    public async Task AddAsync(PromptDocument entity)
    {
        _logger.LogInformation("PromptRepository.AddAsync Id={Id}, Title={Title}", entity.Id, entity.Title);
        _db.PromptDocuments.Add(entity);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(PromptDocument entity)
    {
        _logger.LogInformation("PromptRepository.UpdateAsync Id={Id}, Title={Title}", entity.Id, entity.Title);
        _db.PromptDocuments.Update(entity);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        _logger.LogInformation("PromptRepository.DeleteAsync Id={Id}", id);
        var e = await _db.PromptDocuments.FindAsync(id);
        if (e != null)
        {
            _db.PromptDocuments.Remove(e);
            await _db.SaveChangesAsync();
        }
    }

    // Sync methods (for backward compat)
    public PromptDocument? GetById(Guid id)
    {
        _logger.LogInformation("PromptRepository.GetById Id={Id}", id);
        return _db.PromptDocuments.Find(id);
    }

    public List<PromptDocument> GetAll()
    {
        _logger.LogInformation("PromptRepository.GetAll");
        return _db.PromptDocuments.ToList();
    }

    public void Add(PromptDocument entity)
    {
        _logger.LogInformation("PromptRepository.Add Id={Id}, Title={Title}", entity.Id, entity.Title);
        _db.PromptDocuments.Add(entity);
        _db.SaveChanges();
    }

    public void Update(PromptDocument entity)
    {
        _logger.LogInformation("PromptRepository.Update Id={Id}, Title={Title}", entity.Id, entity.Title);
        _db.PromptDocuments.Update(entity);
        _db.SaveChanges();
    }

    public void Delete(Guid id)
    {
        _logger.LogInformation("PromptRepository.Delete Id={Id}", id);
        var e = _db.PromptDocuments.Find(id);
        if (e != null)
        {
            _db.PromptDocuments.Remove(e);
            _db.SaveChanges();
        }
    }

    // FTS5 search (Title, Description, Tags) with pagination and bm25 ranking
    public List<PromptDocument> Search(string query, int maxResults = 10, int pageNumber = 1)
    {
        _logger.LogInformation("PromptRepository.Search Query={Query} Max={Max} Page={Page}", query, maxResults, pageNumber);
        int pageSize = maxResults;
        int offset = (pageNumber - 1) * pageSize;
        
        var sql = @"
            SELECT pd.* FROM PromptDocuments pd
            INNER JOIN PromptDocuments_fts fts ON pd.Id = fts.Id
            WHERE PromptDocuments_fts MATCH $q 
            ORDER BY bm25(PromptDocuments_fts) ASC
            LIMIT $pageSize OFFSET $offset";
        
        var qParam = new SqliteParameter("$q", query);
        var sizeParam = new SqliteParameter("$pageSize", pageSize);
        var offsetParam = new SqliteParameter("$offset", offset);
        return _db.PromptDocuments.FromSqlRaw(sql, qParam, sizeParam, offsetParam).ToList();
    }
}
