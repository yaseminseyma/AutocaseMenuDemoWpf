using System;
using System.Windows;
using System.Windows.Input;

namespace AutocaseMenuDemoWpf;

public partial class Customers : Window
{
    // guards against a rapid double-click re-entering a Hide()/ShowDialog()/Show() handler before the
    // first click's Hide() has taken visible effect; see MainPage's identical guard for the full reasoning
    private bool _isNavigating;

    public Customers()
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

    private void NewCustomer_Click(object sender, RoutedEventArgs e)
    {
        if (_isNavigating)
        {
            return;
        }
        _isNavigating = true;
        try
        {
            Hide();
            new NewCustomer { Owner = this }.ShowDialog();
            Show();
        }
        finally
        {
            _isNavigating = false;
        }
    }

    private void FindCustomer_Click(object sender, RoutedEventArgs e)
    {
        if (_isNavigating)
        {
            return;
        }
        _isNavigating = true;
        try
        {
            Hide();
            new FindCustomer { Owner = this }.ShowDialog();
            Show();
        }
        finally
        {
            _isNavigating = false;
        }
    }
}
