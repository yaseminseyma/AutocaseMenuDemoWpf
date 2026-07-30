using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace AutocaseMenuDemoWpf;

public class PanelCutRow
{
    public int RowNumber { get; set; }
    public Brush SwatchColor { get; set; } = Brushes.Gray;
    // Real product photo carried over from the selected panel's own PanelRow.ImagePath (see
    // PanelLibraryData.cs) - matching the reference exactly, including the fact that some materials'
    // real photos are angled corner shots (e.g. Hexaboard) that read as a skewed parallelogram once
    // scaled down, while flat swatch photos (e.g. PVC Laminate) don't - that's a property of each
    // material's own real photo, not something this app should fake with a universal code-level skew.
    // Null falls back to the drawn skewed-swatch thumbnail for panels with no image on file.
    public string? ImagePath { get; set; }
    // Pre-scaled (see PanelCutList's constructor) so the thumbnail's own aspect ratio reflects this
    // row's real Item Length/Item Width - a long panel renders as a long thumbnail, a near-square
    // panel renders closer to a square, matching the reference's own per-row shape variation.
    public double ThumbnailWidth { get; set; }
    public double ThumbnailHeight { get; set; }
    public string PartNumber { get; set; } = "";
    public string Description { get; set; } = "";
    public string ItemQty { get; set; } = "";
    public string ItemLength { get; set; } = "";
    public string ItemWidth { get; set; } = "";
    public string ItemThickness { get; set; } = "";
}

public partial class PanelCutList : Window
{
    // This clone has no independent "Change Dimensions" flow yet (that ribbon button is still a stub),
    // so every project shares this case's actual overall size - only the Panel Type varies per project's
    // own Materials selection (see the selectedPanel parameter). Lid/Base each contribute their own
    // front-back and side panel pair, plus one shared top/bottom pair - five distinct panel pairs total,
    // matching the reference's own row count.
    private const double CaseWidth = 1135.0;
    private const double CaseDepth = 444.0;
    private const double LidHeight = 314.9;
    private const double BaseHeight = 306.9;

    public PanelCutList(PanelRow? selectedPanel)
    {
        InitializeComponent();
        NativeMethods.ApplyRoundedCorners(this);
        NativeMethods.FixMaximizedBounds(this);

        var rows = new List<PanelCutRow>();
        if (selectedPanel != null)
        {
            string Mm(double value) => value.ToString("0.0", CultureInfo.InvariantCulture) + " mm";
            var thickness = $"{selectedPanel.Thickness} {selectedPanel.Unit}";

            (double length, double width)[] pairs =
            {
                (CaseWidth, LidHeight),   // Lid front/back
                (CaseWidth, BaseHeight),  // Base front/back
                (CaseDepth, LidHeight),   // Lid sides
                (CaseDepth, BaseHeight),  // Base sides
                (CaseWidth, CaseDepth),   // Lid top + Base bottom
            };

            const double MaxThumbWidth = 58;
            const double MaxThumbHeight = 38;

            for (var i = 0; i < pairs.Length; i++)
            {
                var (length, width) = pairs[i];
                var scale = Math.Min(MaxThumbWidth / length, MaxThumbHeight / width);

                rows.Add(new PanelCutRow
                {
                    RowNumber = i + 1,
                    SwatchColor = selectedPanel.SwatchColor,
                    ImagePath = selectedPanel.ImagePath,
                    ThumbnailWidth = length * scale,
                    ThumbnailHeight = width * scale,
                    PartNumber = selectedPanel.Sku,
                    Description = selectedPanel.Description,
                    ItemQty = "2",
                    ItemLength = Mm(pairs[i].length),
                    ItemWidth = Mm(pairs[i].width),
                    ItemThickness = thickness,
                });
            }
        }

        PanelCutDataGrid.ItemsSource = rows;
        Loaded += (_, _) => Dispatcher.BeginInvoke(new Action(() =>
        {
            if (rows.Count == 0)
            {
                return;
            }

            PanelCutDataGrid.SelectedItem = rows[0];
            PanelCutDataGrid.ScrollIntoView(rows[0]);
        }), DispatcherPriority.ContextIdle);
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
