using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AutocaseMenuDemoWpf;

public partial class NewProject : Window
{
    private static readonly char[] InvalidFileNameChars = ['\\', '/', ':', '*', '?', '<', '>', '|'];

    private bool _isLayoutSelected;

    public NewProject()
    {
        InitializeComponent();
        NativeMethods.ApplyRoundedCorners(this);
        NativeMethods.FixMaximizedBounds(this);
    }

    private void ProjectNameTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        InvalidCharWarning.Visibility = ProjectNameTextBox.Text.IndexOfAny(InvalidFileNameChars) >= 0
            ? Visibility.Visible
            : Visibility.Collapsed;
        UpdateContinueButtonState();
    }

    private void UpdateContinueButtonState()
    {
        ContinueButton.IsEnabled = _isLayoutSelected && !string.IsNullOrWhiteSpace(ProjectNameTextBox.Text);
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

    private void BrowseCustomer_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Browse customer...");
    }

    private void LayoutTile_Click(object sender, RoutedEventArgs e)
    {
        foreach (var tile in new[] { Tile1, Tile2, Tile3, Tile4, Tile5, Tile6, Tile7, Tile8 })
        {
            tile.IsSelected = ReferenceEquals(tile, sender);
        }
        _isLayoutSelected = true;
        UpdateContinueButtonState();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void Continue_Click(object sender, RoutedEventArgs e)
    {
        var workspace = new ProjectWorkspace(ProjectNameTextBox.Text);
        workspace.Show();
        // Close() this dialog BEFORE activating the workspace, not after - closing a modal dialog hands
        // foreground activation back to its owner (MainPage) as part of the close itself, so activating
        // the workspace first just gets immediately overridden by that. Activating afterward makes the
        // workspace's activation the one that sticks, so Materials (which auto-opens on top of it) ends
        // up floating over the workspace instead of over MainPage.
        Close();
        workspace.Activate();
    }
}
