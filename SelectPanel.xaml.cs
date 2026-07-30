using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace AutocaseMenuDemoWpf;

public partial class SelectPanel : Window
{
    private readonly List<PanelRow> _allRows;

    public SelectPanel()
    {
        InitializeComponent();
        NativeMethods.ApplyRoundedCorners(this);
        NativeMethods.FixMaximizedBounds(this);

        var rows = PanelLibraryData.GetAllRows();
        _allRows = rows;
        PanelDataGrid.ItemsSource = rows;
    }

    public PanelRow? SelectedPanel { get; private set; }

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

    private void PanelDataGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        SelectButton.IsEnabled = PanelDataGrid.SelectedItem != null;
    }

    private void SupplierComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // ComboBoxItem's IsSelected="True" fires this synchronously during InitializeComponent(),
        // before PanelDataGrid (declared later in the XAML) has been assigned yet.
        if (PanelDataGrid == null)
        {
            return;
        }

        var selected = (SupplierComboBox.SelectedItem as ComboBoxItem)?.Content as string;
        PanelDataGrid.ItemsSource = string.IsNullOrEmpty(selected) || selected == "All"
            ? _allRows
            : _allRows.Where(r => r.Supplier == selected).ToList();
    }

    private void Select_Click(object sender, RoutedEventArgs e)
    {
        SelectedPanel = (PanelRow)PanelDataGrid.SelectedItem;
        DialogResult = true;
        Close();
    }

    private void ViewGroupComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selected = (ViewGroupComboBox.SelectedItem as ComboBoxItem)?.Content as string;
        if (selected == "Create Panel Group")
        {
            new CreatePanelGroup { Owner = this }.ShowDialog();
        }
        else if (selected == "Delete Panel Group")
        {
            new DeletePanelGroup { Owner = this }.ShowDialog();
        }

        // Reset back to unselected so re-picking the same option re-opens its dialog next time,
        // and so the combobox doesn't visibly stay on "Create Panel Group"/"Delete Panel Group"
        // once their dialog closes (those are one-shot actions, not a persistent filter like "All").
        ViewGroupComboBox.SelectedIndex = -1;
    }
}
