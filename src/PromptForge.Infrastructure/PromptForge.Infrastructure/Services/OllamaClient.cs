using System.Net.Http;
using System.Text.Json;
using PromptForge.Core;
using Microsoft.Extensions.Logging;

namespace PromptForge.Infrastructure.Services;

/// <summary>
/// OllamaClient: Communicates with local Ollama service for AI suggestions.
/// Gracefully handles offline/unavailable Ollama with logging.
/// </summary>
public class OllamaClient : IOllamaClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<OllamaClient> _logger;
    private const string OllamaBaseUrl = "http://localhost:11434";
    private const string GenerateEndpoint = "/api/generate";
    private const int TimeoutSeconds = 30;

    public bool IsAvailable
    {
        get
        {
            try
            {
                var checkUrl = $"{OllamaBaseUrl}/api/tags";
                var request = new HttpRequestMessage(HttpMethod.Get, checkUrl);
                request.Headers.Add("Accept", "application/json");
                
                var cts = new System.Threading.CancellationTokenSource(TimeSpan.FromSeconds(3));
                var response = _httpClient.Send(request, HttpCompletionOption.ResponseHeadersRead, cts.Token);
                
                var isAvailable = response.IsSuccessStatusCode;
                _logger.LogInformation($"Ollama availability check: {isAvailable} (Status: {response.StatusCode})");
                return isAvailable;
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"Ollama availability check failed: {ex.Message}");
                return false;
            }
        }
    }

    public OllamaClient(ILogger<OllamaClient> logger)
    {
        _logger = logger;
        _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(TimeoutSeconds) };
    }

    /// <summary>
    /// Suggest PromptOptions using Ollama AI with field-specific context.
    /// </summary>
    public List<PromptOption> SuggestOptionsWithAI(string input, string category, int maxResults = 5)
    {
        if (!IsAvailable)
        {
            _logger.LogInformation("Ollama not available; skipping suggestion.");
            return new();
        }

        try
        {
            var prompt = BuildFieldSpecificPrompt(input, category, maxResults);
            var requestBody = new { model = "llama3.1:8b", prompt, stream = false };
            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var response = _httpClient.PostAsync($"{OllamaBaseUrl}{GenerateEndpoint}", content).Result;
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning($"Ollama returned {response.StatusCode}");
                return new();
            }

            var responseJson = response.Content.ReadAsStringAsync().Result;
            using var doc = JsonDocument.Parse(responseJson);
            var responseText = doc.RootElement.GetProperty("response").GetString() ?? "";

            var lines = responseText.Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Take(maxResults)
                .Select(line => new PromptOption
                {
                    Id = Guid.NewGuid(),
                    Title = line.Trim(),
                    Category = category,
                    Content = line.Trim(),
                    UpdatedAt = DateTime.UtcNow,
                    Tags = new() { "ollama-generated" }
                })
                .ToList();

            _logger.LogInformation($"Ollama generated {lines.Count} suggestions for {category}");
            return lines;
        }
        catch (Exception ex)
        {
            _logger.LogWarning($"Ollama suggestion failed: {ex.Message}");
            return new();
        }
    }

    private string BuildFieldSpecificPrompt(string input, string category, int maxResults)
    {
        return category.ToLowerInvariant() switch
        {
            "objective" => $"Based on this context: {input}\n\nGenerate {maxResults} clear, specific objective statements. Each should define WHAT to achieve, not HOW.\nExamples: 'Analyze customer feedback to identify key pain points', 'Generate SEO-optimized product descriptions'.\nList ONLY the objectives, one per line.",
            
            "context" => $"Given this objective: {input}\n\nGenerate {maxResults} specific contextual details that help an AI understand background. Include relevant industry, domain, or situational facts.\nExamples: 'This is for B2B SaaS CRM platform', 'Customer survey responses from Q3 2024'.\nList ONLY the context items, one per line.",
            
            "role" => $"For this task: {input}\n\nGenerate {maxResults} specific AI persona/role definitions. Describe WHO the AI is and their expertise.\nExamples: 'Senior UX researcher with 10+ years experience', 'Cloud architect specializing in AWS infrastructure'.\nList ONLY the roles, one per line.",
            
            "inputs" => $"For this prompt: {input}\n\nGenerate {maxResults} specific input variables or data types the AI should expect. Be concrete about format and content.\nExamples: 'Customer review text (max 500 chars)', 'JSON array of transactions with date, amount, category'.\nList ONLY the input specs, one per line.",
            
            "task" => $"For this objective: {input}\n\nGenerate {maxResults} specific, actionable tasks the AI should perform. Each task should be atomic and measurable.\nExamples: 'Identify sentiment and extract 3-5 key themes', 'Generate title, description, and 5 relevant keywords'.\nList ONLY the tasks, one per line.",
            
            "output_format" => $"For these tasks: {input}\n\nGenerate {maxResults} specific output format definitions. Specify structure, data types, required elements.\nExamples: 'JSON with sentiment, confidence (0-100), themes (array)', 'Markdown table: Feature | Benefit | Evidence'.\nList ONLY the formats, one per line.",
            
            "rules" => $"For this prompt: {input}\n\nGenerate {maxResults} specific constraints, rules, best practices the AI must follow. Be explicit about boundaries.\nExamples: 'Never include PII or names', 'Limit to 300 words', 'Always cite sources'.\nList ONLY the rules, one per line.",
            
            "iteration" => $"For improving results: {input}\n\nGenerate {maxResults} specific refinement strategies or follow-up techniques to improve quality.\nExamples: 'Request examples if confidence below 80%', 'Ask for reformatting if output exceeds limit'.\nList ONLY the strategies, one per line.",
            
            _ => $"Generate {maxResults} concise, specific suggestions based on: {input}\nList only the suggestions, one per line."
        };
    }

    /// <summary>
    /// Rewrite option content using Ollama.
    /// </summary>
    public string RewriteOptionContent(string content, string instruction)
    {
        if (!IsAvailable) return content;

        try
        {
            var prompt = $"Rewrite the following text according to: {instruction}\n\nOriginal: {content}";
            var requestBody = new { model = "mistral", prompt, stream = false };
            var json = JsonSerializer.Serialize(requestBody);
            var httpContent = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

            var response = _httpClient.PostAsync($"{OllamaBaseUrl}{GenerateEndpoint}", httpContent).Result;
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning($"Ollama rewrite failed with {response.StatusCode}");
                return content;
            }

            var responseJson = response.Content.ReadAsStringAsync().Result;
            using var doc = JsonDocument.Parse(responseJson);
            var rewritten = doc.RootElement.GetProperty("response").GetString() ?? content;

            _logger.LogInformation("Ollama rewrite successful");
            return rewritten;
        }
        catch (Exception ex)
        {
            _logger.LogWarning($"Ollama rewrite exception: {ex.Message}");
            return content;
        }
    }
}
