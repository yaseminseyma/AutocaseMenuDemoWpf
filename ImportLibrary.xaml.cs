using System;
using System.Windows;
using System.Windows.Input;

namespace AutocaseMenuDemoWpf;

public partial class ImportLibrary : Window
{
    public ImportLibrary()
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

    private void Browse_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Filter = "AutoLib Files (*.autolib)|*.autolib|All Files (*.*)|*.*"
        };
        if (dialog.ShowDialog(this) == true)
        {
            AutolibFileTextBox.Text = dialog.FileName;
        }
    }

    private void CreateLibrary_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Create Library clicked");
    }

    private void InfoIcon_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Info clicked");
    }

    private void Import_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
