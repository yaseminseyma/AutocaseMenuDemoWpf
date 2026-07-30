using System;
using System.Windows;
using System.Windows.Input;

namespace AutocaseMenuDemoWpf;

// Opened from AddExtrusionToLibrary's "Select" button once Library Name/Type validation passes.
public partial class ExtrusionProperties : Window
{
    public ExtrusionProperties()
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

    private void CreateButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void BrowseImage_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Browse image...");
    }

    private void BrowseIcon_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Browse icon...");
    }
}
