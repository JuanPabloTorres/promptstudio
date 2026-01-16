using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using PromptForge.Core;
using PromptForge.Infrastructure.Repositories;

namespace PromptForge.Desktop;

public partial class OptionsLibraryViewModel : ObservableObject
{
    private readonly OptionRepository _optionRepository;
    private readonly ILogger<OptionsLibraryViewModel> _logger;
    private Guid _currentOptionId = Guid.Empty;

    [ObservableProperty]
    private string queryText = string.Empty;

    [ObservableProperty]
    private ObservableCollection<PromptOption> searchResults = new();

    [ObservableProperty]
    private PromptOption? selectedOption;

    [ObservableProperty]
    private string optionTitle = string.Empty;

    [ObservableProperty]
    private string optionContent = string.Empty;

    [ObservableProperty]
    private string optionCategory = string.Empty;

    [ObservableProperty]
    private string optionTagsText = string.Empty;

    [ObservableProperty]
    private bool isLoading = false;

    public IAsyncRelayCommand SearchCommand { get; }
    public IRelayCommand NewOptionCommand { get; }
    public IAsyncRelayCommand SaveOptionCommand { get; }
    public IAsyncRelayCommand DeleteOptionCommand { get; }

    public OptionsLibraryViewModel(OptionRepository optionRepository, ILogger<OptionsLibraryViewModel> logger)
    {
        _optionRepository = optionRepository;
        _logger = logger;
        SearchCommand = new AsyncRelayCommand(PerformSearch);
        NewOptionCommand = new RelayCommand(OnNewOption);
        SaveOptionCommand = new AsyncRelayCommand(OnSaveOptionAsync);
        DeleteOptionCommand = new AsyncRelayCommand(OnDeleteOptionAsync);
    }

    private async Task PerformSearch()
    {
        _logger.LogInformation("Search clicked. Query: '{Query}'", QueryText);
        if (string.IsNullOrWhiteSpace(QueryText))
        {
            _logger.LogInformation("Empty query; clearing results and skipping repository call.");
            SearchResults.Clear();
            return;
        }

        IsLoading = true;
        try
        {
            // Execute search on background thread
            var results = await Task.Run(() => _optionRepository.Search(QueryText, maxResults: 10, pageNumber: 1));
            SearchResults.Clear();
            foreach (var option in results)
            {
                SearchResults.Add(option);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Options search failed. Query: {QueryText}", QueryText);
            SearchResults.Clear();
        }
        finally
        {
            IsLoading = false;
        }
    }

    partial void OnSelectedOptionChanged(PromptOption? value)
    {
        if (value == null)
        {
            _currentOptionId = Guid.Empty;
            OptionTitle = string.Empty;
            OptionContent = string.Empty;
            OptionCategory = string.Empty;
            OptionTagsText = string.Empty;
            return;
        }

        _currentOptionId = value.Id;
        OptionTitle = value.Title;
        OptionContent = value.Content;
        OptionCategory = value.Category;
        OptionTagsText = value.Tags != null ? string.Join(", ", value.Tags) : string.Empty;
    }

    private void OnNewOption()
    {
        _logger.LogInformation("New option requested");
        SelectedOption = null;
        _currentOptionId = Guid.Empty;
        OptionTitle = string.Empty;
        OptionContent = string.Empty;
        OptionCategory = string.Empty;
        OptionTagsText = string.Empty;
    }

    private async Task OnSaveOptionAsync()
    {
        try
        {
            _logger.LogInformation("Save option requested");
            if (string.IsNullOrWhiteSpace(OptionTitle))
            {
                _logger.LogWarning("Option title is empty; skipping save.");
                return;
            }

            var tags = OptionTagsText
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();

            if (_currentOptionId == Guid.Empty)
            {
                var created = new PromptOption
                {
                    Id = Guid.NewGuid(),
                    Title = OptionTitle.Trim(),
                    Content = OptionContent?.Trim() ?? string.Empty,
                    Category = OptionCategory?.Trim() ?? string.Empty,
                    Tags = tags,
                    UpdatedAt = DateTime.UtcNow
                };

                await Task.Run(() => _optionRepository.Add(created));
                _currentOptionId = created.Id;
                SelectedOption = created;
                UpdateSearchResults(created);
            }
            else
            {
                var updated = new PromptOption
                {
                    Id = _currentOptionId,
                    Title = OptionTitle.Trim(),
                    Content = OptionContent?.Trim() ?? string.Empty,
                    Category = OptionCategory?.Trim() ?? string.Empty,
                    Tags = tags,
                    UpdatedAt = DateTime.UtcNow
                };

                await Task.Run(() => _optionRepository.Update(updated));
                SelectedOption = updated;
                UpdateSearchResults(updated);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Save option failed");
        }
    }

    private async Task OnDeleteOptionAsync()
    {
        try
        {
            if (_currentOptionId == Guid.Empty)
            {
                _logger.LogInformation("No option selected for delete");
                return;
            }

            var id = _currentOptionId;
            await Task.Run(() => _optionRepository.Delete(id));
            _logger.LogInformation("Option deleted: {Id}", id);
            RemoveFromSearchResults(id);
            OnNewOption();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Delete option failed");
        }
    }

    private void UpdateSearchResults(PromptOption option)
    {
        var existing = SearchResults.FirstOrDefault(o => o.Id == option.Id);
        if (existing != null)
        {
            var idx = SearchResults.IndexOf(existing);
            SearchResults[idx] = option;
        }
        else
        {
            SearchResults.Add(option);
        }
    }

    private void RemoveFromSearchResults(Guid id)
    {
        var existing = SearchResults.FirstOrDefault(o => o.Id == id);
        if (existing != null)
        {
            SearchResults.Remove(existing);
        }
    }
}
