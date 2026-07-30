using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace AutocaseMenuDemoWpf;

public partial class CreateAngleGroup : Window
{
    private readonly List<ExtrusionRow> _allRows;

    public CreateAngleGroup()
    {
        InitializeComponent();
        NativeMethods.ApplyRoundedCorners(this);
        NativeMethods.FixMaximizedBounds(this);

        _allRows = ExtrusionLibraryData.GetAllRows();
        ExtrusionDataGrid.ItemsSource = _allRows;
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

    private void RowCheckBox_Changed(object sender, RoutedEventArgs e)
    {
        UpdateSelectButtonState();
    }

    private void ExtrusionGroupNameTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        UpdateSelectButtonState();
    }

    private void UpdateSelectButtonState()
    {
        SelectButton.IsEnabled = !string.IsNullOrWhiteSpace(ExtrusionGroupNameTextBox.Text) && _allRows.Any(r => r.IsChecked);
    }

    private void Select_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }
}
