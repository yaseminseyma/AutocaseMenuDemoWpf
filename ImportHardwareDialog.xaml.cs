using System;
using System.Windows;
using System.Windows.Input;

namespace AutocaseMenuDemoWpf;

public partial class ImportHardwareDialog : Window
{
    public ImportHardwareDialog()
    {
        InitializeComponent();
        NativeMethods.ApplyRoundedCorners(this);
        NativeMethods.FixMaximizedBounds(this);
    }

    private void Root_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton != MouseButton.Left || e.LeftButton != MouseButtonState.Pressed)
        {
            return;
        }

        try
        {
            DragMove();
        }
        catch (InvalidOperationException)
        {
            // DragMove() requires the left mouse button to still be pressed when it is called.
            // In edge cases (e.g. rapid/double clicks) the button may already be released by
            // the time this handler runs, which throws. Ignore and let the click be a no-op.
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void CsvFileTextBox_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*"
        };
        if (dialog.ShowDialog(this) == true)
        {
            CsvFileTextBox.Text = dialog.FileName;
        }
    }

    private void ImportCsv_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Import CSV clicked");
    }
}
