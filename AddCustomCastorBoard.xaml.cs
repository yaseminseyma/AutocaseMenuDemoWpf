using System;
using System.Windows;
using System.Windows.Input;

namespace AutocaseMenuDemoWpf;

// Opened from MainPage's "Library" tab "Add Custom Castor Board" button (see AddCustomCastorBoard_Click in
// MainPage.xaml.cs). Static page only, per the same rule as AddCustomExtrusion.xaml/AddCustomHardware.xaml -
// no real 3D sketch/modeling behind the ribbon/tree/viewport shell.
public partial class AddCustomCastorBoard : Window
{
    public AddCustomCastorBoard()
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

        if (e.ClickCount == 2)
        {
            MaximizeRestore_Click(sender, e);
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

    private void Minimize_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void MaximizeRestore_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void ModelPanelClose_Click(object sender, RoutedEventArgs e)
    {
        ModelPanelColumn.Width = new GridLength(0);
    }

    private void StubRibbon_Click(object sender, RoutedEventArgs e)
    {
        if (sender is System.Windows.Controls.Button { Content: string label })
        {
            MessageBox.Show($"{label} clicked");
        }
    }

    private void AddToLibrary_Click(object sender, RoutedEventArgs e)
    {
        new AddCastorBoardToLibrary { Owner = this }.ShowDialog();
    }
}
