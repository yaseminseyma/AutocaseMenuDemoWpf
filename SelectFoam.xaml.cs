using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AutocaseMenuDemoWpf;

// Opened from ProjectWorkspace's Internals ribbon "Foam" button. Its own dedicated dialog (not
// SelectHardware/ReplaceLibrary reused) since the filter row and grid columns are genuinely different -
// no Type filter, and Thickness/Unit replace Type - matching this codebase's one-file-per-dialog
// convention even where the outer chrome pattern is copied verbatim.
public partial class SelectFoam : Window
{
    private readonly List<FoamRow> _allRows;

    public SelectFoam()
    {
        InitializeComponent();
        NativeMethods.ApplyRoundedCorners(this);
        NativeMethods.FixMaximizedBounds(this);

        _allRows = FoamLibraryData.GetAllRows();
        FoamDataGrid.ItemsSource = _allRows;
    }

    public FoamRow? SelectedFoam { get; private set; }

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

    private void FoamDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        SelectButton.IsEnabled = FoamDataGrid.SelectedItem != null;
    }

    private void ApplyFilters()
    {
        // ComboBoxItem's IsSelected="True" fires SelectionChanged synchronously during
        // InitializeComponent(), before FoamDataGrid (declared later in the XAML) is assigned yet.
        if (FoamDataGrid == null)
        {
            return;
        }

        var library = (LibraryComboBox.SelectedItem as ComboBoxItem)?.Content as string;
        var supplier = (SupplierComboBox.SelectedItem as ComboBoxItem)?.Content as string;

        IEnumerable<FoamRow> rows = _allRows;
        if (!string.IsNullOrEmpty(library) && library != "All")
        {
            rows = rows.Where(r => r.Library == library);
        }
        if (!string.IsNullOrEmpty(supplier) && supplier != "All")
        {
            rows = rows.Where(r => r.Supplier == supplier);
        }

        FoamDataGrid.ItemsSource = rows.ToList();
    }

    private void LibraryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ApplyFilters();
    }

    private void SupplierComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ApplyFilters();
    }

    private void ViewGroupComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selected = (ViewGroupComboBox.SelectedItem as ComboBoxItem)?.Content as string;
        if (selected == "Create Foam Group")
        {
            new CreateFoamGroup { Owner = this }.ShowDialog();
            SelectViewGroupItem("All");
        }
        else if (selected == "Delete Foam Group")
        {
            new DeleteFoamGroup { Owner = this }.ShowDialog();
            SelectViewGroupItem("All");
        }
    }

    private void SelectViewGroupItem(string content)
    {
        foreach (var obj in ViewGroupComboBox.Items)
        {
            if (obj is ComboBoxItem item && item.Content as string == content)
            {
                item.IsSelected = true;
                break;
            }
        }
    }

    private void Select_Click(object sender, RoutedEventArgs e)
    {
        SelectedFoam = (FoamRow)FoamDataGrid.SelectedItem;
        DialogResult = true;
        Close();
    }
}
