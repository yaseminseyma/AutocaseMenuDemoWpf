using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AutocaseMenuDemoWpf;

// Opened from Trays placement mode's confirm button (see TraysConfirm_Click in
// ProjectWorkspace.xaml.cs). Its own dedicated dialog, but reuses the exact same panel catalog as
// SelectPanel.xaml/PanelLibraryData - matching the reference, which shows the same material rows.
public partial class TrayMaterials : Window
{
    private readonly List<PanelRow> _allRows;

    public TrayMaterials()
    {
        InitializeComponent();
        NativeMethods.ApplyRoundedCorners(this);
        NativeMethods.FixMaximizedBounds(this);

        _allRows = PanelLibraryData.GetAllRows();
        PanelDataGrid.ItemsSource = _allRows;
    }

    public PanelRow? SelectedMaterial { get; private set; }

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

    private void PanelDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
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
        SelectedMaterial = (PanelRow)PanelDataGrid.SelectedItem;
        DialogResult = true;
        Close();
    }
}
