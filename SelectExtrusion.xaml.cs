using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AutocaseMenuDemoWpf;

public partial class SelectExtrusion : Window
{
    private readonly List<ExtrusionRow> _allRows;

    // Angle Extrusion opens this with ("Double Angle Extrusion", "Single Angle Extrusion"); Lid Extrusion
    // opens it with ("Hybrid Extrusion", "Tongue & Groove Extrusion") - each tile only ever shows and
    // filters within its own two Type values, not the full shared extrusion library.
    public SelectExtrusion(params string[] matchingTypes)
    {
        InitializeComponent();
        NativeMethods.ApplyRoundedCorners(this);
        NativeMethods.FixMaximizedBounds(this);

        _allRows = ExtrusionLibraryData.GetAllRows().Where(r => matchingTypes.Contains(r.Type)).ToList();
        ExtrusionDataGrid.ItemsSource = _allRows;

        TypeComboBox.Items.Add(new ComboBoxItem { Content = "All", IsSelected = true });
        foreach (var type in matchingTypes)
        {
            TypeComboBox.Items.Add(new ComboBoxItem { Content = type });
        }
    }

    public ExtrusionRow? SelectedExtrusion { get; private set; }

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

    private void ExtrusionDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        SelectButton.IsEnabled = ExtrusionDataGrid.SelectedItem != null;
    }

    private void ApplyFilters()
    {
        // ComboBoxItem's IsSelected="True" fires SelectionChanged synchronously during
        // InitializeComponent(), before ExtrusionDataGrid (declared later in the XAML) is assigned yet.
        if (ExtrusionDataGrid == null)
        {
            return;
        }

        var type = (TypeComboBox.SelectedItem as ComboBoxItem)?.Content as string;
        var supplier = (SupplierComboBox.SelectedItem as ComboBoxItem)?.Content as string;

        IEnumerable<ExtrusionRow> rows = _allRows;
        if (!string.IsNullOrEmpty(type) && type != "All")
        {
            rows = rows.Where(r => r.Type == type);
        }
        if (!string.IsNullOrEmpty(supplier) && supplier != "All")
        {
            rows = rows.Where(r => r.Supplier == supplier);
        }

        ExtrusionDataGrid.ItemsSource = rows.ToList();
    }

    private void TypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ApplyFilters();
    }

    private void SupplierComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ApplyFilters();
    }

    private void Select_Click(object sender, RoutedEventArgs e)
    {
        SelectedExtrusion = (ExtrusionRow)ExtrusionDataGrid.SelectedItem;
        DialogResult = true;
        Close();
    }

    private void ViewGroupComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selected = (ViewGroupComboBox.SelectedItem as ComboBoxItem)?.Content as string;
        if (selected == "Create Angle Group")
        {
            new CreateAngleGroup { Owner = this }.ShowDialog();
        }
        else if (selected == "Delete Angle Group")
        {
            new DeleteAngleGroup { Owner = this }.ShowDialog();
        }

        // Reset back to unselected so re-picking the same option re-opens its dialog next time,
        // and so the combobox doesn't visibly stay on "Create Angle Group"/"Delete Angle Group"
        // once their dialog closes (those are one-shot actions, not a persistent filter like "All").
        ViewGroupComboBox.SelectedIndex = -1;
    }
}
