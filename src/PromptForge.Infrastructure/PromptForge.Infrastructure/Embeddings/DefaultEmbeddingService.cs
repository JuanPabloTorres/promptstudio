using PromptForge.Core;
using System.Security.Cryptography;
using System.Text;

namespace PromptForge.Infrastructure.Embeddings;

public class DefaultEmbeddingService : IEmbeddingService
{
    public bool IsAvailable => false; // Ollama/local not implemented yet

    public float[]? GetEmbedding(string text)
    {
        // Fallback: not available
        return null;
    }

    public List<Guid> SimilaritySearch(string entityType, float[] queryVector, int topK = 5)
    {
        // Fallback: not available
        return new List<Guid>();
    }

    // Utility: Compute a hash for text (for change detection)
    public static string ComputeTextHash(string text)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(text));
        return Convert.ToBase64String(bytes);
    }
}
