using CommunityToolkit.Mvvm.ComponentModel;
using PromptForge.Core;

namespace PromptForge.Desktop;

/// <summary>
/// ViewModel for Live Preview panel. Composes prompt from editor.
/// </summary>
public partial class LivePreviewViewModel : ObservableObject
{
    [ObservableProperty]
    private string composedPromptText = string.Empty;

    public LivePreviewViewModel()
    {
    }

    /// <summary>
    /// Update preview by composing text from editor sections with better formatting.
    /// </summary>
    public void UpdateFromEditor(PromptEditorViewModel editor, string title)
    {
        var sections = new List<(string emoji, string heading, string content)>
        {
            ("🎯", "OBJECTIVE", editor.ComposeSectionText(SectionType.Objective)),
            ("📋", "CONTEXT", editor.ComposeSectionText(SectionType.Context)),
            ("👤", "ROLE", editor.ComposeSectionText(SectionType.Role)),
            ("📥", "INPUTS", editor.ComposeSectionText(SectionType.Inputs)),
            ("✅", "TASK", editor.ComposeSectionText(SectionType.Task)),
            ("📄", "OUTPUT FORMAT", editor.ComposeSectionText(SectionType.OutputFormat)),
            ("⚠️", "RULES & CONSTRAINTS", editor.ComposeSectionText(SectionType.Rules)),
            ("🔄", "ITERATION", editor.ComposeSectionText(SectionType.Iteration)),
        };

        var composed = new System.Text.StringBuilder();
        composed.AppendLine("═══════════════════════════════════════");
        composed.AppendLine($"        📝 {title?.Trim()}");
        composed.AppendLine("═══════════════════════════════════════");
        composed.AppendLine();

        foreach (var (emoji, heading, content) in sections)
        {
            if (!string.IsNullOrWhiteSpace(content))
            {
                composed.AppendLine($"{emoji} {heading}");
                composed.AppendLine("───────────────────────────────────────");
                // Format tables for better readability
                string formattedContent = FormatTableContent(content.Trim());
                composed.AppendLine(formattedContent);
                composed.AppendLine();
                composed.AppendLine();
            }
        }

        ComposedPromptText = composed.ToString().TrimEnd();
    }

    /// <summary>
    /// Format table content to be more readable in plain text preview.
    /// </summary>
    private string FormatTableContent(string content)
    {
        // Check if content contains markdown table
        if (!content.Contains("|"))
        {
            return content;
        }

        var lines = content.Split('\n');
        var result = new System.Text.StringBuilder();
        var inTable = false;
        var tableLines = new List<List<string>>();
        var columnWidths = new List<int>();

        // Parse table lines
        for (int i = 0; i < lines.Length; i++)
        {
            var trimmedLine = lines[i].Trim();
            
            // Detect table rows (contain pipes)
            if (trimmedLine.StartsWith("|") && trimmedLine.EndsWith("|"))
            {
                if (!inTable)
                {
                    inTable = true;
                }

                // Parse cells
                var cells = trimmedLine.Split('|')
                    .Skip(1)
                    .Take(trimmedLine.Split('|').Length - 2)
                    .Select(c => c.Trim())
                    .ToList();

                // Check if separator row (all dashes)
                bool isSeparator = cells.All(c => c.All(ch => ch == '-' || ch == ' '));

                if (!isSeparator)
                {
                    tableLines.Add(cells);
                    
                    // Track column widths
                    for (int j = 0; j < cells.Count; j++)
                    {
                        if (j >= columnWidths.Count)
                        {
                            columnWidths.Add(0);
                        }
                        columnWidths[j] = Math.Max(columnWidths[j], cells[j].Length);
                    }
                }
            }
            else
            {
                if (inTable)
                {
                    inTable = false;
                    // Format and output the table
                    if (tableLines.Count > 0)
                    {
                        result.Append(FormatParsedTable(tableLines, columnWidths));
                        result.AppendLine();
                    }
                    tableLines.Clear();
                    columnWidths.Clear();
                }
                
                if (!string.IsNullOrWhiteSpace(lines[i]))
                {
                    result.AppendLine(lines[i]);
                }
            }
        }

        // Handle table at end of content
        if (tableLines.Count > 0)
        {
            result.Append(FormatParsedTable(tableLines, columnWidths));
        }

        return result.ToString().Trim();
    }

    private string FormatParsedTable(List<List<string>> tableLines, List<int> columnWidths)
    {
        var result = new System.Text.StringBuilder();
        
        for (int i = 0; i < tableLines.Count; i++)
        {
            var row = tableLines[i];
            result.Append("  ");
            
            // Format each cell with proper padding
            for (int j = 0; j < row.Count; j++)
            {
                string cell = row[j];
                int width = j < columnWidths.Count ? columnWidths[j] : cell.Length;
                result.Append(cell.PadRight(width));
                
                if (j < row.Count - 1)
                {
                    result.Append("  │  ");
                }
            }
            
            result.AppendLine();
            
            // Add separator after header (first row)
            if (i == 0)
            {
                result.Append("  ");
                for (int j = 0; j < columnWidths.Count; j++)
                {
                    result.Append(new string('─', columnWidths[j]));
                    if (j < columnWidths.Count - 1)
                    {
                        result.Append("──┼──");
                    }
                }
                result.AppendLine();
            }
        }

        return result.ToString();
    }

    /// <summary>
    /// Clear preview.
    /// </summary>
    public void Clear()
    {
        ComposedPromptText = string.Empty;
    }
}
