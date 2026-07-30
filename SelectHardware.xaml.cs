using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AutocaseMenuDemoWpf;

public partial class SelectHardware : Window
{
    private readonly List<HardwareLibraryRow> _allRows;

    public SelectHardware(string categoryLabel, params string[] matchingTypes)
    {
        InitializeComponent();
        NativeMethods.ApplyRoundedCorners(this);
        NativeMethods.FixMaximizedBounds(this);

        // _allRows must be assigned BEFORE any ComboBoxItem is added with IsSelected="True" - adding a
        // selected item fires SelectionChanged synchronously (HardwareDataGrid already exists at this point
        // since InitializeComponent() already ran, so the "is HardwareDataGrid null yet" guard in
        // ApplyFilters() does NOT catch this), and ApplyFilters() reads _allRows immediately.
        _allRows = HardwareLibraryData.GetAllRows().Where(r => matchingTypes.Contains(r.Type)).ToList();
        HardwareDataGrid.ItemsSource = _allRows;

        // The Type filter is locked to the hardware category the tile was opened for (e.g. "Corner"
        // covers both the "Castor & Wheel" and "Corner" Type values) - matches the reference exactly.
        TypeComboBox.Items.Add(new ComboBoxItem { Content = categoryLabel, IsSelected = true });
        TypeComboBox.IsEnabled = false;

        // View Group is likewise locked to "All" (disabled) for a tile-specific picker - you can't
        // create/delete a hardware group while browsing just one tile's category.
        ViewGroupComboBox.Items.Add(new ComboBoxItem { Content = "All", IsSelected = true });
        ViewGroupComboBox.IsEnabled = false;
    }

    // Opened from the ribbon's "Place" button - the general/unfiltered hardware library, not locked to a
    // single tile's category, matching the reference's "Type: All" view.
    public SelectHardware()
    {
        InitializeComponent();
        NativeMethods.ApplyRoundedCorners(this);
        NativeMethods.FixMaximizedBounds(this);

        _allRows = HardwareLibraryData.GetAllRows();
        HardwareDataGrid.ItemsSource = _allRows;

        TypeComboBox.Items.Add(new ComboBoxItem { Content = "All", IsSelected = true });
        TypeComboBox.Items.Add(new ComboBoxItem { Content = "Brace" });
        TypeComboBox.Items.Add(new ComboBoxItem { Content = "Castor & Wheel" });
        TypeComboBox.Items.Add(new ComboBoxItem { Content = "Corner" });
        TypeComboBox.Items.Add(new ComboBoxItem { Content = "Handle" });
        TypeComboBox.Items.Add(new ComboBoxItem { Content = "Dish" });
        TypeComboBox.Items.Add(new ComboBoxItem { Content = "Feet" });
        TypeComboBox.Items.Add(new ComboBoxItem { Content = "Hinge & Lid Stay" });
        TypeComboBox.Items.Add(new ComboBoxItem { Content = "Latch" });
        TypeComboBox.Items.Add(new ComboBoxItem { Content = "Badge" });
        TypeComboBox.Items.Add(new ComboBoxItem { Content = "Fixing" });

        // View Group: "Create View Group"/"Delete View Group" are one-shot actions that open their own
        // dialog and then hand selection back to "All" - matches the reference's "Place" screen exactly.
        ViewGroupComboBox.Items.Add(new ComboBoxItem { Content = "Create View Group" });
        ViewGroupComboBox.Items.Add(new ComboBoxItem { Content = "Delete View Group" });
        ViewGroupComboBox.Items.Add(new ComboBoxItem { Content = "All" });
        ViewGroupComboBox.SelectionChanged += ViewGroupComboBox_SelectionChanged;
        SelectViewGroupItem("All");
    }

    public HardwareLibraryRow? SelectedHardware { get; private set; }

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

    private void HardwareDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        SelectButton.IsEnabled = HardwareDataGrid.SelectedItem != null;
    }

    private void ApplyFilters()
    {
        // ComboBoxItem's IsSelected="True" fires SelectionChanged synchronously during
        // InitializeComponent(), before HardwareDataGrid (declared later in the XAML) is assigned yet.
        if (HardwareDataGrid == null)
        {
            return;
        }

        var type = (TypeComboBox.SelectedItem as ComboBoxItem)?.Content as string;
        var supplier = (SupplierComboBox.SelectedItem as ComboBoxItem)?.Content as string;

        IEnumerable<HardwareLibraryRow> rows = _allRows;
        if (!string.IsNullOrEmpty(type) && type != "All")
        {
            rows = rows.Where(r => r.Type == type);
        }
        if (!string.IsNullOrEmpty(supplier) && supplier != "All")
        {
            rows = rows.Where(r => r.Supplier == supplier);
        }

        HardwareDataGrid.ItemsSource = rows.ToList();
    }

    private void TypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ApplyFilters();
    }

    private void ViewGroupComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selected = (ViewGroupComboBox.SelectedItem as ComboBoxItem)?.Content as string;
        if (selected == "Create View Group")
        {
            new CreateHardwareGroup { Owner = this }.ShowDialog();
            SelectViewGroupItem("All");
        }
        else if (selected == "Delete View Group")
        {
            new DeleteHardwareGroup { Owner = this }.ShowDialog();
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

    private void SupplierComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ApplyFilters();
    }

    private void Select_Click(object sender, RoutedEventArgs e)
    {
        SelectedHardware = (HardwareLibraryRow)HardwareDataGrid.SelectedItem;
        DialogResult = true;
        Close();
    }
}
