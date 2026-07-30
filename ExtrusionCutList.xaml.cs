using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;

namespace AutocaseMenuDemoWpf;

public class ExtrusionCutRow
{
    public int RowNumber { get; set; }
    public string? ImagePath { get; set; }
    public string PartNumber { get; set; } = "";
    public string Description { get; set; } = "";
    public string ItemQty { get; set; } = "";
    public string ItemLength { get; set; } = "";
    public string Angle1Text { get; set; } = "";
    public string Angle2Text { get; set; } = "";
    public double Angle1 { get; set; }
    public double Angle2 { get; set; }
}

// Draws the small technical cross-section shown in the Cut Detail columns. The reference always cuts
// both ends of a piece at the SAME angle (Angle 1 == Angle 2), so the piece's actual silhouette is a
// parallelogram (both edges sheared the same direction) rather than a trapezoid - a plain rectangle is
// just the degenerate 0 deg case of that same shape.
public class CutAngleToPointsConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var angle = value is double d ? d : 0.0;
        const double w = 40, h = 26, lean = 9;
        if (angle < 0)
        {
            return $"{lean},0 {w},0 {w - lean},{h} 0,{h}";
        }
        if (angle > 0)
        {
            return $"0,0 {w - lean},0 {w},{h} {lean},{h}";
        }
        return $"0,0 {w},0 {w},{h} 0,{h}";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

public partial class ExtrusionCutList : Window
{
    // Same shared case geometry PanelCutList already uses (this clone has no independent "Change
    // Dimensions" flow yet, so every project shares this case's actual overall size). The Lid Extrusion
    // is mitered (45 deg) around BOTH the lid's own perimeter and the base's own perimeter - the base's
    // frame sits mirrored relative to the lid's, so its miters run the opposite rotational direction
    // (Angle 1/2 flip sign) even though the piece lengths repeat. The Angle Extrusion runs as straight
    // (0 deg) cuts, four pieces per length.
    private const double CaseWidth = 1135.0;
    private const double CaseDepth = 444.0;
    private const double MiterAllowance = 23.4;
    private const double StraightAllowance = 24.0;

    public ExtrusionCutList(ExtrusionRow? selectedLidExtrusion, ExtrusionRow? selectedAngleExtrusion)
    {
        InitializeComponent();
        NativeMethods.ApplyRoundedCorners(this);
        NativeMethods.FixMaximizedBounds(this);

        string Mm(double value) => value.ToString("0.0", CultureInfo.InvariantCulture) + " mm";

        var rows = new List<ExtrusionCutRow>();

        if (selectedLidExtrusion != null)
        {
            (double length, double angle)[] mitered =
            {
                (CaseWidth + MiterAllowance, -45),  // Lid frame, width side
                (CaseDepth + MiterAllowance, -45),  // Lid frame, depth side
                (CaseWidth + MiterAllowance, 45),   // Base frame, width side (mirrored)
                (CaseDepth + MiterAllowance, 45),   // Base frame, depth side (mirrored)
            };
            foreach (var piece in mitered)
            {
                var angleText = piece.angle.ToString("0", CultureInfo.InvariantCulture);
                rows.Add(new ExtrusionCutRow
                {
                    ImagePath = selectedLidExtrusion.ImagePath,
                    PartNumber = selectedLidExtrusion.Sku,
                    Description = selectedLidExtrusion.Description,
                    ItemQty = "2",
                    ItemLength = Mm(piece.length),
                    Angle1Text = angleText, Angle2Text = angleText,
                    Angle1 = piece.angle, Angle2 = piece.angle,
                });
            }
        }

        if (selectedAngleExtrusion != null)
        {
            double[] straightLengths = { CaseWidth - StraightAllowance, CaseWidth - StraightAllowance, CaseDepth - StraightAllowance, CaseDepth - StraightAllowance };
            foreach (var length in straightLengths)
            {
                rows.Add(new ExtrusionCutRow
                {
                    ImagePath = selectedAngleExtrusion.ImagePath,
                    PartNumber = selectedAngleExtrusion.Sku,
                    Description = selectedAngleExtrusion.Description,
                    ItemQty = "4",
                    ItemLength = Mm(length),
                    Angle1Text = "0", Angle2Text = "0",
                    Angle1 = 0, Angle2 = 0,
                });
            }
        }

        for (var i = 0; i < rows.Count; i++)
        {
            rows[i].RowNumber = i + 1;
        }

        ExtrusionCutDataGrid.ItemsSource = rows;
        Loaded += (_, _) => Dispatcher.BeginInvoke(new Action(() =>
        {
            if (rows.Count == 0)
            {
                return;
            }

            ExtrusionCutDataGrid.SelectedItem = rows[0];
            ExtrusionCutDataGrid.ScrollIntoView(rows[0]);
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
