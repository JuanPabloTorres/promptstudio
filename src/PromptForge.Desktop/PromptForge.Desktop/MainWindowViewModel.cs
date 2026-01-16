using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PromptForge.Core;
using PromptForge.Infrastructure;
using PromptForge.Infrastructure.Repositories;
using Microsoft.Extensions.Logging;

namespace PromptForge.Desktop;

/// <summary>
/// Root ViewModel for MainWindow. Orchestrates child ViewModels and top-level commands.
/// </summary>
public partial class MainWindowViewModel : ObservableObject
{
    private readonly OptionsLibraryViewModel _optionsLibraryViewModel;
    private readonly PromptEditorViewModel _promptEditorViewModel;
    private readonly LivePreviewViewModel _livePreviewViewModel;
    private readonly PromptRepository _promptRepository;
    private readonly PromptForgeDbContext _db;
    private readonly IOllamaClient _ollamaClient;
    private readonly ILogger<MainWindowViewModel> _logger;

    private Guid _currentDocumentId = Guid.Empty;

    [ObservableProperty]
    private PromptDocument currentPrompt = new PromptDocument
    {
        Id = Guid.Empty,
        Title = "Untitled Prompt",
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow,
        Version = 1,
        Sections = CreateDefaultSections()
    };

    [ObservableProperty]
    private string windowTitle = "PromptStudio - Professional Prompt Engineering";

    [ObservableProperty]
    private string promptTitle = "Untitled Prompt";

    [ObservableProperty]
    private string statusMessage = "Ready";

    [ObservableProperty]
    private ObservableCollection<PromptOption> ollamaSuggestions = new();

    [ObservableProperty]
    private ObservableCollection<PromptDocument> savedPrompts = new();

    [ObservableProperty]
    private string activeFieldCategory = "task";

    [ObservableProperty]
    private PromptDocument? selectedPrompt;

    /// <summary>
    /// Reference to currently focused TextBox for formatting commands
    /// </summary>
    public static System.Windows.Controls.TextBox? ActiveTextBox { get; set; }

    public OptionsLibraryViewModel OptionsLibrary => _optionsLibraryViewModel;
    public PromptEditorViewModel PromptEditor => _promptEditorViewModel;
    public LivePreviewViewModel LivePreview => _livePreviewViewModel;

    // Formatting commands
    public IRelayCommand BoldCommand { get; }
    public IRelayCommand ItalicCommand { get; }
    public IRelayCommand UnderlineCommand { get; }
    public IRelayCommand BulletsCommand { get; }
    public IRelayCommand NumberingCommand { get; }
    public IRelayCommand IncreaseIndentCommand { get; }
    public IRelayCommand DecreaseIndentCommand { get; }
    public IRelayCommand AlignLeftCommand { get; }
    public IRelayCommand AlignCenterCommand { get; }
    public IRelayCommand AlignRightCommand { get; }
    public IRelayCommand InsertTableCommand { get; }

    public IRelayCommand NewPromptCommand { get; }
    public IAsyncRelayCommand SavePromptCommand { get; }
    public IAsyncRelayCommand DeletePromptCommand { get; }
    public IAsyncRelayCommand RefreshCommand { get; }
    public IAsyncRelayCommand AskOllamaCommand { get; }
    public IRelayCommand InsertOptionCommand { get; }
    public IAsyncRelayCommand LoadAllPromptsCommand { get; }
    public IRelayCommand LoadPromptCommand { get; }
    public IRelayCommand CopyPromptCommand { get; }

    public MainWindowViewModel(
        OptionsLibraryViewModel optionsLibraryViewModel,
        PromptEditorViewModel promptEditorViewModel,
        LivePreviewViewModel livePreviewViewModel,
        PromptRepository promptRepository,
        PromptForgeDbContext db,
        IOllamaClient ollamaClient,
        ILogger<MainWindowViewModel> logger)
    {
        _optionsLibraryViewModel = optionsLibraryViewModel;
        _promptEditorViewModel = promptEditorViewModel;
        _livePreviewViewModel = livePreviewViewModel;
        _promptRepository = promptRepository;
        _db = db;
        _ollamaClient = ollamaClient;
        _logger = logger;

        NewPromptCommand = new RelayCommand(OnNewPrompt);
        SavePromptCommand = new AsyncRelayCommand(OnSavePromptAsync);
        DeletePromptCommand = new AsyncRelayCommand(OnDeletePromptAsync);
        RefreshCommand = new AsyncRelayCommand(OnRefreshAsync);
        AskOllamaCommand = new AsyncRelayCommand(OnAskOllamaAsync);
        InsertOptionCommand = new RelayCommand(OnInsertOption);
        LoadAllPromptsCommand = new AsyncRelayCommand(OnLoadAllPromptsAsync);
        LoadPromptCommand = new RelayCommand(OnLoadPrompt);
        CopyPromptCommand = new RelayCommand(OnCopyPromptCommand);

        // Load all prompts on startup
        _ = OnLoadAllPromptsAsync();

        // Formatting commands (simple text manipulation for TextBox controls)
        BoldCommand = new RelayCommand(OnBoldCommand);
        ItalicCommand = new RelayCommand(OnItalicCommand);
        UnderlineCommand = new RelayCommand(OnUnderlineCommand);
        BulletsCommand = new RelayCommand(OnBulletsCommand);
        NumberingCommand = new RelayCommand(OnNumberingCommand);
        IncreaseIndentCommand = new RelayCommand(OnIncreaseIndentCommand);
        DecreaseIndentCommand = new RelayCommand(OnDecreaseIndentCommand);
        AlignLeftCommand = new RelayCommand(OnAlignLeftCommand);
        AlignCenterCommand = new RelayCommand(OnAlignCenterCommand);
        AlignRightCommand = new RelayCommand(OnAlignRightCommand);
        InsertTableCommand = new RelayCommand(OnInsertTableCommand);

        // Subscribe to editor changes: update preview and CurrentPrompt sections
        _promptEditorViewModel.PropertyChanged += (s, e) =>
        {
            UpdateCurrentPromptSectionsFromEditor();
            _livePreviewViewModel.UpdateFromEditor(_promptEditorViewModel, PromptTitle);
        };
    }

    private async Task OnLoadAllPromptsAsync()
    {
        try
        {
            var prompts = await _promptRepository.GetAllAsync();
            SavedPrompts.Clear();
            foreach (var p in prompts.OrderByDescending(x => x.UpdatedAt))
            {
                SavedPrompts.Add(p);
            }
            StatusMessage = $"Loaded {SavedPrompts.Count} saved prompts";
            _logger.LogInformation("Loaded {Count} prompts from database", SavedPrompts.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading prompts");
            StatusMessage = $"Error loading prompts: {ex.Message}";
        }
    }

    private void OnLoadPrompt()
    {
        try
        {
            if (SelectedPrompt == null)
            {
                StatusMessage = "No prompt selected";
                return;
            }

            _currentDocumentId = SelectedPrompt.Id;
            CurrentPrompt = SelectedPrompt;
            PromptTitle = SelectedPrompt.Title;
            WindowTitle = $"PromptStudio - {PromptTitle}";
            
            PopulateEditorFromDescription(SelectedPrompt.Description ?? string.Empty);
            _livePreviewViewModel.UpdateFromEditor(_promptEditorViewModel, PromptTitle);
            
            StatusMessage = $"Loaded '{PromptTitle}'";
            _logger.LogInformation("Loaded prompt: {Title}", PromptTitle);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading selected prompt");
            StatusMessage = $"Error: {ex.Message}";
        }
    }

    private void OnCopyPromptCommand()
    {
        try
        {
            if (string.IsNullOrEmpty(_livePreviewViewModel.ComposedPromptText))
            {
                StatusMessage = "Nothing to copy - create content first";
                return;
            }

            System.Windows.Clipboard.SetText(_livePreviewViewModel.ComposedPromptText);
            StatusMessage = "✓ Prompt copied to clipboard!";
            _logger.LogInformation("Prompt copied to clipboard");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error copying to clipboard");
            StatusMessage = $"Copy failed: {ex.Message}";
        }
    }

    private void OnInsertOption()
    {
        try
        {
            var selected = _optionsLibraryViewModel.SelectedOption;
            if (selected == null)
            {
                _logger.LogInformation("InsertOption: No option selected");
                return;
            }

            _logger.LogInformation("COMMAND=InsertOption START - Title={Title}, Category={Category}", selected.Title, selected.Category);

            // Determine target section based on category or default to Objective
            var targetSection = selected.Category.ToLowerInvariant() switch
            {
                "context" => "Context",
                "role" => "Role",
                "inputs" or "input" => "Inputs",
                "task" => "Task",
                "output" or "outputformat" or "format" => "OutputFormat",
                "rules" or "constraint" or "validation" => "Rules",
                "iteration" => "Iteration",
                _ => "Objective" // Default
            };

            // Insert content (append with newline if field not empty)
            var content = selected.Content;
            switch (targetSection)
            {
                case "Context":
                    _promptEditorViewModel.ContextText = AppendContent(_promptEditorViewModel.ContextText, content);
                    break;
                case "Role":
                    _promptEditorViewModel.RoleText = AppendContent(_promptEditorViewModel.RoleText, content);
                    break;
                case "Inputs":
                    _promptEditorViewModel.InputsText = AppendContent(_promptEditorViewModel.InputsText, content);
                    break;
                case "Task":
                    _promptEditorViewModel.TaskText = AppendContent(_promptEditorViewModel.TaskText, content);
                    break;
                case "OutputFormat":
                    _promptEditorViewModel.OutputFormatText = AppendContent(_promptEditorViewModel.OutputFormatText, content);
                    break;
                case "Rules":
                    _promptEditorViewModel.RulesText = AppendContent(_promptEditorViewModel.RulesText, content);
                    break;
                case "Iteration":
                    _promptEditorViewModel.IterationText = AppendContent(_promptEditorViewModel.IterationText, content);
                    break;
                default:
                    _promptEditorViewModel.ObjectiveText = AppendContent(_promptEditorViewModel.ObjectiveText, content);
                    break;
            }

            _logger.LogInformation("Inserted option '{Title}' into {Section}", selected.Title, targetSection);
            StatusMessage = $"Inserted '{selected.Title}' into {targetSection}";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inserting option");
            StatusMessage = $"Insert failed: {ex.Message}";
        }
    }

    private static string AppendContent(string existing, string newContent)
    {
        if (string.IsNullOrWhiteSpace(existing))
            return newContent;
        return existing + "\n\n" + newContent;
    }

    private void OnNewPrompt()
    {
        try
        {
            _logger.LogInformation("COMMAND=New START");
            _logger.LogInformation("CurrentPrompt: Id={Id}, Title={Title}", CurrentPrompt.Id, CurrentPrompt.Title);
            
            _currentDocumentId = Guid.Empty;
            WindowTitle = "PromptStudio - New Prompt";
            PromptTitle = "Untitled Prompt";
            _promptEditorViewModel.Clear();
            _livePreviewViewModel.Clear();

            CurrentPrompt = new PromptDocument
            {
                Id = Guid.Empty,
                Title = PromptTitle,
                Description = string.Empty,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Version = 1,
                IsFavorite = false,
                Tags = new() { "manual" },
                Sections = CreateDefaultSections()
            };
            
            StatusMessage = "New prompt created";
            _logger.LogInformation("New prompt created with Id={Id}", _currentDocumentId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating new prompt");
            StatusMessage = $"Error: {ex.Message}";
        }
    }

    private async Task OnSavePromptAsync()
    {
        try
        {
            _logger.LogInformation("COMMAND=Save START");
            _logger.LogInformation("CurrentPrompt: Id={Id}, Title={Title}", CurrentPrompt.Id, CurrentPrompt.Title);
            
            // Sync CurrentPrompt from UI and compose Description
            CurrentPrompt.Id = _currentDocumentId == Guid.Empty ? Guid.NewGuid() : _currentDocumentId;
            CurrentPrompt.Title = PromptTitle;
            CurrentPrompt.UpdatedAt = DateTime.UtcNow;
            UpdateCurrentPromptSectionsFromEditor();
            CurrentPrompt.Description = _livePreviewViewModel.ComposedPromptText;

            _logger.LogInformation("DB diagnostics BEFORE save:");
            DbInitializer.LogDiagnostics(_db, _logger);
            
            if (_currentDocumentId == Guid.Empty)
            {
                _currentDocumentId = CurrentPrompt.Id;
                await _promptRepository.AddAsync(CurrentPrompt);
                _logger.LogInformation("Prompt saved: {Title} (new)", CurrentPrompt.Title);
            }
            else
            {
                await _promptRepository.UpdateAsync(CurrentPrompt);
                _logger.LogInformation("Prompt updated: {Title}", CurrentPrompt.Title);
            }
            
            _logger.LogInformation("DB diagnostics AFTER save:");
            DbInitializer.LogDiagnostics(_db, _logger);

            WindowTitle = $"PromptStudio - {PromptTitle}";
            StatusMessage = $"Saved '{PromptTitle}' successfully";
            
            // Reload prompts list
            await OnLoadAllPromptsAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving prompt");
            StatusMessage = $"Save failed: {ex.Message}";
        }
    }

    private async Task OnDeletePromptAsync()
    {
        try
        {
            _logger.LogInformation("COMMAND=Delete START");
            _logger.LogInformation("CurrentPrompt: Id={Id}, Title={Title}", CurrentPrompt.Id, CurrentPrompt.Title);
            
            if (_currentDocumentId != Guid.Empty)
            {
                _logger.LogInformation("DB diagnostics BEFORE delete:");
                DbInitializer.LogDiagnostics(_db, _logger);
                
                var deletedTitle = PromptTitle;
                
                await _promptRepository.DeleteAsync(_currentDocumentId);
                _logger.LogInformation("Prompt deleted: {Id}", _currentDocumentId);
                
                _logger.LogInformation("DB diagnostics AFTER delete:");
                DbInitializer.LogDiagnostics(_db, _logger);
                
                OnNewPrompt(); // Reset to blank state
                
                // Reload prompts list to remove deleted item from UI
                await OnLoadAllPromptsAsync();
                
                StatusMessage = $"Deleted '{deletedTitle}' successfully";
            }
            else
            {
                _logger.LogInformation("No prompt to delete (Id is empty)");
                StatusMessage = "No prompt to delete";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting prompt");
            StatusMessage = $"Delete failed: {ex.Message}";
        }
    }

    private async Task OnRefreshAsync()
    {
        try
        {
            _logger.LogInformation("COMMAND=Refresh START");
            _logger.LogInformation("CurrentPrompt: Id={Id}, Title={Title}", CurrentPrompt.Id, CurrentPrompt.Title);
            
            _logger.LogInformation("DB diagnostics at refresh:");
            DbInitializer.LogDiagnostics(_db, _logger);
            
            var documents = await _promptRepository.GetAllAsync();
            _logger.LogInformation("Refresh: Found {Count} prompts in database", documents.Count);

            if (_currentDocumentId != Guid.Empty)
            {
                var doc = await _promptRepository.GetByIdAsync(_currentDocumentId);
                if (doc != null)
                {
                    CurrentPrompt = doc;
                    if (CurrentPrompt.Sections == null || CurrentPrompt.Sections.Count == 0)
                    {
                        CurrentPrompt.Sections = CreateDefaultSections();
                    }
                    PromptTitle = doc.Title;
                    PopulateEditorFromDescription(doc.Description ?? string.Empty);
                    UpdateCurrentPromptSectionsFromEditor();
                    _livePreviewViewModel.UpdateFromEditor(_promptEditorViewModel, PromptTitle);
                    _logger.LogInformation("Refreshed prompt: Id={Id}, Title={Title}", doc.Id, doc.Title);
                }
                else
                {
                    _logger.LogWarning("Current document Id={Id} not found in database", _currentDocumentId);
                }
            }
            else
            {
                _logger.LogInformation("No current document to refresh (Id is empty)");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error refreshing");
        }
    }

    private static List<PromptSection> CreateDefaultSections()
    {
        List<PromptSection> make(SectionType t, int order) => new()
        {
            new PromptSection
            {
                Id = Guid.NewGuid(),
                SectionType = t,
                Order = order,
                IsEnabled = true,
                Fields = new List<PromptField>
                {
                    new PromptField
                    {
                        Id = Guid.NewGuid(),
                        FieldKey = "main",
                        Label = t.ToString(),
                        FieldMode = FieldMode.Custom,
                        IsRequired = false,
                        SelectedOptionId = null,
                        CustomText = string.Empty
                    }
                }
            }
        };

        var list = new List<PromptSection>();
        list.AddRange(make(SectionType.Objective, 1));
        list.AddRange(make(SectionType.Context, 2));
        list.AddRange(make(SectionType.Role, 3));
        list.AddRange(make(SectionType.Inputs, 4));
        list.AddRange(make(SectionType.Task, 5));
        list.AddRange(make(SectionType.OutputFormat, 6));
        list.AddRange(make(SectionType.Rules, 7));
        list.AddRange(make(SectionType.Iteration, 8));
        return list;
    }

    private void UpdateCurrentPromptSectionsFromEditor()
    {
        if (CurrentPrompt.Sections == null || CurrentPrompt.Sections.Count == 0)
        {
            CurrentPrompt.Sections = CreateDefaultSections();
        }
        SetSectionText(SectionType.Objective, _promptEditorViewModel.ComposeSectionText(SectionType.Objective));
        SetSectionText(SectionType.Context, _promptEditorViewModel.ComposeSectionText(SectionType.Context));
        SetSectionText(SectionType.Role, _promptEditorViewModel.ComposeSectionText(SectionType.Role));
        SetSectionText(SectionType.Inputs, _promptEditorViewModel.ComposeSectionText(SectionType.Inputs));
        SetSectionText(SectionType.Task, _promptEditorViewModel.ComposeSectionText(SectionType.Task));
        SetSectionText(SectionType.OutputFormat, _promptEditorViewModel.ComposeSectionText(SectionType.OutputFormat));
        SetSectionText(SectionType.Rules, _promptEditorViewModel.ComposeSectionText(SectionType.Rules));
        SetSectionText(SectionType.Iteration, _promptEditorViewModel.ComposeSectionText(SectionType.Iteration));
    }

    private void SetSectionText(SectionType type, string text)
    {
        var section = CurrentPrompt.Sections.FirstOrDefault(s => s.SectionType == type);
        if (section == null) return;
        var field = section.Fields.FirstOrDefault();
        if (field == null) return;
        field.CustomText = text;
    }

    private void PopulateEditorFromDescription(string description)
    {
        // Parses headings like "## Objective" or "🎯 OBJECTIVE" blocks to repopulate editor fields
        if (string.IsNullOrWhiteSpace(description))
        {
            _promptEditorViewModel.Clear();
            return;
        }

        _promptEditorViewModel.Clear();

        var map = new Dictionary<string, Action<string>>(StringComparer.OrdinalIgnoreCase)
        {
            { "Objective", t => _promptEditorViewModel.ObjectiveText = t },
            { "Context", t => _promptEditorViewModel.ContextText = t },
            { "Role", t => _promptEditorViewModel.RoleText = t },
            { "Inputs", t => _promptEditorViewModel.InputsText = t },
            { "Task", t => _promptEditorViewModel.TaskText = t },
            { "Output Format", t => _promptEditorViewModel.OutputFormatText = t },
            { "Rules & Constraints", t => _promptEditorViewModel.RulesText = t },
            { "Iteration", t => _promptEditorViewModel.IterationText = t }
        };

        string current = "";
        var sb = new System.Text.StringBuilder();
        foreach (var line in description.Split('\n'))
        {
            var trimmed = line.TrimStart();
            
            // Check for markdown headers like "## Objective"
            bool isHeader = false;
            if (trimmed.StartsWith("## "))
            {
                // flush previous
                if (!string.IsNullOrEmpty(current))
                {
                    var text = sb.ToString().Trim();
                    if (map.TryGetValue(current, out var set)) set(text);
                    sb.Clear();
                }
                current = trimmed.Substring(3).Trim();
                isHeader = true;
            }
            // Check for emoji headers like "🎯 OBJECTIVE" or separator lines
            else if (trimmed.StartsWith("🎯") || trimmed.StartsWith("📋") || trimmed.StartsWith("👤") || 
                     trimmed.StartsWith("📥") || trimmed.StartsWith("✅") || trimmed.StartsWith("📄") || 
                     trimmed.StartsWith("⚠️") || trimmed.StartsWith("🔄"))
            {
                // flush previous
                if (!string.IsNullOrEmpty(current))
                {
                    var text = sb.ToString().Trim();
                    if (map.TryGetValue(current, out var set)) set(text);
                    sb.Clear();
                }
                // Extract section name after emoji
                var parts = trimmed.Split(new[] { ' ' }, 2);
                if (parts.Length > 1)
                {
                    current = parts[1].Trim();
                }
                isHeader = true;
            }
            else if (trimmed.StartsWith("═══") || trimmed.StartsWith("───") || trimmed.Contains("COMPOSED PROMPT"))
            {
                // Skip separator lines and title
                isHeader = true;
            }

            if (!isHeader)
            {
                sb.AppendLine(line);
            }
        }
        
        // Flush last section
        if (!string.IsNullOrEmpty(current))
        {
            var text = sb.ToString().Trim();
            if (map.TryGetValue(current, out var set)) set(text);
        }
    }

    private async Task OnAskOllamaAsync()
    {
        try
        {
            _logger.LogInformation("COMMAND=AskOllama START");
            if (!_ollamaClient.IsAvailable)
            {
                _logger.LogWarning("Ollama not available - clearing suggestions");
                _optionsLibraryViewModel.SearchResults.Clear();
                StatusMessage = "🔴 Ollama is offline - AI suggestions unavailable";
                return;
            }

            // Require Objective before generating AI suggestions
            var objectiveText = _promptEditorViewModel.ObjectiveText?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(objectiveText))
            {
                StatusMessage = "⚠️ Add an Objective to generate AI suggestions";
                _logger.LogInformation("AskOllama aborted: Objective is empty");
                return;
            }

            StatusMessage = $"⏳ Generating AI suggestions for '{ActiveFieldCategory}'...";
            
            // Always include Objective for better, context-aware suggestions
            string activeText = ActiveFieldCategory switch
            {
                "objective" => _promptEditorViewModel.ObjectiveText,
                "context" => _promptEditorViewModel.ContextText,
                "role" => _promptEditorViewModel.RoleText,
                "inputs" => _promptEditorViewModel.InputsText,
                "task" => _promptEditorViewModel.TaskText,
                "output_format" => _promptEditorViewModel.OutputFormatText,
                "rules" => _promptEditorViewModel.RulesText,
                "iteration" => _promptEditorViewModel.IterationText,
                _ => _promptEditorViewModel.TaskText
            } ?? string.Empty;

            string editorText = $"Title: {PromptTitle}\nObjective: {objectiveText}\nSection: {ActiveFieldCategory}\n{activeText}";
            var trimmed = editorText.Length > 500 ? editorText.Substring(0, 500) : editorText;

            _logger.LogInformation("Generating AI suggestions based on: {Text}", trimmed.Substring(0, Math.Min(100, trimmed.Length)));
            var suggestions = await Task.Run(() => _ollamaClient.SuggestOptionsWithAI(trimmed, ActiveFieldCategory, 5));
            
            // Populate Options panel with AI suggestions
            _optionsLibraryViewModel.SearchResults.Clear();
            if (suggestions != null && suggestions.Count > 0)
            {
                foreach (var s in suggestions)
                {
                    _optionsLibraryViewModel.SearchResults.Add(s);
                }
                _logger.LogInformation("Ollama populated {Count} suggestions into Options panel for {Category}", suggestions.Count, ActiveFieldCategory);
                StatusMessage = $"✓ Generated {suggestions.Count} AI suggestions for '{ActiveFieldCategory}' (double-click to insert)";
            }
            else
            {
                StatusMessage = "⚠️ No suggestions generated - try different content";
                _logger.LogWarning("Ollama returned no suggestions");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in AskOllama");
            _optionsLibraryViewModel.SearchResults.Clear();
            StatusMessage = $"Ollama error: {ex.Message}";
        }
    }

    /// <summary>
    /// Stores reference to the currently focused RichTextBox (set by code-behind on focus).
    /// </summary>
    public static System.Windows.Controls.RichTextBox? ActiveRichTextBox { get; set; }

    // When the title changes, refresh the live preview header
    partial void OnPromptTitleChanged(string value)
    {
        _livePreviewViewModel.UpdateFromEditor(_promptEditorViewModel, value);
    }

    private void OnBoldCommand()
    {
        if (ActiveTextBox != null)
        {
            int pos = ActiveTextBox.SelectionStart;
            int len = ActiveTextBox.SelectionLength;
            
            if (len > 0)
            {
                // Wrap selected text with **
                string selected = ActiveTextBox.SelectedText;
                ActiveTextBox.SelectedText = $"**{selected}**";
                ActiveTextBox.SelectionStart = pos + 2;
                ActiveTextBox.SelectionLength = len;
            }
            else
            {
                // Insert ** ** and place cursor in middle
                ActiveTextBox.Text = ActiveTextBox.Text.Insert(pos, "****");
                ActiveTextBox.SelectionStart = pos + 2;
            }
            ActiveTextBox.Focus();
            StatusMessage = "Bold format applied: **text**";
        }
        else
        {
            StatusMessage = "Click in a text field first, then use Bold";
        }
    }

    private void OnItalicCommand()
    {
        if (ActiveTextBox != null)
        {
            int pos = ActiveTextBox.SelectionStart;
            int len = ActiveTextBox.SelectionLength;
            
            if (len > 0)
            {
                // Wrap selected text with *
                string selected = ActiveTextBox.SelectedText;
                ActiveTextBox.SelectedText = $"*{selected}*";
                ActiveTextBox.SelectionStart = pos + 1;
                ActiveTextBox.SelectionLength = len;
            }
            else
            {
                // Insert * * and place cursor in middle
                ActiveTextBox.Text = ActiveTextBox.Text.Insert(pos, "**");
                ActiveTextBox.SelectionStart = pos + 1;
            }
            ActiveTextBox.Focus();
            StatusMessage = "Italic format applied: *text*";
        }
        else
        {
            StatusMessage = "Click in a text field first, then use Italic";
        }
    }

    private void OnUnderlineCommand()
    {
        StatusMessage = "Underline (use <u>text</u> in markdown)";
    }

    private void OnBulletsCommand()
    {
        if (ActiveTextBox != null)
        {
            int pos = ActiveTextBox.SelectionStart;
            string text = ActiveTextBox.Text;
            
            // Find start of current line
            int lineStart = text.LastIndexOf('\n', pos > 0 ? pos - 1 : 0) + 1;
            
            // Check if we're at the beginning of a line or after whitespace
            bool atLineStart = pos == lineStart || text.Substring(lineStart, pos - lineStart).Trim().Length == 0;
            
            if (atLineStart)
            {
                // Insert bullet at current position
                ActiveTextBox.Text = text.Insert(pos, "- ");
                ActiveTextBox.SelectionStart = pos + 2;
            }
            else
            {
                // Insert new line with bullet
                ActiveTextBox.Text = text.Insert(pos, "\n- ");
                ActiveTextBox.SelectionStart = pos + 3;
            }
            ActiveTextBox.Focus();
            StatusMessage = "Bullet point added: - item";
        }
        else
        {
            StatusMessage = "Click in a text field first, then use Bullets";
        }
    }

    private void OnNumberingCommand()
    {
        if (ActiveTextBox != null)
        {
            int pos = ActiveTextBox.SelectionStart;
            string text = ActiveTextBox.Text;
            
            // Find start of current line
            int lineStart = text.LastIndexOf('\n', pos > 0 ? pos - 1 : 0) + 1;
            int lineEnd = text.IndexOf('\n', lineStart);
            if (lineEnd == -1) lineEnd = text.Length;
            string currentLine = text.Substring(lineStart, lineEnd - lineStart).TrimStart();
            
            // Check if current line already starts with a number (pattern: "N. ")
            var existingMatch = System.Text.RegularExpressions.Regex.Match(currentLine, @"^(\d+)\.\s?");
            if (existingMatch.Success)
            {
                // Line already numbered - just position cursor after the number
                int afterNumber = lineStart + (lineEnd - lineStart - currentLine.Length) + existingMatch.Value.Length;
                ActiveTextBox.SelectionStart = afterNumber;
                ActiveTextBox.Focus();
                StatusMessage = "Line already numbered";
                return;
            }
            
            // Search backwards for the last numbered item to determine next number
            int nextNumber = 1;
            int searchPos = lineStart - 2;
            
            while (searchPos >= 0)
            {
                int searchLineStart = text.LastIndexOf('\n', searchPos) + 1;
                int searchLineEnd = text.IndexOf('\n', searchLineStart);
                if (searchLineEnd == -1) searchLineEnd = text.Length;
                
                string searchLine = text.Substring(searchLineStart, searchLineEnd - searchLineStart);
                var lineMatch = System.Text.RegularExpressions.Regex.Match(searchLine, @"^\s*(\d+)\.");
                if (lineMatch.Success && int.TryParse(lineMatch.Groups[1].Value, out int foundNum))
                {
                    nextNumber = foundNum + 1;
                    break;
                }
                
                searchPos = searchLineStart - 2;
            }
            
            // Check if we're at line beginning or after only whitespace
            string beforeCursor = text.Substring(lineStart, Math.Min(pos - lineStart, text.Length - lineStart));
            bool atLineStart = beforeCursor.Trim().Length == 0;
            
            if (atLineStart)
            {
                // Insert number at current position
                ActiveTextBox.Text = text.Insert(pos, $"{nextNumber}. ");
                ActiveTextBox.SelectionStart = pos + nextNumber.ToString().Length + 2;
            }
            else
            {
                // Insert new line with number
                ActiveTextBox.Text = text.Insert(pos, $"\n{nextNumber}. ");
                ActiveTextBox.SelectionStart = pos + 1 + nextNumber.ToString().Length + 2;
            }
            ActiveTextBox.Focus();
            StatusMessage = $"Numbered item added: {nextNumber}. item";
        }
        else
        {
            StatusMessage = "Click in a text field first, then use Numbering";
        }
    }

    private void OnIncreaseIndentCommand()
    {
        if (ActiveTextBox != null)
        {
            int pos = ActiveTextBox.SelectionStart;
            string text = ActiveTextBox.Text;
            
            // Find start of current line
            int lineStart = text.LastIndexOf('\n', pos > 0 ? pos - 1 : 0) + 1;
            
            // Insert 2 spaces at line start
            ActiveTextBox.Text = text.Insert(lineStart, "  ");
            ActiveTextBox.SelectionStart = pos + 2;
            ActiveTextBox.Focus();
            StatusMessage = "Indent increased (2 spaces)";
        }
        else
        {
            StatusMessage = "Click in a text field first, then use Indent";
        }
    }

    private void OnDecreaseIndentCommand()
    {
        if (ActiveTextBox != null)
        {
            int pos = ActiveTextBox.SelectionStart;
            string text = ActiveTextBox.Text;
            
            // Find start of current line
            int lineStart = text.LastIndexOf('\n', pos > 0 ? pos - 1 : 0) + 1;
            
            // Check if line starts with spaces
            if (lineStart < text.Length && text.Substring(lineStart).StartsWith("  "))
            {
                // Remove 2 spaces
                ActiveTextBox.Text = text.Remove(lineStart, 2);
                ActiveTextBox.SelectionStart = Math.Max(lineStart, pos - 2);
                ActiveTextBox.Focus();
                StatusMessage = "Indent decreased (2 spaces)";
            }
            else
            {
                StatusMessage = "No indent to remove";
            }
        }
        else
        {
            StatusMessage = "Click in a text field first, then use Outdent";
        }
    }

    private void OnAlignLeftCommand()
    {
        if (ActiveTextBox != null)
        {
            int pos = ActiveTextBox.SelectionStart;
            string text = ActiveTextBox.Text;
            
            // Find start of current line
            int lineStart = text.LastIndexOf('\n', pos > 0 ? pos - 1 : 0) + 1;
            int lineEnd = text.IndexOf('\n', lineStart);
            if (lineEnd == -1) lineEnd = text.Length;
            
            string line = text.Substring(lineStart, lineEnd - lineStart);
            
            // Remove all leading spaces
            int spacesToRemove = 0;
            while (spacesToRemove < line.Length && line[spacesToRemove] == ' ')
            {
                spacesToRemove++;
            }
            
            if (spacesToRemove > 0)
            {
                ActiveTextBox.Text = text.Remove(lineStart, spacesToRemove);
                ActiveTextBox.SelectionStart = Math.Max(lineStart, pos - spacesToRemove);
            }
            else
            {
                ActiveTextBox.SelectionStart = lineStart;
            }
            
            ActiveTextBox.Focus();
            StatusMessage = "↶ Text aligned left (spaces removed)";
        }
        else
        {
            StatusMessage = "Click in a text field first";
        }
    }

    private void OnAlignCenterCommand()
    {
        if (ActiveTextBox != null)
        {
            int pos = ActiveTextBox.SelectionStart;
            string text = ActiveTextBox.Text;
            
            // Find start and end of current line
            int lineStart = text.LastIndexOf('\n', pos > 0 ? pos - 1 : 0) + 1;
            int lineEnd = text.IndexOf('\n', lineStart);
            if (lineEnd == -1) lineEnd = text.Length;
            
            string line = text.Substring(lineStart, lineEnd - lineStart);
            
            // Remove existing spaces
            line = line.TrimStart();
            
            // Calculate center position (assume ~60 char width)
            int totalWidth = 60;
            int centerPadding = Math.Max(0, (totalWidth - line.Length) / 2);
            string paddingStr = new string(' ', centerPadding);
            
            // Replace line with padded version
            text = text.Remove(lineStart, lineEnd - lineStart);
            ActiveTextBox.Text = text.Insert(lineStart, paddingStr + line);
            ActiveTextBox.SelectionStart = lineStart + paddingStr.Length + line.Length;
            ActiveTextBox.Focus();
            StatusMessage = "↓ Text centered (spaces added)";
        }
        else
        {
            StatusMessage = "Click in a text field first";
        }
    }

    private void OnAlignRightCommand()
    {
        if (ActiveTextBox != null)
        {
            int pos = ActiveTextBox.SelectionStart;
            string text = ActiveTextBox.Text;
            
            // Find start and end of current line
            int lineStart = text.LastIndexOf('\n', pos > 0 ? pos - 1 : 0) + 1;
            int lineEnd = text.IndexOf('\n', lineStart);
            if (lineEnd == -1) lineEnd = text.Length;
            
            string line = text.Substring(lineStart, lineEnd - lineStart);
            
            // Remove existing spaces
            line = line.TrimStart();
            
            // Calculate right position (assume ~60 char width)
            int totalWidth = 60;
            int rightPadding = Math.Max(0, totalWidth - line.Length);
            string paddingStr = new string(' ', rightPadding);
            
            // Replace line with padded version
            text = text.Remove(lineStart, lineEnd - lineStart);
            ActiveTextBox.Text = text.Insert(lineStart, paddingStr + line);
            ActiveTextBox.SelectionStart = lineStart + paddingStr.Length + line.Length;
            ActiveTextBox.Focus();
            StatusMessage = "↷ Text aligned right (spaces added)";
        }
        else
        {
            StatusMessage = "Click in a text field first";
        }
    }

    private void ApplyFormatCommand(System.Windows.Input.RoutedUICommand command)
    {
        if (ActiveRichTextBox != null && ActiveRichTextBox.IsFocused)
        {
            command.Execute(null, ActiveRichTextBox);
        }
    }

    private void OnInsertTableCommand()
    {
        if (ActiveTextBox == null)
        {
            StatusMessage = "Click in a text field first, then insert a table";
            return;
        }

        // Show dialog for table dimensions
        var dialog = new TableDialog();
        if (dialog.ShowDialog() == true)
        {
            int cols = dialog.Columns;
            int rows = dialog.Rows;
            
            int pos = ActiveTextBox.SelectionStart;
            string text = ActiveTextBox.Text;
            
            // Build modern Markdown table
            var sb = new System.Text.StringBuilder();
            sb.Append("\n");
            
            // Header row
            for (int i = 0; i < cols; i++)
            {
                sb.Append("| Header ");
                sb.Append(i + 1);
                sb.Append(" ");
            }
            sb.AppendLine("|");
            
            // Separator row
            for (int i = 0; i < cols; i++)
            {
                sb.Append("|---");
            }
            sb.AppendLine("|");
            
            // Data rows
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    sb.Append("| Data ");
                    sb.Append(r + 1);
                    sb.Append(",");
                    sb.Append(c + 1);
                    sb.Append(" ");
                }
                sb.AppendLine("|");
            }
            sb.Append("\n");
            
            string tableMarkdown = sb.ToString();
            ActiveTextBox.Text = text.Insert(pos, tableMarkdown);
            ActiveTextBox.SelectionStart = pos + tableMarkdown.Length;
            ActiveTextBox.Focus();
            StatusMessage = $"✓ Table inserted: {cols} columns × {rows} rows";
        }
    }
}

