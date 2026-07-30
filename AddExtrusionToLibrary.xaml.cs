using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace AutocaseMenuDemoWpf;

// Opened from AddCustomExtrusion's "Add to Library" ribbon button. Chrome copied verbatim from
// CreateLibraryDialog.xaml.
public partial class AddExtrusionToLibrary : Window
{
    private static readonly Dictionary<string, string> TypeImagePaths = new()
    {
        ["Double Angle Extrusion"] = "Assets/Extrusions/3050.jpg",
        ["Hybrid Extrusion"] = "Assets/Extrusions/6103.jpg",
        ["Single Angle Extrusion"] = "Assets/Extrusions/E0801.jpg",
        ["Tongue & Groove Extrusion"] = "Assets/Extrusions/6123M.jpg",
    };

    public AddExtrusionToLibrary()
    {
        InitializeComponent();
        NativeMethods.ApplyRoundedCorners(this);
        NativeMethods.FixMaximizedBounds(this);
    }

    private void TypeComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        var selectedType = (TypeComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content as string;
        if (selectedType is null || !TypeImagePaths.TryGetValue(selectedType, out var path))
        {
            TypePreviewImage.Visibility = Visibility.Collapsed;
            TypePreviewImage.Source = null;
            return;
        }

        TypePreviewImage.Source = new BitmapImage(new Uri($"pack://application:,,,/AutocaseMenuDemoWpf;component/{path}", UriKind.Absolute));
        TypePreviewImage.Visibility = Visibility.Visible;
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
        new ExtrusionProperties { Owner = owner }.ShowDialog();
    }
}
