using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Extensions.DependencyInjection;

namespace PromptForge.Desktop;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly MainWindowViewModel _viewModel;

    public MainWindow(MainWindowViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        this.DataContext = _viewModel;
    }

    private void ListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        _viewModel.InsertOptionCommand.Execute(null);
    }

    private void SavedPrompt_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        _viewModel.LoadPromptCommand.Execute(null);
    }

    private void TextBox_GotFocus(object sender, RoutedEventArgs e)
    {
        if (sender is TextBox textBox)
        {
            MainWindowViewModel.ActiveTextBox = textBox;
            var tag = textBox.Tag as string;
            if (!string.IsNullOrWhiteSpace(tag))
            {
                _viewModel.ActiveFieldCategory = tag;
            }
        }
    }
}