using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace AutocaseMenuDemoWpf;

public class BillOfMaterialsRow
{
    public int RowNumber { get; set; }
    public string PreviewImagePath { get; set; } = "";
    public string PartNumber { get; set; } = "";
    public string Description { get; set; } = "";
    public string Quantity { get; set; } = "";
    public string Unit { get; set; } = "";
    public string Price { get; set; } = "";
    public string LabourCost { get; set; } = "";
    public string TotalPrice { get; set; } = "";
}

public partial class BillOfMaterials : Window
{
    // This is the project's own live parts list (owned by ProjectWorkspace, not this dialog) - it starts
    // out matching the case's actual Materials selections, and grows whenever new hardware is placed into
    // the viewport (see ProjectWorkspace.Place_Click), so this dialog always shows what's really in the
    // project rather than a fixed demo snapshot.
    public BillOfMaterials(ObservableCollection<BillOfMaterialsRow> rows)
    {
        InitializeComponent();
        NativeMethods.ApplyRoundedCorners(this);
        NativeMethods.FixMaximizedBounds(this);

        BomDataGrid.ItemsSource = rows;
        UpdateTotalCost(rows);

        Loaded += (_, _) => Dispatcher.BeginInvoke(new Action(() =>
        {
            if (rows.Count == 0)
            {
                return;
            }

            BomDataGrid.SelectedItem = rows[0];
            BomDataGrid.ScrollIntoView(rows[0]);
        }), DispatcherPriority.ContextIdle);
    }

    private void UpdateTotalCost(ObservableCollection<BillOfMaterialsRow> rows)
    {
        var total = rows.Sum(r => double.TryParse(r.TotalPrice, NumberStyles.Any, CultureInfo.InvariantCulture, out var value) ? value : 0);
        TotalCostText.Text = $"Total Cost: {total:0.##} GBP";
    }

    private void Root_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton != MouseButton.Left || e.LeftButton != MouseButtonState.Pressed)
        {
            return;
        }

        if (e.ClickCount == 2)
        {
            MaximizeRestore_Click(sender, e);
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

    private void MaximizeRestore_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void ExportCsv_Click(object sender, RoutedEventArgs e)
    {
        new ExportedDialog { Owner = this }.ShowDialog();
    }

    private void ExportPdf_Click(object sender, RoutedEventArgs e)
    {
        new ExportedDialog { Owner = this }.ShowDialog();
    }
}
