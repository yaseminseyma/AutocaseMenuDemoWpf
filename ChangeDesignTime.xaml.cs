using System;
using System.Windows;
using System.Windows.Input;

namespace AutocaseMenuDemoWpf;

public partial class ChangeDesignTime : Window
{
    public int DesignTimeMinutes { get; private set; }

    public ChangeDesignTime(int currentMinutes)
    {
        InitializeComponent();
        NativeMethods.ApplyRoundedCorners(this);
        DesignTimeMinutes = currentMinutes;
        DesignTimeTextBox.Text = currentMinutes.ToString();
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

    private void Change_Click(object sender, RoutedEventArgs e)
    {
        if (int.TryParse(DesignTimeTextBox.Text, out var minutes) && minutes >= 0)
        {
            DesignTimeMinutes = minutes;
        }
        DialogResult = true;
        Close();
    }
}
