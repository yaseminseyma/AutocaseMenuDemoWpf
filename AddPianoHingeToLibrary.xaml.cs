using System;
using System.Windows;
using System.Windows.Input;

namespace AutocaseMenuDemoWpf;

// Opened from MainPage's "Add Custom Piano Hinge" button -> "Add to Library" flow.
public partial class AddPianoHingeToLibrary : Window
{
    public AddPianoHingeToLibrary()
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
        var libraryEmpty = string.IsNullOrWhiteSpace(LibraryComboBox.Text);
        var skuEmpty = string.IsNullOrWhiteSpace(SkuTextBox.Text);
        var labourTimingEmpty = string.IsNullOrWhiteSpace(LabourTimingTextBox.Text);
        var lengthEmpty = string.IsNullOrWhiteSpace(LengthTextBox.Text);
        var descriptionEmpty = string.IsNullOrWhiteSpace(DescriptionTextBox.Text);
        var priceEmpty = string.IsNullOrWhiteSpace(PriceTextBox.Text);

        LibraryErrorLine.Visibility = libraryEmpty ? Visibility.Visible : Visibility.Collapsed;
        SkuErrorLine.Visibility = skuEmpty ? Visibility.Visible : Visibility.Collapsed;
        LabourTimingErrorLine.Visibility = labourTimingEmpty ? Visibility.Visible : Visibility.Collapsed;
        LengthErrorLine.Visibility = lengthEmpty ? Visibility.Visible : Visibility.Collapsed;
        DescriptionErrorLine.Visibility = descriptionEmpty ? Visibility.Visible : Visibility.Collapsed;
        PriceErrorLine.Visibility = priceEmpty ? Visibility.Visible : Visibility.Collapsed;

        if (libraryEmpty || skuEmpty || labourTimingEmpty || lengthEmpty || descriptionEmpty || priceEmpty)
        {
            return;
        }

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
