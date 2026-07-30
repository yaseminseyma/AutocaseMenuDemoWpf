using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace AutocaseMenuDemoWpf;

// Opened from MainPage's "Library" tab "Add Custom Material" button (see AddCustomMaterial_Click in
// MainPage.xaml.cs). Static page only - no real material catalog behind it.
public partial class AddMaterialToLibrary : Window
{
    public AddMaterialToLibrary()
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

    private void CreateLibrary_Click(object sender, RoutedEventArgs e)
    {
        new CreateLibraryDialog { Owner = this }.ShowDialog();
    }

    private void CreateButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void BrowseImage_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Browse image...");
    }

    private void ColorTextBox_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        using var dialog = new System.Windows.Forms.ColorDialog();
        if (dialog.ShowDialog() != System.Windows.Forms.DialogResult.OK)
        {
            return;
        }

        var color = Color.FromRgb(dialog.Color.R, dialog.Color.G, dialog.Color.B);
        ColorTextBox.Background = new SolidColorBrush(color);
        ColorTextBox.Text = $"#{color.R:X2}{color.G:X2}{color.B:X2}";
    }
}
