using System.Windows;

namespace PromptForge.Desktop;

/// <summary>
/// Dialog for user to input table dimensions (rows and columns)
/// </summary>
public partial class TableDialog : Window
{
    public int Columns { get; private set; }
    public int Rows { get; private set; }

    public TableDialog()
    {
        InitializeComponent();
        ColumnsInput.Focus();
    }

    private void OkButton_Click(object sender, RoutedEventArgs e)
    {
        if (int.TryParse(ColumnsInput.Text, out int cols) && cols >= 1 && cols <= 10 &&
            int.TryParse(RowsInput.Text, out int rows) && rows >= 1 && rows <= 20)
        {
            Columns = cols;
            Rows = rows;
            DialogResult = true;
            Close();
        }
        else
        {
            MessageBox.Show("Please enter valid values:\nColumns: 1-10\nRows: 1-20", "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
