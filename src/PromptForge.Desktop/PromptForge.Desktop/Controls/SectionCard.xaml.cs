using System.Windows;
using System.Windows.Controls;

namespace PromptForge.Desktop.Controls;

public partial class SectionCard : UserControl
{
    public static readonly DependencyProperty HeaderProperty =
        DependencyProperty.Register(nameof(Header), typeof(string), typeof(SectionCard), new PropertyMetadata(string.Empty));

    public string Header
    {
        get => (string)GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public SectionCard()
    {
        InitializeComponent();
    }
}
