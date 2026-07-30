using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AutocaseMenuDemoWpf;

public partial class CreateHardwareGroup : Window
{
    private readonly List<HardwareLibraryRow> _allRows;

    public CreateHardwareGroup()
    {
        InitializeComponent();
        NativeMethods.ApplyRoundedCorners(this);
        NativeMethods.FixMaximizedBounds(this);

        _allRows = HardwareLibraryData.GetAllRows();
        HardwareDataGrid.ItemsSource = _allRows;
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

    private void GroupNameTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        UpdateSelectButtonState();
    }

    private void UpdateSelectButtonState()
    {
        SelectButton.IsEnabled = !string.IsNullOrWhiteSpace(GroupNameTextBox.Text) && _allRows.Any(r => r.IsChecked);
    }

    private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        ApplyFilters();
    }

    private void TypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ApplyFilters();
    }

    private void ApplyFilters()
    {
        if (HardwareDataGrid == null)
        {
            return;
        }

        var search = SearchTextBox.Text;
        var type = (TypeComboBox.SelectedItem as ComboBoxItem)?.Content as string;

        IEnumerable<HardwareLibraryRow> rows = _allRows;
        if (!string.IsNullOrEmpty(type) && type != "All")
        {
            rows = rows.Where(r => r.Type == type);
        }
        if (!string.IsNullOrWhiteSpace(search))
        {
            rows = rows.Where(r => r.Sku.Contains(search, StringComparison.OrdinalIgnoreCase)
                || r.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        HardwareDataGrid.ItemsSource = rows.ToList();
    }

    private void Select_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }
}
