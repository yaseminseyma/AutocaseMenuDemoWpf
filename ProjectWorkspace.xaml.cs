using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace AutocaseMenuDemoWpf;

public partial class ProjectWorkspace : Window
{
    private string _projectName;

    // The project's own live parts list, shown by BillOfMaterials. Every project is created with
    // different materials, so this starts EMPTY (not a fixed demo snapshot) - the Panel/Lid Extrusion/
    // Angle Extrusion rows are (re)built from whatever this project's own Materials dialog selections
    // actually are (see RebuildMaterialsRows), and it grows further whenever new hardware is placed into
    // the viewport (see Place_Click). No pricing database is wired up for arbitrary catalog SKUs, so
    // Materials-derived rows show "-" for Price/Labour Cost/Total Price rather than invented numbers.
    private readonly ObservableCollection<BillOfMaterialsRow> _billOfMaterialsRows = new();

    // How many of the leading rows in _billOfMaterialsRows came from the Materials dialog (Panel/Lid
    // Extrusion/Angle Extrusion) - tracked so RebuildMaterialsRows can replace just those without
    // disturbing hardware rows appended afterward by Place_Click.
    private int _materialsRowCount;

    // This project's actual selected Panel Type, kept for PanelCutList (which needs to know the real
    // Panel Type/Description/Thickness/swatch color, not a fixed demo snapshot).
    private PanelRow? _selectedPanel;

    // This project's actual selected Lid/Angle Extrusion, kept for ExtrusionCutList (which needs the
    // real SKU/Description/photo, not a fixed demo snapshot).
    private ExtrusionRow? _selectedLidExtrusion;
    private ExtrusionRow? _selectedAngleExtrusion;

    public ProjectWorkspace(string projectName)
    {
        InitializeComponent();
        NativeMethods.ApplyRoundedCorners(this);
        NativeMethods.FixMaximizedBounds(this);
        _projectName = projectName;
        TitleText.Text = $"Autocase V1.3.1   {projectName}";
        FileTabText.Text = $"{projectName}.iam";

        // Materials must be open automatically the first time this workspace appears for a new
        // project - deferred to Loaded (rather than opened right here in the constructor) so this
        // window is actually shown/positioned first, since MaterialsDialog centers on its owner.
        Loaded += ProjectWorkspace_Loaded;
    }

    private void ProjectWorkspace_Loaded(object sender, RoutedEventArgs e)
    {
        Loaded -= ProjectWorkspace_Loaded;
        // MainPage (still open behind NewProject) can regain foreground activation asynchronously as
        // NewProject closes - that can still be pending when Loaded fires here. Defer to ContextIdle so
        // this runs only once every pending message (including that activation handoff) has fully
        // drained, THEN activate this window and open Materials - guaranteeing Materials ends up on top
        // of this workspace instead of racing MainPage for the foreground.
        Dispatcher.BeginInvoke(new Action(() =>
        {
            Activate();
            OpenMaterialsDialog();
        }), DispatcherPriority.ContextIdle);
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

    private void Minimize_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void MaximizeRestore_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
    }

    private void ShellClose_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void Exit_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void Materials_Click(object sender, RoutedEventArgs e)
    {
        OpenMaterialsDialog();
    }

    private void OpenMaterialsDialog()
    {
        var dialog = new MaterialsDialog { Owner = this };
        if (dialog.ShowDialog() != true)
        {
            // Materials is the only thing standing between opening the workspace and reaching the 3D
            // viewport, so cancelling it means abandoning the new project - matches the prior in-window
            // overlay's Cancel behavior, which just closed this whole window.
            Close();
            return;
        }

        RebuildMaterialsRows(dialog);
    }

    // Replaces just the leading Materials-derived rows (Panel/Lid Extrusion/Angle Extrusion) with this
    // project's actual current selections, leaving any hardware rows Place_Click appended afterward
    // untouched. No pricing data exists for arbitrary catalog SKUs in this clone, so these rows show "-"
    // for Price/Labour Cost/Total Price.
    private void RebuildMaterialsRows(MaterialsDialog dialog)
    {
        _selectedPanel = dialog.SelectedPanel;
        _selectedLidExtrusion = dialog.SelectedLidExtrusion;
        _selectedAngleExtrusion = dialog.SelectedAngleExtrusion;

        for (var i = 0; i < _materialsRowCount; i++)
        {
            _billOfMaterialsRows.RemoveAt(0);
        }

        var newRows = new System.Collections.Generic.List<BillOfMaterialsRow>();
        if (dialog.SelectedPanel is { } panel)
        {
            newRows.Add(new BillOfMaterialsRow
            {
                PartNumber = panel.Sku, Description = panel.Description, Unit = "Square Metre",
                Quantity = "-", Price = "-", LabourCost = "-", TotalPrice = "-",
                PreviewImagePath = panel.ImagePath ?? "",
            });
        }
        if (dialog.SelectedLidExtrusion is { } lidExtrusion)
        {
            newRows.Add(new BillOfMaterialsRow
            {
                PartNumber = lidExtrusion.Sku, Description = lidExtrusion.Description, Unit = "Metre",
                Quantity = "-", Price = "-", LabourCost = "-", TotalPrice = "-",
                PreviewImagePath = lidExtrusion.ImagePath ?? "",
            });
        }
        if (dialog.SelectedAngleExtrusion is { } angleExtrusion)
        {
            newRows.Add(new BillOfMaterialsRow
            {
                PartNumber = angleExtrusion.Sku, Description = angleExtrusion.Description, Unit = "Metre",
                Quantity = "-", Price = "-", LabourCost = "-", TotalPrice = "-",
                PreviewImagePath = angleExtrusion.ImagePath ?? "",
            });
        }

        for (var i = 0; i < newRows.Count; i++)
        {
            _billOfMaterialsRows.Insert(i, newRows[i]);
        }
        _materialsRowCount = newRows.Count;

        RenumberBillOfMaterialsRows();
        RenderViewport();
    }

    // Which of the case's 6 orthographic faces (or the default 3/4 isometric view) DesignViewportCanvas
    // currently shows - changed via the nav cube's NavCube*_Click handlers, reset via NavCubeHome_Click.
    private enum ViewportView { Iso, Top, Bottom, Front, Back, Left, Right }
    private ViewportView _viewportView = ViewportView.Iso;

    // The nav cube's own current orientation - which 2 side faces it shows (in its left/right slots) and
    // whether its vertical slot shows Top or Bottom. _navCubeSideIndex indexes into the side faces' actual
    // real-world adjacency order (walking the index either direction cycles through all 4 side faces, two
    // at a time); NavCubeFlip_Click swaps the vertical slot between Top/Bottom so Bottom's own neighbors
    // become reachable too. This is a UI convenience for exploring all 6 faces from 3 click targets - it
    // doesn't attempt to be a physically exact mirror of what Bottom-anchored corners look like from below.
    private static readonly ViewportView[] NavCubeSideFaceCycle = { ViewportView.Front, ViewportView.Right, ViewportView.Back, ViewportView.Left };
    private int _navCubeSideIndex;
    private ViewportView _navCubeVerticalFace = ViewportView.Top;
    private ViewportView NavCubeLeftFace => NavCubeSideFaceCycle[_navCubeSideIndex];
    private ViewportView NavCubeRightFace => NavCubeSideFaceCycle[(_navCubeSideIndex + 1) % NavCubeSideFaceCycle.Length];

    // Same shared case geometry PanelCutList/ExtrusionCutList already use (this clone has no independent
    // "Change Dimensions" flow, so every project shares this case's actual overall size).
    private const double CaseWidth = 1135.0;
    private const double CaseDepth = 444.0;
    private const double LidHeight = 314.9;
    private const double BaseHeight = 306.9;
    private const double CaseTotalHeight = LidHeight + BaseHeight;

    private void NavCubeVerticalSlot_Click(object sender, MouseButtonEventArgs e)
    {
        _viewportView = _navCubeVerticalFace;
        RenderViewport();
    }

    private void NavCubeLeftSlot_Click(object sender, MouseButtonEventArgs e)
    {
        _viewportView = NavCubeLeftFace;
        _navCubeSideIndex = (_navCubeSideIndex - 1 + NavCubeSideFaceCycle.Length) % NavCubeSideFaceCycle.Length;
        RenderViewport();
        RenderNavCube();
    }

    private void NavCubeRightSlot_Click(object sender, MouseButtonEventArgs e)
    {
        _viewportView = NavCubeRightFace;
        _navCubeSideIndex = (_navCubeSideIndex + 1) % NavCubeSideFaceCycle.Length;
        RenderViewport();
        RenderNavCube();
    }

    private void NavCubeFlip_Click(object sender, RoutedEventArgs e)
    {
        _navCubeVerticalFace = _navCubeVerticalFace == ViewportView.Top ? ViewportView.Bottom : ViewportView.Top;
        RenderNavCube();
    }

    private void NavCubeHome_Click(object sender, RoutedEventArgs e)
    {
        _viewportView = ViewportView.Iso;
        _navCubeSideIndex = 0;
        _navCubeVerticalFace = ViewportView.Top;
        RenderViewport();
        RenderNavCube();
    }

    // Updates the nav cube's own 3 face labels to match its current orientation (see the field comments
    // above) - called after any interaction that changes that orientation.
    private void RenderNavCube()
    {
        NavCubeTopLabel.Text = _navCubeVerticalFace.ToString().ToUpperInvariant();
        NavCubeLeftLabel.Text = NavCubeLeftFace.ToString().ToUpperInvariant();
        NavCubeRightLabel.Text = NavCubeRightFace.ToString().ToUpperInvariant();
    }

    // Redraws DesignViewportCanvas from scratch for the current _viewportView, painting faces from the
    // project's actual selected Panel swatch (falling back to a neutral gray before a Panel is picked),
    // and only showing lid-seam/perimeter trim when a Lid Extrusion is selected and corner-post/perimeter
    // trim when an Angle Extrusion is selected - the trim represents those specific parts, so it
    // shouldn't appear before they're chosen.
    private void RenderViewport()
    {
        DesignViewportCanvas.Children.Clear();

        var baseColor = (_selectedPanel?.SwatchColor as SolidColorBrush)?.Color ?? Color.FromRgb(0x6B, 0x6E, 0x74);
        var trimBrush = new SolidColorBrush(Color.FromRgb(0xC0, 0xC4, 0xC8));
        var showLidTrim = _selectedLidExtrusion != null;
        var showAngleTrim = _selectedAngleExtrusion != null;

        if (_viewportView == ViewportView.Iso)
        {
            RenderIsoView(baseColor, trimBrush, showLidTrim, showAngleTrim);
        }
        else
        {
            RenderOrthoView(baseColor, showLidTrim, showAngleTrim);
            RenderPlacedHardware();
        }

        RenderInternalsViewport();
    }

    // The default 3/4 view: an isometric projection of the case's 8 corners (x=width, y=depth,
    // z=height) - screenX=(x-y)*cos30, screenY=(x+y)*sin30-z - scaled by 0.25 and translated to sit
    // inside DesignViewportCanvas's 362x373 area.
    private void RenderIsoView(Color baseColor, Brush trimBrush, bool showLidTrim, bool showAngleTrim)
    {
        AddFilledPath("M9.9,65.1 L106,9.6 L351.7,151.4 L255.6,206.9 Z", new SolidColorBrush(ShadeColor(baseColor, 1.25)));
        AddFilledPath("M9.9,65.1 L9.9,220.5 L255.6,362.4 L255.6,206.9 Z", new SolidColorBrush(ShadeColor(baseColor, 0.55)));
        AddFilledPath("M351.7,151.4 L351.7,306.9 L255.6,362.4 L255.6,206.9 Z", new SolidColorBrush(ShadeColor(baseColor, 0.85)));

        if (showLidTrim)
        {
            AddStrokedPath("M9.9,143.8 L255.6,285.7 L351.7,230.2", trimBrush, 3);
            AddStrokedPath("M9.9,65.1 L106,9.6 L351.7,151.4 L255.6,206.9 Z", trimBrush, 2);
        }
        if (showAngleTrim)
        {
            AddStrokedPath("M9.9,220.5 L255.6,362.4 L351.7,306.9", trimBrush, 2);
            AddStrokedPath("M9.9,65.1 L9.9,220.5 M255.6,206.9 L255.6,362.4 M351.7,151.4 L351.7,306.9", trimBrush, 4);
        }
    }

    // A flat, single-face orthographic view (Top/Bottom/Front/Back/Left/Right), scaled to fit the same
    // canvas area. Front/Back/Left/Right ("side" views) show the case's actual real height, so the
    // lid/base seam lands at its true proportional position; Top/Bottom show the case's footprint
    // (Width x Depth), with no seam since it isn't visible from directly above/below. Styled as a framed
    // panel matching the reference: a full-perimeter metal frame with black corner caps (the Angle
    // Extrusion's own corner/edge protection - shown only once an Angle Extrusion is selected) and, on
    // side views, a thicker seam bar where the lid meets the base (the Lid Extrusion's own trim piece -
    // shown only once a Lid Extrusion is selected). No handle/latch graphics: those are Hardware, placed
    // later via Place_Click/SelectHardware, not part of the initial Materials-driven build.
    // The scaled screen rect (and, for side views, seam Y) a given orthographic view's face occupies
    // within DesignViewportCanvas's 362x373 area - shared by RenderOrthoView (drawing) and
    // RenderPlacementMarkers (positioning the 9 snap points on top of whatever face is currently shown).
    private (double left, double top, double right, double bottom, double seamY, bool isSideView, double scale) GetOrthoRect(ViewportView view)
    {
        var isSideView = view is ViewportView.Front or ViewportView.Back or ViewportView.Left or ViewportView.Right;
        double realW, realH;
        switch (view)
        {
            case ViewportView.Front:
            case ViewportView.Back:
                realW = CaseWidth; realH = CaseTotalHeight;
                break;
            case ViewportView.Left:
            case ViewportView.Right:
                realW = CaseDepth; realH = CaseTotalHeight;
                break;
            default: // Top, Bottom
                realW = CaseWidth; realH = CaseDepth;
                break;
        }

        const double canvasW = 362, canvasH = 373, maxContent = 280;
        var scale = Math.Min(maxContent / realW, maxContent / realH);
        var rectW = realW * scale;
        var rectH = realH * scale;
        var left = (canvasW - rectW) / 2;
        var top = (canvasH - rectH) / 2;
        var right = left + rectW;
        var bottom = top + rectH;
        var seamY = isSideView ? bottom - BaseHeight * scale : (top + bottom) / 2;

        return (left, top, right, bottom, seamY, isSideView, scale);
    }

    private void RenderOrthoView(Color baseColor, bool showLidTrim, bool showAngleTrim)
    {
        var (left, top, right, bottom, seamY, isSideView, scale) = GetOrthoRect(_viewportView);

        // Real-world extrusion profile widths, scaled the same way the case dimensions themselves are -
        // keeps the frame/seam/corner-cap proportions consistent whichever face is being viewed.
        const double TrimWidthMm = 35;
        const double SeamBarWidthMm = 35;
        const double CornerCapMm = 46;
        var frameWidth = TrimWidthMm * scale;
        var seamBarHalfHeight = SeamBarWidthMm * scale / 2;
        var cornerCapSize = CornerCapMm * scale;

        var panelBrush = new SolidColorBrush(ShadeColor(baseColor, 0.85));
        if (showAngleTrim)
        {
            AddFilledPath(RectPath(left, top, right, bottom), MetallicTrimBrush());
            AddFilledPath(RectPath(left + frameWidth, top + frameWidth, right - frameWidth, bottom - frameWidth), panelBrush);
        }
        else
        {
            AddFilledPath(RectPath(left, top, right, bottom), panelBrush);
        }

        if (isSideView && showLidTrim)
        {
            AddFilledPath(RectPath(left, seamY - seamBarHalfHeight, right, seamY + seamBarHalfHeight), MetallicTrimBrush());
        }

        if (showAngleTrim)
        {
            AddFilledPath(RectPath(left, top, left + cornerCapSize, top + cornerCapSize), Brushes.Black);
            AddFilledPath(RectPath(right - cornerCapSize, top, right, top + cornerCapSize), Brushes.Black);
            AddFilledPath(RectPath(left, bottom - cornerCapSize, left + cornerCapSize, bottom), Brushes.Black);
            AddFilledPath(RectPath(right - cornerCapSize, bottom - cornerCapSize, right, bottom), Brushes.Black);
        }
    }

    // A brushed-metal look (light/mid-gray/light) for the extrusion frame and seam bar.
    private static Brush MetallicTrimBrush()
    {
        var brush = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(1, 1) };
        brush.GradientStops.Add(new GradientStop(Color.FromRgb(0xEE, 0xEE, 0xEC), 0.0));
        brush.GradientStops.Add(new GradientStop(Color.FromRgb(0x9A, 0x9E, 0xA2), 0.5));
        brush.GradientStops.Add(new GradientStop(Color.FromRgb(0xEE, 0xEE, 0xEC), 1.0));
        return brush;
    }

    private void AddFilledPath(string data, Brush fill)
    {
        DesignViewportCanvas.Children.Add(new System.Windows.Shapes.Path { Data = Geometry.Parse(data), Fill = fill });
    }

    private void AddStrokedPath(string data, Brush stroke, double thickness)
    {
        DesignViewportCanvas.Children.Add(new System.Windows.Shapes.Path { Data = Geometry.Parse(data), Stroke = stroke, StrokeThickness = thickness });
    }

    // Geometry mini-language strings must use invariant-culture decimal points ("123.4"), not the
    // current UI culture's separator (Turkish renders doubles as "123,4"), or Geometry.Parse throws.
    private static string F(double value) => value.ToString(System.Globalization.CultureInfo.InvariantCulture);

    private static string RectPath(double left, double top, double right, double bottom) =>
        $"M{F(left)},{F(top)} L{F(right)},{F(top)} L{F(right)},{F(bottom)} L{F(left)},{F(bottom)} Z";

    private static string LinePath(double x1, double y1, double x2, double y2) =>
        $"M{F(x1)},{F(y1)} L{F(x2)},{F(y2)}";

    // Scales a color's brightness (factor > 1 lightens, < 1 darkens) to fake per-face isometric
    // lighting from a single flat swatch color - the same swatch, three shades, one per visible face.
    private static Color ShadeColor(Color color, double factor)
    {
        byte Scale(byte channel) => (byte)Math.Clamp(channel * factor, 0, 255);
        return Color.FromRgb(Scale(color.R), Scale(color.G), Scale(color.B));
    }

    private void RenumberBillOfMaterialsRows()
    {
        for (var i = 0; i < _billOfMaterialsRows.Count; i++)
        {
            _billOfMaterialsRows[i].RowNumber = i + 1;
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        new SavedDialog { Owner = this }.ShowDialog();
    }

    private void SaveAs_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveAsDialog(_projectName) { Owner = this };
        if (dialog.ShowDialog() == true)
        {
            _projectName = dialog.ProjectName;
            TitleText.Text = $"Autocase V1.3.1   {_projectName}";
            FileTabText.Text = $"{_projectName}.iam";
        }
    }

    private void Place_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SelectHardware { Owner = this };
        if (dialog.ShowDialog() == true && dialog.SelectedHardware != null)
        {
            EnterHardwarePlacementMode(dialog.SelectedHardware);
        }
    }

    // The hardware item chosen from Place/SelectHardware, held until the user picks a snap point and
    // confirms (or cancels) - see EnterHardwarePlacementMode/PlacementConfirm_Click/PlacementCancel_Click.
    private HardwareLibraryRow? _pendingHardware;
    // Trays placement mode: _traysStep counts completed selection steps (0 = picking Back, 1 = picking
    // Bottom, 2 = both done - Trim/confirm active). See TraysStepPanel's XAML comment for the full flow.
    private bool _traysModeActive;
    private int _traysStep;
    // Drawers placement mode: identical shape to Trays mode above, just its own independent state (see
    // DrawersStepPanel's XAML comment). Only one of Trays/Drawers mode is ever active at a time -
    // entering one exits the other, see Trays_Click/Drawers_Click.
    private bool _drawersModeActive;
    private int _drawersStep;
    private int? _selectedPlacementIndex;

    private void EnterHardwarePlacementMode(HardwareLibraryRow hardware)
    {
        _pendingHardware = hardware;
        _selectedPlacementIndex = null;

        // The 9 snap points only make sense on a single flat face - if the isometric 3/4 view is active,
        // switch to Front first so there's an unambiguous face to place on.
        if (_viewportView == ViewportView.Iso)
        {
            _viewportView = ViewportView.Front;
            RenderViewport();
        }

        RenderPlacementMarkers();
        PlacementMarkersCanvas.Visibility = Visibility.Visible;
        PlacementConfirmToolbar.Visibility = Visibility.Visible;
        UpdatePlacementConfirmState();
    }

    // Draws the 9 snap-point markers (corners, edge midpoints, and center - including the lid/base seam
    // on side views) over whatever face _viewportView is currently showing, highlighting whichever one
    // (if any) is currently selected.
    private void RenderPlacementMarkers()
    {
        PlacementMarkersCanvas.Children.Clear();
        var (left, top, right, bottom, seamY, _, _) = GetOrthoRect(_viewportView);
        var midX = (left + right) / 2;

        double[] xs = { left, midX, right };
        double[] ys = { top, seamY, bottom };

        var index = 0;
        foreach (var y in ys)
        {
            foreach (var x in xs)
            {
                AddPlacementMarker(x, y, index, index == _selectedPlacementIndex);
                index++;
            }
        }
    }

    private const double PlacementMarkerRadius = 8;

    private void AddPlacementMarker(double x, double y, int index, bool isSelected)
    {
        var radius = isSelected ? PlacementMarkerRadius * 1.25 : PlacementMarkerRadius;
        var marker = new System.Windows.Shapes.Ellipse
        {
            Width = radius * 2,
            Height = radius * 2,
            Fill = new SolidColorBrush(isSelected ? Color.FromRgb(0x4C, 0xAF, 0x50) : Color.FromRgb(0xC9, 0xC0, 0x1E)),
            Stroke = Brushes.Black,
            StrokeThickness = 0.6,
            Cursor = Cursors.Hand,
            Tag = index,
        };
        Canvas.SetLeft(marker, x - radius);
        Canvas.SetTop(marker, y - radius);
        marker.MouseLeftButtonDown += PlacementMarker_Click;
        PlacementMarkersCanvas.Children.Add(marker);
    }

    private void PlacementMarker_Click(object sender, MouseButtonEventArgs e)
    {
        _selectedPlacementIndex = (int)((System.Windows.Shapes.Ellipse)sender).Tag;
        RenderPlacementMarkers();
        UpdatePlacementConfirmState();
    }

    private void UpdatePlacementConfirmState()
    {
        var enabled = _selectedPlacementIndex.HasValue;
        PlacementConfirmButton.IsEnabled = enabled;
        PlacementConfirmCheckPath.Opacity = enabled ? 1.0 : 0.4;
    }

    // Confirming a snap point doesn't place the hardware yet - it hands off to the detailed positioning
    // screen (step 2) for the actual exact offset/rotation, matching the reference: the mini toolbar's
    // check just advances the flow, it isn't the final commit.
    private void PlacementConfirm_Click(object sender, RoutedEventArgs e)
    {
        if (_pendingHardware == null || !_selectedPlacementIndex.HasValue)
        {
            return;
        }

        PlacementMarkersCanvas.Visibility = Visibility.Collapsed;
        PlacementConfirmToolbar.Visibility = Visibility.Collapsed;
        EnterDetailedPositioningMode();
    }

    private void PlacementCancel_Click(object sender, RoutedEventArgs e)
    {
        ExitHardwarePlacementMode();
    }

    // Where a position preset measures from: Start = left/top edge, End = right/bottom edge, Center =
    // the face's own geometric center (same on both axes).
    private enum EdgeAnchor { Start, Center, End }

    // The reference's own preset ladder, mirrored around Center: distances increase from each edge
    // toward the middle, so the same array drives both the horizontal (top) and vertical (left) preset
    // rows - only the axis they're applied to differs.
    private static readonly (EdgeAnchor Edge, double DistanceMm)[] PositionPresets =
    {
        (EdgeAnchor.Start, 20), (EdgeAnchor.Start, 50), (EdgeAnchor.Start, 100), (EdgeAnchor.Start, 200),
        (EdgeAnchor.Center, 0),
        (EdgeAnchor.End, 200), (EdgeAnchor.End, 100), (EdgeAnchor.End, 50), (EdgeAnchor.End, 20),
    };

    private (EdgeAnchor Edge, double DistanceMm) _placementHorizontal = PositionPresets[4];
    private (EdgeAnchor Edge, double DistanceMm) _placementVertical = PositionPresets[4];
    private double _placementRotation;

    private void EnterDetailedPositioningMode()
    {
        _placementHorizontal = PositionPresets[4];
        _placementVertical = PositionPresets[4];
        _placementRotation = 0;

        BuildPositionPresetButtons(PositioningHorizontalPresets, isHorizontal: true);
        BuildPositionPresetButtons(PositioningVerticalPresets, isHorizontal: false);

        PositioningHorizontalPresets.Visibility = Visibility.Visible;
        PositioningVerticalPanel.Visibility = Visibility.Visible;
        PositioningGhostCanvas.Visibility = Visibility.Visible;

        RenderDetailedPositioning();
    }

    private static string PresetLabel((EdgeAnchor Edge, double DistanceMm) preset) =>
        preset.Edge == EdgeAnchor.Center ? "Center" : preset.DistanceMm.ToString("0", System.Globalization.CultureInfo.InvariantCulture);

    private void BuildPositionPresetButtons(Panel container, bool isHorizontal)
    {
        container.Children.Clear();
        for (var i = 0; i < PositionPresets.Length; i++)
        {
            var index = i;
            var border = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(0x5A, 0x62, 0x70)),
                CornerRadius = new CornerRadius(10),
                Margin = isHorizontal ? new Thickness(3, 0, 3, 0) : new Thickness(0, 3, 0, 3),
                Padding = new Thickness(8, 3, 8, 3),
                Cursor = Cursors.Hand,
                Child = new TextBlock
                {
                    Text = PresetLabel(PositionPresets[index]),
                    FontSize = 10,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.White,
                },
            };
            border.MouseLeftButtonDown += (_, _) => SelectPositionPreset(index, isHorizontal);
            container.Children.Add(border);
        }
    }

    private void SelectPositionPreset(int index, bool isHorizontal)
    {
        if (isHorizontal)
        {
            _placementHorizontal = PositionPresets[index];
        }
        else
        {
            _placementVertical = PositionPresets[index];
        }

        RenderDetailedPositioning();
    }

    // Redraws the crosshair guides and the green ghost preview at whatever position the currently
    // selected horizontal/vertical presets (and rotation) resolve to.
    private void RenderDetailedPositioning()
    {
        PositioningGhostCanvas.Children.Clear();
        var (left, top, right, bottom, _, _, scale) = GetOrthoRect(_viewportView);

        var ghostX = _placementHorizontal.Edge switch
        {
            EdgeAnchor.Start => left + _placementHorizontal.DistanceMm * scale,
            EdgeAnchor.End => right - _placementHorizontal.DistanceMm * scale,
            _ => (left + right) / 2,
        };
        var ghostY = _placementVertical.Edge switch
        {
            EdgeAnchor.Start => top + _placementVertical.DistanceMm * scale,
            EdgeAnchor.End => bottom - _placementVertical.DistanceMm * scale,
            _ => (top + bottom) / 2,
        };

        AddDashedLine(left, ghostY, right, ghostY);
        AddDashedLine(ghostX, top, ghostX, bottom);

        const double ghostW = 46, ghostH = 34;
        var ghost = new System.Windows.Shapes.Rectangle
        {
            Width = ghostW,
            Height = ghostH,
            RadiusX = 8,
            RadiusY = 8,
            Fill = new SolidColorBrush(Color.FromArgb(0x90, 0x4C, 0xAF, 0x50)),
            Stroke = new SolidColorBrush(Color.FromRgb(0x4C, 0xAF, 0x50)),
            StrokeThickness = 1.5,
            RenderTransform = new RotateTransform(_placementRotation, ghostW / 2, ghostH / 2),
        };
        Canvas.SetLeft(ghost, ghostX - ghostW / 2);
        Canvas.SetTop(ghost, ghostY - ghostH / 2);
        PositioningGhostCanvas.Children.Add(ghost);

        var controlsY = ghostY + ghostH / 2 + 8;
        AddPositioningRotateButton(ghostX - 18, controlsY, clockwise: false);
        AddPositioningRotateButton(ghostX + 4, controlsY, clockwise: true);
        AddPositioningConfirmCancel(ghostX - 18, controlsY + 22);
    }

    private void AddDashedLine(double x1, double y1, double x2, double y2)
    {
        var line = new System.Windows.Shapes.Line
        {
            X1 = x1, Y1 = y1, X2 = x2, Y2 = y2,
            Stroke = new SolidColorBrush(Color.FromRgb(0x3E, 0xA8, 0xE0)),
            StrokeThickness = 1,
            StrokeDashArray = new DoubleCollection { 3, 2 },
        };
        PositioningGhostCanvas.Children.Add(line);
    }

    private void AddPositioningRotateButton(double x, double y, bool clockwise)
    {
        var path = new System.Windows.Shapes.Path
        {
            Data = Geometry.Parse(clockwise ? "M2,10 A8,8 0 1 1 10,18" : "M18,10 A8,8 0 1 0 10,18"),
            Stroke = new SolidColorBrush(Color.FromRgb(0x3E, 0xA8, 0xE0)),
            StrokeThickness = 1.4,
            Cursor = Cursors.Hand,
        };
        Canvas.SetLeft(path, x);
        Canvas.SetTop(path, y);
        path.MouseLeftButtonDown += (_, _) =>
        {
            _placementRotation = (_placementRotation + (clockwise ? 90 : -90)) % 360;
            RenderDetailedPositioning();
        };
        PositioningGhostCanvas.Children.Add(path);
    }

    private void AddPositioningConfirmCancel(double x, double y)
    {
        var confirmPath = new System.Windows.Shapes.Path
        {
            Data = Geometry.Parse("M2,7 L6,11 L14,2"),
            Stroke = new SolidColorBrush(Color.FromRgb(0x4C, 0xAF, 0x50)),
            StrokeThickness = 2,
            StrokeStartLineCap = PenLineCap.Round,
            StrokeEndLineCap = PenLineCap.Round,
            StrokeLineJoin = PenLineJoin.Round,
            Cursor = Cursors.Hand,
        };
        Canvas.SetLeft(confirmPath, x);
        Canvas.SetTop(confirmPath, y);
        confirmPath.MouseLeftButtonDown += PositioningConfirm_Click;
        PositioningGhostCanvas.Children.Add(confirmPath);

        var cancelPath = new System.Windows.Shapes.Path
        {
            Data = Geometry.Parse("M2,2 L14,14 M14,2 L2,14"),
            Stroke = new SolidColorBrush(Color.FromRgb(0xE8, 0x50, 0x3A)),
            StrokeThickness = 2,
            StrokeStartLineCap = PenLineCap.Round,
            StrokeEndLineCap = PenLineCap.Round,
            Cursor = Cursors.Hand,
        };
        Canvas.SetLeft(cancelPath, x + 22);
        Canvas.SetTop(cancelPath, y);
        cancelPath.MouseLeftButtonDown += (_, _) => ExitHardwarePlacementMode();
        PositioningGhostCanvas.Children.Add(cancelPath);
    }

    // The detailed positioning screen's own confirm - this is the actual final commit that appends the
    // hardware to the BOM (the mini toolbar's earlier check only advanced to this screen) and records
    // where it was placed, so RenderPlacedHardware can keep drawing it on the face going forward.
    private void PositioningConfirm_Click(object sender, MouseButtonEventArgs e)
    {
        if (_pendingHardware == null)
        {
            return;
        }

        var bomRow = new BillOfMaterialsRow
        {
            RowNumber = _billOfMaterialsRows.Count + 1,
            PartNumber = _pendingHardware.Sku,
            Description = _pendingHardware.Description,
            Quantity = "1",
            Unit = "Piece",
            Price = "-",
            LabourCost = "-",
            TotalPrice = "-",
            PreviewImagePath = _pendingHardware.ImagePath ?? "",
        };
        _billOfMaterialsRows.Add(bomRow);

        _placedHardwareItems.Add(new PlacedHardwareItem
        {
            View = _viewportView,
            SwatchStyle = _pendingHardware.SwatchStyle,
            Horizontal = _placementHorizontal,
            Vertical = _placementVertical,
            Rotation = _placementRotation,
            BomRow = bomRow,
        });

        ExitHardwarePlacementMode();
    }

    // Where a confirmed hardware item ended up: which face it was placed on, its resolved
    // horizontal/vertical preset (so it stays put if the face is later re-rendered at a different
    // scale), and its rotation, plus a direct reference to its own BOM row so Replace can update both
    // together. Kept simple/in-memory only - matches this clone's general approach of not persisting
    // project state beyond the running session. Mutable (not a record) because Replace changes an
    // existing entry's SwatchStyle in place rather than creating a new one.
    private class PlacedHardwareItem
    {
        public ViewportView View { get; set; }
        public string SwatchStyle { get; set; } = "";
        public (EdgeAnchor Edge, double DistanceMm) Horizontal { get; set; }
        public (EdgeAnchor Edge, double DistanceMm) Vertical { get; set; }
        public double Rotation { get; set; }
        public BillOfMaterialsRow BomRow { get; set; } = null!;
    }

    private readonly System.Collections.Generic.List<PlacedHardwareItem> _placedHardwareItems = new();

    // Resolves a horizontal/vertical preset to an actual pixel position along one axis - shared by
    // RenderPlacedHardware, RenderDetailedPositioning's ghost, and the Replace flow's selection.
    private static double ResolveAxisPosition((EdgeAnchor Edge, double DistanceMm) preset, double startPx, double endPx, double scale) =>
        preset.Edge switch
        {
            EdgeAnchor.Start => startPx + preset.DistanceMm * scale,
            EdgeAnchor.End => endPx - preset.DistanceMm * scale,
            _ => (startPx + endPx) / 2,
        };

    // Draws a small simple icon (see BuildHardwareIcon) for every previously confirmed hardware item
    // whose recorded face matches whatever RenderOrthoView just drew, at its resolved position. Each
    // icon is always clickable, but the click only does anything while Replace mode is active (see
    // PlacedHardware_Click) - the currently selected one (if any) gets a blue highlight behind it.
    private void RenderPlacedHardware()
    {
        for (var i = 0; i < _placedHardwareItems.Count; i++)
        {
            var item = _placedHardwareItems[i];
            if (item.View != _viewportView)
            {
                continue;
            }

            var (left, top, right, bottom, _, _, scale) = GetOrthoRect(item.View);
            var x = ResolveAxisPosition(item.Horizontal, left, right, scale);
            var y = ResolveAxisPosition(item.Vertical, top, bottom, scale);

            if (i == _selectedReplaceIndex)
            {
                var highlight = new System.Windows.Shapes.Rectangle
                {
                    Width = 40,
                    Height = 40,
                    RadiusX = 6,
                    RadiusY = 6,
                    Fill = new SolidColorBrush(Color.FromArgb(0x50, 0x3E, 0xA8, 0xE0)),
                    Stroke = new SolidColorBrush(Color.FromRgb(0x3E, 0xA8, 0xE0)),
                    StrokeThickness = 1.5,
                };
                Canvas.SetLeft(highlight, x - 20);
                Canvas.SetTop(highlight, y - 20);
                DesignViewportCanvas.Children.Add(highlight);
            }

            var icon = BuildHardwareIcon(item.SwatchStyle);
            icon.RenderTransform = new RotateTransform(item.Rotation, 16, 16);
            icon.Cursor = Cursors.Hand;
            Canvas.SetLeft(icon, x - 16);
            Canvas.SetTop(icon, y - 16);
            var index = i;
            icon.MouseLeftButtonDown += (_, _) => PlacedHardware_Click(index);
            DesignViewportCanvas.Children.Add(icon);
        }
    }

    private bool _isReplaceSelectionActive;
    private int? _selectedReplaceIndex;

    private void Replace_Click(object sender, RoutedEventArgs e)
    {
        _isReplaceSelectionActive = true;
        _selectedReplaceIndex = null;
        ReplaceSelectToolbar.Visibility = Visibility.Visible;
        UpdateReplaceConfirmState();
        RenderViewport();
    }

    private void PlacedHardware_Click(int index)
    {
        if (!_isReplaceSelectionActive)
        {
            return;
        }

        _selectedReplaceIndex = index;
        RenderViewport();
        UpdateReplaceConfirmState();
    }

    private void UpdateReplaceConfirmState()
    {
        var enabled = _selectedReplaceIndex.HasValue;
        ReplaceConfirmButton.IsEnabled = enabled;
        ReplaceConfirmCheckPath.Opacity = enabled ? 1.0 : 0.4;
    }

    // Opens the same hardware library used by Place, retitled "Replace Library" to match the reference -
    // whatever is picked there replaces the originally selected item's SwatchStyle/SKU/description/photo
    // in place (same position, rotation, and BOM row - just different hardware).
    private void ReplaceConfirm_Click(object sender, RoutedEventArgs e)
    {
        if (!_selectedReplaceIndex.HasValue)
        {
            return;
        }

        var dialog = new ReplaceLibrary { Owner = this };
        if (dialog.ShowDialog() == true && dialog.SelectedHardware != null)
        {
            var item = _placedHardwareItems[_selectedReplaceIndex.Value];
            var newHardware = dialog.SelectedHardware;
            item.SwatchStyle = newHardware.SwatchStyle;
            item.BomRow.PartNumber = newHardware.Sku;
            item.BomRow.Description = newHardware.Description;
            item.BomRow.PreviewImagePath = newHardware.ImagePath ?? "";
        }

        ExitReplaceSelectionMode();
    }

    private void ReplaceCancel_Click(object sender, RoutedEventArgs e)
    {
        ExitReplaceSelectionMode();
    }

    private void ExitReplaceSelectionMode()
    {
        _isReplaceSelectionActive = false;
        _selectedReplaceIndex = null;
        ReplaceSelectToolbar.Visibility = Visibility.Collapsed;
        RenderViewport();
    }

    // A small flat-vector glyph per hardware SwatchStyle (matching the reference database's own
    // category, e.g. HardwareLibraryData.cs's "Castor"/"Handle"/"Latch"/etc.) - not a real product photo,
    // just enough of a shape to tell placed items apart at a glance. Drawn in a 32x32 local box centered
    // on (16,16) so callers can position/rotate it as one unit.
    private static FrameworkElement BuildHardwareIcon(string swatchStyle)
    {
        var host = new Canvas { Width = 32, Height = 32 };
        var fill = new SolidColorBrush(Color.FromRgb(0xDC, 0xDC, 0xDC));
        var stroke = new SolidColorBrush(Color.FromRgb(0x1C, 0x1F, 0x24));

        void AddGeometry(Geometry geometry)
        {
            host.Children.Add(new System.Windows.Shapes.Path { Data = geometry, Fill = fill, Stroke = stroke, StrokeThickness = 1.2 });
        }

        switch (swatchStyle)
        {
            case "Handle":
                AddGeometry(new RectangleGeometry(new Rect(3, 10, 26, 12), 5, 5));
                break;
            case "Latch":
                AddGeometry(new RectangleGeometry(new Rect(6, 9, 20, 14)));
                AddGeometry(new RectangleGeometry(new Rect(22, 13, 8, 6)));
                break;
            case "Hinge":
                AddGeometry(new RectangleGeometry(new Rect(2, 13, 28, 6)));
                AddGeometry(new EllipseGeometry(new Point(2, 16), 4, 4));
                AddGeometry(new EllipseGeometry(new Point(30, 16), 4, 4));
                break;
            case "Corner":
                AddGeometry(Geometry.Parse("M6,6 L26,6 L26,26 L20,26 L20,12 L6,12 Z"));
                break;
            case "Castor":
                AddGeometry(new RectangleGeometry(new Rect(12, 4, 8, 10)));
                AddGeometry(new EllipseGeometry(new Point(16, 22), 7, 7));
                break;
            case "Feet":
                AddGeometry(Geometry.Parse("M8,11 L24,11 L22,22 L10,22 Z"));
                break;
            case "Fixing":
                AddGeometry(new EllipseGeometry(new Point(16, 16), 6, 6));
                host.Children.Add(new System.Windows.Shapes.Line { X1 = 11, Y1 = 16, X2 = 21, Y2 = 16, Stroke = stroke, StrokeThickness = 1.2 });
                break;
            case "Dish":
                AddGeometry(new EllipseGeometry(new Point(16, 16), 10, 6));
                break;
            case "Badge":
                AddGeometry(new RectangleGeometry(new Rect(5, 9, 22, 14), 3, 3));
                break;
            default:
                AddGeometry(new EllipseGeometry(new Point(16, 16), 6, 6));
                break;
        }

        return host;
    }

    private void ExitHardwarePlacementMode()
    {
        _pendingHardware = null;
        _selectedPlacementIndex = null;
        PlacementMarkersCanvas.Children.Clear();
        PlacementMarkersCanvas.Visibility = Visibility.Collapsed;
        PlacementConfirmToolbar.Visibility = Visibility.Collapsed;

        PositioningHorizontalPresets.Children.Clear();
        PositioningHorizontalPresets.Visibility = Visibility.Collapsed;
        PositioningVerticalPresets.Children.Clear();
        PositioningVerticalPanel.Visibility = Visibility.Collapsed;
        PositioningGhostCanvas.Children.Clear();
        PositioningGhostCanvas.Visibility = Visibility.Collapsed;
    }

    private void InternalDesign_Click(object sender, RoutedEventArgs e)
    {
        DesignTab.Visibility = Visibility.Collapsed;
        InternalsTab.Visibility = Visibility.Visible;
        InternalsTab.IsChecked = true;

        DesignRibbonContent.Visibility = Visibility.Collapsed;
        InternalsRibbonContent.Visibility = Visibility.Visible;

        DesignViewportCanvas.Visibility = Visibility.Collapsed;
        InternalsViewportOverlay.Visibility = Visibility.Visible;
        RightViewLabel.Visibility = Visibility.Visible;
        RenderInternalsViewport();
    }

    // Paints InternalsViewportOverlay for whatever _viewportView the shared nav cube currently points at
    // (same 6-face navigation as DesignViewportCanvas - see RenderViewport, which calls this too so both
    // stay in sync regardless of which one is actually visible). Styled differently from
    // DesignViewportCanvas to match the reference: semi-transparent faces and a plain silver seam line,
    // no corner caps/frame. Dimension callouts only make sense for the Iso view.
    private void RenderInternalsViewport()
    {
        InternalsCaseCanvas.Children.Clear();

        var baseColor = (_selectedPanel?.SwatchColor as SolidColorBrush)?.Color ?? Color.FromRgb(0x6B, 0x6E, 0x74);
        if ((_traysModeActive && _traysStep >= 2) || (_drawersModeActive && _drawersStep >= 2))
        {
            // Both reference surfaces picked - tint the whole case green as a "boundary confirmed"
            // signal, matching the reference. No distinct floor/edge highlighting yet (see
            // TraysStepPanel's XAML comment - flat 2D surface picking only, revisited later).
            baseColor = Color.FromRgb(0x3C, 0x8C, 0x40);
        }

        InternalsDimensionCallouts.Visibility = _viewportView == ViewportView.Iso ? Visibility.Visible : Visibility.Collapsed;

        if (_viewportView == ViewportView.Iso)
        {
            RenderInternalsIso(baseColor);
        }
        else
        {
            RenderInternalsOrtho(baseColor);
        }
    }

    private const double InternalsTransparency = 0.3;

    private void RenderInternalsIso(Color baseColor)
    {
        AddInternalsFilledPath("M9.9,65.1 L106,9.6 L351.7,151.4 L255.6,206.9 Z", ShadeColor(baseColor, 1.25));
        AddInternalsFilledPath("M9.9,65.1 L9.9,220.5 L255.6,362.4 L255.6,206.9 Z", ShadeColor(baseColor, 0.55));
        AddInternalsFilledPath("M351.7,151.4 L351.7,306.9 L255.6,362.4 L255.6,206.9 Z", ShadeColor(baseColor, 0.85));

        // silver seam line, matching DesignViewportCanvas's own lid/base trim styling exactly.
        InternalsCaseCanvas.Children.Add(new System.Windows.Shapes.Path
        {
            Data = Geometry.Parse("M9.9,143.8 L255.6,285.7 L351.7,230.2"),
            Stroke = MetallicTrimBrush(),
            StrokeThickness = 4,
        });
    }

    private void RenderInternalsOrtho(Color baseColor)
    {
        var (left, top, right, bottom, seamY, isSideView, _) = GetOrthoRect(_viewportView);

        AddInternalsFilledPath(RectPath(left, top, right, bottom), ShadeColor(baseColor, 0.85));

        if (isSideView)
        {
            InternalsCaseCanvas.Children.Add(new System.Windows.Shapes.Path
            {
                Data = Geometry.Parse(LinePath(left, seamY, right, seamY)),
                Stroke = MetallicTrimBrush(),
                StrokeThickness = 4,
            });
        }
    }

    private void AddInternalsFilledPath(string data, Color color)
    {
        // Faces are drawn at low opacity WITH a crisp edge stroke - fill alone at low opacity blends
        // into the page background and just reads as "a duller solid box" rather than "see-through",
        // since both are similar muted grays. The stroke keeps the case's silhouette legible while the
        // faint fill signals the walls can be seen through to select internal components.
        var path = new System.Windows.Shapes.Path
        {
            Data = Geometry.Parse(data),
            Fill = new SolidColorBrush(color) { Opacity = InternalsTransparency },
            Stroke = new SolidColorBrush(ShadeColor(color, 0.6)) { Opacity = 0.7 },
            StrokeThickness = 1.5,
        };

        // Trays/Drawers mode: while a selection step is still pending, each drawn face doubles as a
        // clickable surface (flat 2D surface picking rather than true 3D face detection - see
        // TraysStepPanel's XAML comment). Once both steps are done the faces stop reacting to clicks.
        // Only one of the two modes is ever active at once (see Trays_Click/Drawers_Click).
        if (_traysModeActive && _traysStep < 2)
        {
            path.Cursor = System.Windows.Input.Cursors.Hand;
            path.MouseLeftButtonDown += TraysSurface_Click;
        }
        else if (_drawersModeActive && _drawersStep < 2)
        {
            path.Cursor = System.Windows.Input.Cursors.Hand;
            path.MouseLeftButtonDown += DrawersSurface_Click;
        }

        InternalsCaseCanvas.Children.Add(path);
    }

    private void Trays_Click(object sender, RoutedEventArgs e)
    {
        ExitDrawersMode();
        _traysModeActive = true;
        _traysStep = 0;
        TraysStepPanel.Visibility = Visibility.Visible;
        UpdateTraysStepVisuals();
        RenderInternalsViewport();
    }

    private void TraysSurface_Click(object sender, MouseButtonEventArgs e)
    {
        if (!_traysModeActive || _traysStep >= 2)
        {
            return;
        }

        _traysStep++;
        UpdateTraysStepVisuals();
        RenderInternalsViewport();
    }

    // Only the currently-active step is highlighted dark; steps not yet reached and steps already
    // completed share the same neutral gray look (matching the reference - there's no visual distinction
    // between "not yet reached" and "done" beyond the active step moving past them).
    private void UpdateTraysStepVisuals()
    {
        var activeBackground = new SolidColorBrush(Color.FromRgb(0x1C, 0x2B, 0x3A));
        var neutralBackground = new SolidColorBrush(Color.FromRgb(0xD0, 0xD0, 0xD0));
        var neutralForeground = new SolidColorBrush(Color.FromRgb(0x5A, 0x5A, 0x5A));

        TraysBackStepButton.Background = _traysStep == 0 ? activeBackground : neutralBackground;
        TraysBackStepButton.Foreground = _traysStep == 0 ? Brushes.White : neutralForeground;

        TraysBottomStepButton.Background = _traysStep == 1 ? activeBackground : neutralBackground;
        TraysBottomStepButton.Foreground = _traysStep == 1 ? Brushes.White : neutralForeground;

        var trimActive = _traysStep >= 2;
        TraysTrimRow.Background = trimActive ? activeBackground : neutralBackground;
        TraysTrimLabel.Foreground = trimActive ? Brushes.White : neutralForeground;
        TraysTrimOkLabel.Foreground = trimActive ? Brushes.White : new SolidColorBrush(Color.FromRgb(0x9A, 0x9A, 0x9A));

        TraysConfirmToolbar.Visibility = trimActive ? Visibility.Visible : Visibility.Collapsed;
    }

    private void TraysConfirm_Click(object sender, RoutedEventArgs e)
    {
        ExitTraysMode();
        new TrayMaterials { Owner = this }.ShowDialog();
    }

    private void TraysCancel_Click(object sender, RoutedEventArgs e)
    {
        ExitTraysMode();
    }

    private void ExitTraysMode()
    {
        _traysModeActive = false;
        _traysStep = 0;
        TraysStepPanel.Visibility = Visibility.Collapsed;
        RenderInternalsViewport();
    }

    private void Drawers_Click(object sender, RoutedEventArgs e)
    {
        ExitTraysMode();
        _drawersModeActive = true;
        _drawersStep = 0;
        DrawersStepPanel.Visibility = Visibility.Visible;
        UpdateDrawersStepVisuals();
        RenderInternalsViewport();
    }

    private void DrawersSurface_Click(object sender, MouseButtonEventArgs e)
    {
        if (!_drawersModeActive || _drawersStep >= 2)
        {
            return;
        }

        _drawersStep++;
        UpdateDrawersStepVisuals();
        RenderInternalsViewport();
    }

    private void UpdateDrawersStepVisuals()
    {
        var activeBackground = new SolidColorBrush(Color.FromRgb(0x1C, 0x2B, 0x3A));
        var neutralBackground = new SolidColorBrush(Color.FromRgb(0xD0, 0xD0, 0xD0));
        var neutralForeground = new SolidColorBrush(Color.FromRgb(0x5A, 0x5A, 0x5A));

        DrawersBackStepButton.Background = _drawersStep == 0 ? activeBackground : neutralBackground;
        DrawersBackStepButton.Foreground = _drawersStep == 0 ? Brushes.White : neutralForeground;

        DrawersBottomStepButton.Background = _drawersStep == 1 ? activeBackground : neutralBackground;
        DrawersBottomStepButton.Foreground = _drawersStep == 1 ? Brushes.White : neutralForeground;

        var trimActive = _drawersStep >= 2;
        DrawersTrimRow.Background = trimActive ? activeBackground : neutralBackground;
        DrawersTrimLabel.Foreground = trimActive ? Brushes.White : neutralForeground;
        DrawersTrimOkLabel.Foreground = trimActive ? Brushes.White : new SolidColorBrush(Color.FromRgb(0x9A, 0x9A, 0x9A));

        DrawersConfirmToolbar.Visibility = trimActive ? Visibility.Visible : Visibility.Collapsed;
    }

    private void DrawersConfirm_Click(object sender, RoutedEventArgs e)
    {
        ExitDrawersMode();
        new AddDrawer { Owner = this }.ShowDialog();
    }

    private void DrawersCancel_Click(object sender, RoutedEventArgs e)
    {
        ExitDrawersMode();
    }

    private void ExitDrawersMode()
    {
        _drawersModeActive = false;
        _drawersStep = 0;
        DrawersStepPanel.Visibility = Visibility.Collapsed;
        RenderInternalsViewport();
    }

    private void FinishInternals_Click(object sender, RoutedEventArgs e)
    {
        InternalsTab.Visibility = Visibility.Collapsed;
        DesignTab.Visibility = Visibility.Visible;
        DesignTab.IsChecked = true;

        InternalsRibbonContent.Visibility = Visibility.Collapsed;
        DesignRibbonContent.Visibility = Visibility.Visible;

        InternalsViewportOverlay.Visibility = Visibility.Collapsed;
        RightViewLabel.Visibility = Visibility.Collapsed;
        DesignViewportCanvas.Visibility = Visibility.Visible;
    }

    private void FoamCutList_Click(object sender, RoutedEventArgs e)
    {
        new FoamCutList { Owner = this }.ShowDialog();
    }

    private void Foam_Click(object sender, RoutedEventArgs e)
    {
        new SelectFoam { Owner = this }.ShowDialog();
    }

    private void ChangeDimensions_Click(object sender, RoutedEventArgs e)
    {
        new ChangeDimensions { Owner = this }.ShowDialog();
    }

    private void RackStrip_Click(object sender, RoutedEventArgs e)
    {
        new SelectRackStrip { Owner = this }.ShowDialog();
    }

    private void BillOfMaterials_Click(object sender, RoutedEventArgs e)
    {
        new BillOfMaterials(_billOfMaterialsRows) { Owner = this }.ShowDialog();
    }

    private void PanelCutList_Click(object sender, RoutedEventArgs e)
    {
        new PanelCutList(_selectedPanel) { Owner = this }.ShowDialog();
    }

    private void ExtrusionCutList_Click(object sender, RoutedEventArgs e)
    {
        new ExtrusionCutList(_selectedLidExtrusion, _selectedAngleExtrusion) { Owner = this }.ShowDialog();
    }

    private void StubRibbon_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Content: string label })
        {
            MessageBox.Show($"{label} clicked");
        }
    }

    private void ModelPanelClose_Click(object sender, RoutedEventArgs e)
    {
        ModelPanelColumn.Width = new GridLength(0);
    }

    private void InternalToggle_Click(object sender, RoutedEventArgs e)
    {
        e.Handled = true;
        ToggleTreeNode(InternalToggleIcon, InternalChildren);
    }

    private void ExternalWithToggle_Click(object sender, RoutedEventArgs e)
    {
        e.Handled = true;
        ToggleTreeNode(ExternalWithToggleIcon, ExternalWithChildren);
    }

    private void ExternalWithoutToggle_Click(object sender, RoutedEventArgs e)
    {
        e.Handled = true;
        ToggleTreeNode(ExternalWithoutToggleIcon, ExternalWithoutChildren);
    }

    private void PanelsToggle_Click(object sender, RoutedEventArgs e)
    {
        e.Handled = true;
        ToggleTreeNode(PanelsToggleIcon, PanelsChildren);
    }

    private static void ToggleTreeNode(System.Windows.Shapes.Path toggleIcon, StackPanel childPanel)
    {
        if (childPanel.Visibility == Visibility.Visible)
        {
            childPanel.Visibility = Visibility.Collapsed;
            toggleIcon.Data = Geometry.Parse("M1.5,4.5 L7.5,4.5 M4.5,1.5 L4.5,7.5");
        }
        else
        {
            childPanel.Visibility = Visibility.Visible;
            toggleIcon.Data = Geometry.Parse("M1.5,4.5 L7.5,4.5");
        }
    }

    private int _designTimeMinutes = 30;

    private void DesignTimeRow_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount != 2)
        {
            return;
        }

        var dialog = new ChangeDesignTime(_designTimeMinutes) { Owner = this };
        if (dialog.ShowDialog() == true)
        {
            _designTimeMinutes = dialog.DesignTimeMinutes;
            DesignTimeText.Text = $"Design Time: {_designTimeMinutes} mins";
        }
    }

    private void PanelTypeRow_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount != 2)
        {
            return;
        }

        new ChangePanelType { Owner = this }.ShowDialog();
    }

    // Whole-row selection for the Model tree: clicking a row highlights it and clears every other
    // row's highlight, matching the reference's "Design Time: 30 mins" selected-row look. Nested toggle
    // buttons mark their own Click e.Handled = true so this doesn't also fire when a toggle is clicked.
    private void TreeRow_Click(object sender, RoutedEventArgs e)
    {
        foreach (var button in FindVisualChildren<Button>(TreeRootPanel))
        {
            button.ClearValue(BackgroundProperty);
        }
        ((Button)sender).Background = new SolidColorBrush(Color.FromRgb(0x2A, 0x5D, 0x8A));
    }

    private static System.Collections.Generic.IEnumerable<T> FindVisualChildren<T>(DependencyObject parent) where T : DependencyObject
    {
        var count = VisualTreeHelper.GetChildrenCount(parent);
        for (var i = 0; i < count; i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T typedChild)
            {
                yield return typedChild;
            }
            foreach (var descendant in FindVisualChildren<T>(child))
            {
                yield return descendant;
            }
        }
    }
}
