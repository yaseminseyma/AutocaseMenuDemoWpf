using System;
using System.Windows;
using System.Windows.Input;

namespace AutocaseMenuDemoWpf;

// Opened from AddCustomCastorBoard's "Add to Library" ribbon button. Chrome copied verbatim from
// AddExtrusionToLibrary.xaml/AddHardwareToLibrary.xaml.
public partial class AddCastorBoardToLibrary : Window
{
    public AddCastorBoardToLibrary()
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
        DialogResult = false;
        Close();
    }

    private void CreateLibrary_Click(object sender, RoutedEventArgs e)
    {
        new CreateLibraryDialog { Owner = this }.ShowDialog();
    }

    private void Select_Click(object sender, RoutedEventArgs e)
    {
        var libraryNameEmpty = string.IsNullOrWhiteSpace(LibraryNameComboBox.Text);
        var typeEmpty = TypeComboBox.SelectedItem is null;

        LibraryNameErrorLine.Visibility = libraryNameEmpty ? Visibility.Visible : Visibility.Collapsed;
        TypeErrorLine.Visibility = typeEmpty ? Visibility.Visible : Visibility.Collapsed;

        if (libraryNameEmpty || typeEmpty)
        {
            return;
        }

        var owner = Owner;
        DialogResult = true;
        Close();
        new CastorBoardProperties { Owner = owner }.ShowDialog();
    }
}
