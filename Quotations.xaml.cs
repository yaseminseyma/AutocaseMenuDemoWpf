using System;
using System.Globalization;
using System.Windows;
using System.Windows.Input;

namespace AutocaseMenuDemoWpf;

public partial class Quotations : Window
{
    public Quotations()
    {
        InitializeComponent();
        NativeMethods.ApplyRoundedCorners(this);
        NativeMethods.FixMaximizedBounds(this);

        var turkish = new CultureInfo("tr-TR");
        QuotationValidUntilText.Text = DateTime.Now.ToString("d MMMM yyyy  dddd", turkish);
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

    private void NewCustomer_Click(object sender, RoutedEventArgs e)
    {
        new NewCustomer { Owner = this }.ShowDialog();
    }

    private void EditCustomer_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Edit Customer clicked");
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        new Settings { Owner = this }.ShowDialog();
    }

    private void Create_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Create clicked");
    }
}
