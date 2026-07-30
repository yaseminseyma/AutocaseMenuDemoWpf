using System;
using System.Windows;
using System.Windows.Input;

namespace AutocaseMenuDemoWpf;

public partial class Settings : Window
{
    public Settings()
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

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("OK clicked");
    }

    private void Apply_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Apply clicked");
    }

    private void Import_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Import clicked");
    }

    private void Export_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Export clicked");
    }

    private void BrowseTemplate_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Browse template clicked");
    }

    private void ResetTemplate_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Reset to default template clicked");
    }

    private void OpenTemplate_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Open template clicked");
    }

    private void ResetNames_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Reset names clicked");
    }

    private void InfoIcon_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Info clicked");
    }

    private void ResetCurrency_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Reset currency values clicked");
    }

    private void ResetRackStrip_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Reset rack strip values clicked");
    }

    private void HardwarePlacementRadio_Checked(object sender, RoutedEventArgs e)
    {
        if (CutOutSubOptions != null && FromCutOutRadio != null)
        {
            CutOutSubOptions.Visibility = FromCutOutRadio.IsChecked == true
                ? Visibility.Visible
                : Visibility.Collapsed;
        }
    }
}
