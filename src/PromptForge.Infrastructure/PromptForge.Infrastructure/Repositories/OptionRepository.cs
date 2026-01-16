using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PromptForge.Core;

namespace PromptForge.Infrastructure.Repositories;

public class OptionRepository : IOptionRepository
{
    private readonly PromptForgeDbContext _db;
    private readonly ILogger<OptionRepository> _logger;

    public OptionRepository(PromptForgeDbContext db, ILogger<OptionRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    public PromptOption? GetById(Guid id)
    {
        _logger.LogInformation("OptionRepository.GetById Id={Id}", id);
        return _db.PromptOptions.Find(id);
    }

    public List<PromptOption> GetAll()
    {
        _logger.LogInformation("OptionRepository.GetAll");
        return _db.PromptOptions.ToList();
    }

    public void Add(PromptOption entity)
    {
        _logger.LogInformation("OptionRepository.Add Id={Id}, Title={Title}", entity.Id, entity.Title);
        _db.PromptOptions.Add(entity);
        _db.SaveChanges();
    }

    public void Update(PromptOption entity)
    {
        _logger.LogInformation("OptionRepository.Update Id={Id}, Title={Title}", entity.Id, entity.Title);
        var tracked = _db.PromptOptions.Local.FirstOrDefault(o => o.Id == entity.Id);
        if (tracked != null)
        {
            _db.Entry(tracked).CurrentValues.SetValues(entity);
        }
        else
        {
            _db.PromptOptions.Update(entity);
        }
        _db.SaveChanges();
    }

    public void Delete(Guid id)
    {
        _logger.LogInformation("OptionRepository.Delete Id={Id}", id);
        var e = _db.PromptOptions.Find(id);
        if (e != null)
        {
            _db.PromptOptions.Remove(e);
            _db.SaveChanges();
        }
    }

    // FTS5 search (Title, Content, Tags, Category) with pagination and bm25 ranking
    public List<PromptOption> Search(string query, int maxResults = 10, int pageNumber = 1)
    {
        _logger.LogInformation("OptionRepository.Search Query={Query} Max={Max} Page={Page}", query, maxResults, pageNumber);
        int pageSize = maxResults;
        int offset = (pageNumber - 1) * pageSize;
        
        var sql = @"
            SELECT po.* FROM PromptOptions po
            INNER JOIN PromptOptions_fts fts ON po.Id = fts.Id
            WHERE PromptOptions_fts MATCH $q 
            ORDER BY bm25(PromptOptions_fts) ASC
            LIMIT $pageSize OFFSET $offset";
        
        var qParam = new SqliteParameter("$q", query);
        var sizeParam = new SqliteParameter("$pageSize", pageSize);
        var offsetParam = new SqliteParameter("$offset", offset);
        return _db.PromptOptions.FromSqlRaw(sql, qParam, sizeParam, offsetParam).ToList();
    }
}
