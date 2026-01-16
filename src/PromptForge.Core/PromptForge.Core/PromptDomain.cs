using System;
using System.Collections.Generic;

namespace PromptForge.Core;

public class EmbeddingRecord
{
    public Guid Id { get; set; }
    public string EntityType { get; set; } = string.Empty; // e.g., "PromptOption", "PromptDocument"
    public Guid EntityId { get; set; }
    public string TextHash { get; set; } = string.Empty;
    public byte[]? VectorBlob { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public interface IEmbeddingService
{
    /// <summary>
    /// Returns a vector embedding for the given text, or null if unavailable.
    /// </summary>
    float[]? GetEmbedding(string text);

    /// <summary>
    /// Returns top K entity IDs by cosine similarity, or empty if unavailable.
    /// </summary>
    List<Guid> SimilaritySearch(string entityType, float[] queryVector, int topK = 5);
    
    /// <summary>
    /// Returns true if embeddings are available.
    /// </summary>
    bool IsAvailable { get; }
}

public enum SectionType
{
    Objective,
    Context,
    Role,
    Inputs,
    Task,
    OutputFormat,
    Rules,
    Iteration
}

public enum FieldMode
{
    Select,
    Custom,
    Mixed
}

public class PromptDocument
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int Version { get; set; }
    public bool IsFavorite { get; set; }
    public List<PromptSection> Sections { get; set; } = new();
}

public class PromptSection
{
    public Guid Id { get; set; }
    public SectionType SectionType { get; set; }
    public int Order { get; set; }
    public bool IsEnabled { get; set; } = true;
    public List<PromptField> Fields { get; set; } = new();
}

public class PromptField
{
    public Guid Id { get; set; }
    public string FieldKey { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public FieldMode FieldMode { get; set; }
    public bool IsRequired { get; set; }
    public Guid? SelectedOptionId { get; set; }
    public string? CustomText { get; set; }
}

public class PromptOption
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty; // Role, OutputFormat, ValidationRule, etc.
    public List<string> Tags { get; set; } = new();
    public string? Compatibility { get; set; } // JSON or simple string for compatibility metadata
    public DateTime UpdatedAt { get; set; }
}

public class PromptTemplate
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<PromptSection> Sections { get; set; } = new();
}

public class PromptVariable
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? DefaultValue { get; set; }
    public bool IsRequired { get; set; }
}

// Core service interfaces
public interface IPromptComposer
{
    string Compose(PromptDocument document);
}

public interface IPromptValidator
{
    List<string> Validate(PromptDocument document);
}

public interface IOptionSuggestionService
{
    List<PromptOption> SuggestOptions(string input, string category, int maxResults = 5);
}

public interface IOllamaClient
{
    bool IsAvailable { get; }
    List<PromptOption> SuggestOptionsWithAI(string input, string category, int maxResults = 5);
    string RewriteOptionContent(string content, string instruction);
}

public interface IRepository<T>
{
    T? GetById(Guid id);
    List<T> GetAll();
    void Add(T entity);
    void Update(T entity);
    void Delete(Guid id);
}

public interface IPromptRepository : IRepository<PromptDocument> { }
public interface ITemplateRepository : IRepository<PromptTemplate> { }
public interface IOptionRepository : IRepository<PromptOption> { }
