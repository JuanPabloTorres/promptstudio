using System.Collections;
using System.Windows;
using System.Windows.Controls;

namespace PromptForge.Desktop.Controls;

public partial class FieldSelectOrCustomControl : UserControl
{
    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(FieldSelectOrCustomControl), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty ItemsSourceProperty =
        DependencyProperty.Register(nameof(ItemsSource), typeof(IEnumerable), typeof(FieldSelectOrCustomControl), new PropertyMetadata(null));

    public static readonly DependencyProperty SelectedItemProperty =
        DependencyProperty.Register(nameof(SelectedItem), typeof(object), typeof(FieldSelectOrCustomControl), new PropertyMetadata(null));

    public static readonly DependencyProperty CustomTextProperty =
        DependencyProperty.Register(nameof(CustomText), typeof(string), typeof(FieldSelectOrCustomControl), new PropertyMetadata(string.Empty));

    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public IEnumerable? ItemsSource
    {
        get => (IEnumerable?)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public object? SelectedItem
    {
        get => (object?)GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    public string CustomText
    {
        get => (string)GetValue(CustomTextProperty);
        set => SetValue(CustomTextProperty, value);
    }

    public FieldSelectOrCustomControl()
    {
        InitializeComponent();
    }
}
