using CommunityToolkit.Mvvm.ComponentModel;
using PromptForge.Core;

namespace PromptForge.Desktop;

/// <summary>
/// ViewModel for the Prompt Editor section (8 sections: Objective, Context, Role, etc.)
/// </summary>
public partial class PromptEditorViewModel : ObservableObject
{
    [ObservableProperty]
    private string objectiveText = string.Empty;

    [ObservableProperty]
    private PromptOption? objectiveOption;

    [ObservableProperty]
    private string contextText = string.Empty;

    [ObservableProperty]
    private PromptOption? contextOption;

    [ObservableProperty]
    private string roleText = string.Empty;

    [ObservableProperty]
    private PromptOption? roleOption;

    [ObservableProperty]
    private string inputsText = string.Empty;

    [ObservableProperty]
    private PromptOption? inputsOption;

    [ObservableProperty]
    private string taskText = string.Empty;

    [ObservableProperty]
    private PromptOption? taskOption;

    [ObservableProperty]
    private string outputFormatText = string.Empty;

    [ObservableProperty]
    private PromptOption? outputFormatOption;

    [ObservableProperty]
    private string rulesText = string.Empty;

    [ObservableProperty]
    private PromptOption? rulesOption;

    [ObservableProperty]
    private string iterationText = string.Empty;

    [ObservableProperty]
    private PromptOption? iterationOption;

    public PromptEditorViewModel()
    {
    }

    /// <summary>
    /// Clear all fields.
    /// </summary>
    public void Clear()
    {
        ObjectiveText = string.Empty;
        ObjectiveOption = null;
        ContextText = string.Empty;
        ContextOption = null;
        RoleText = string.Empty;
        RoleOption = null;
        InputsText = string.Empty;
        InputsOption = null;
        TaskText = string.Empty;
        TaskOption = null;
        OutputFormatText = string.Empty;
        OutputFormatOption = null;
        RulesText = string.Empty;
        RulesOption = null;
        IterationText = string.Empty;
        IterationOption = null;
    }

    public string ComposeSectionText(SectionType type)
    {
        return type switch
        {
            SectionType.Objective => Compose(ObjectiveOption, ObjectiveText),
            SectionType.Context => Compose(ContextOption, ContextText),
            SectionType.Role => Compose(RoleOption, RoleText),
            SectionType.Inputs => Compose(InputsOption, InputsText),
            SectionType.Task => Compose(TaskOption, TaskText),
            SectionType.OutputFormat => Compose(OutputFormatOption, OutputFormatText),
            SectionType.Rules => Compose(RulesOption, RulesText),
            SectionType.Iteration => Compose(IterationOption, IterationText),
            _ => string.Empty
        };
    }

    private static string Compose(PromptOption? option, string customText)
    {
        var optionText = option?.Content ?? option?.Title ?? string.Empty;
        if (string.IsNullOrWhiteSpace(optionText)) return customText ?? string.Empty;
        if (string.IsNullOrWhiteSpace(customText)) return optionText;
        return optionText + "\n" + customText;
    }
}
