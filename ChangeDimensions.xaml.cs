using System;
using System.Windows;
using System.Windows.Input;

namespace AutocaseMenuDemoWpf;

public partial class ChangeDimensions : Window
{
    public ChangeDimensions()
    {
        InitializeComponent();
        NativeMethods.ApplyRoundedCorners(this);
        NativeMethods.FixMaximizedBounds(this);

        ApplyValues(isInternal: true);
    }

    // Internal vs External (without Protrusions) read out different real case dimensions in the
    // reference app - External adds the case's own wall/lid clearance on top of the Internal cavity
    // size. "with Protrusions" toggles a further External variant but hasn't been shown with its own
    // Lid/Base Height split, so it's left as a visual-only sub-option for now.
    private void ApplyValues(bool isInternal)
    {
        if (isInternal)
        {
            WidthTextBox.Text = "1135";
            DepthTextBox.Text = "444";
            HeightTextBox.Text = "629.8";
            LidHeightTextBox.Text = "314.2";
            BaseHeightTextBox.Text = "307.6";
        }
        else
        {
            WidthTextBox.Text = "1154";
            DepthTextBox.Text = "463";
            HeightTextBox.Text = "648.8";
            LidHeightTextBox.Text = "323.7";
            BaseHeightTextBox.Text = "317.1";
        }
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

    private void InternalCheckBox_Checked(object sender, RoutedEventArgs e)
    {
        // CheckBox's IsChecked="True" in XAML fires this synchronously during InitializeComponent(),
        // before ExternalCheckBox (declared later in the XAML) is assigned yet.
        if (ExternalCheckBox == null)
        {
            return;
        }

        ExternalCheckBox.IsChecked = false;
        WithProtrusionsPanel.Visibility = Visibility.Hidden;
        WithProtrusionsCheckBox.IsChecked = false;
        ApplyValues(isInternal: true);
    }

    private void ExternalCheckBox_Checked(object sender, RoutedEventArgs e)
    {
        if (InternalCheckBox == null)
        {
            return;
        }

        InternalCheckBox.IsChecked = false;
        WithProtrusionsPanel.Visibility = Visibility.Visible;
        ApplyValues(isInternal: false);
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private void Generate_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }
}
