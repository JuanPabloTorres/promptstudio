
using PromptForge.Core;
using Microsoft.EntityFrameworkCore;
using PromptForge.Infrastructure.Embeddings;
using PromptForge.Infrastructure.Repositories;

namespace PromptForge.Infrastructure.Services;

public class OptionSuggestionService : IOptionSuggestionService
{
    private readonly OptionRepository _optionRepo;
    private readonly EmbeddingRepository _embeddingRepo;
    private readonly IEmbeddingService _embeddingService;

    public OptionSuggestionService(OptionRepository optionRepo, EmbeddingRepository embeddingRepo, IEmbeddingService embeddingService)
    {
        _optionRepo = optionRepo;
        _embeddingRepo = embeddingRepo;
        _embeddingService = embeddingService;
    }

    public List<PromptOption> SuggestOptions(string input, string category, int maxResults = 5)
    {
        // 1. FTS5 search with pagination and ranking
        var ftsResults = _optionRepo.Search(input, maxResults, pageNumber: 1);
        if (!_embeddingService.IsAvailable)
            return ftsResults;

        // 2. If embeddings available, re-rank by similarity
        var embedding = _embeddingService.GetEmbedding(input);
        if (embedding == null)
            return ftsResults;
        var similarIds = _embeddingService.SimilaritySearch("PromptOption", embedding, maxResults);
        var allOptions = _optionRepo.GetAll();
        var similarOptions = allOptions.Where(o => similarIds.Contains(o.Id)).ToList();
        // Blend FTS and embedding results (simple union, prioritize embedding)
        return similarOptions.Concat(ftsResults.Where(o => !similarIds.Contains(o.Id))).Take(maxResults).ToList();
    }
}
