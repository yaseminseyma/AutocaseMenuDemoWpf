using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AutocaseMenuDemoWpf;

public partial class MaterialsDialog : Window
{
    private readonly HashSet<Button> _selectedTiles = new();

    // Continue only requires these three - Lid Braces/Lid Corners can be left unselected.
    private Button[] RequiredTiles => new[] { PanelsTile, AngleExtrusionTile, LidExtrusionTile };

    // Exposed so ProjectWorkspace can build this specific project's own Bill of Materials from whatever
    // was actually picked here, instead of a fixed demo snapshot - every project is created with
    // different materials.
    public PanelRow? SelectedPanel { get; private set; }
    public ExtrusionRow? SelectedLidExtrusion { get; private set; }
    public ExtrusionRow? SelectedAngleExtrusion { get; private set; }

    public MaterialsDialog()
    {
        InitializeComponent();
        NativeMethods.ApplyRoundedCorners(this);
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

    private void PanelsTile_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SelectPanel { Owner = this };
        if (dialog.ShowDialog() == true && dialog.SelectedPanel != null)
        {
            _selectedTiles.Add(PanelsTile);
            SelectedPanel = dialog.SelectedPanel;
            ShowSelectedPanel(dialog.SelectedPanel);
        }

        UpdateMaterialsContinueState();
    }

    private void ShowSelectedPanel(PanelRow panel)
    {
        PanelsPlusIcon.Visibility = Visibility.Collapsed;
        PanelsSwatchHost.Visibility = Visibility.Visible;
        PanelsRemoveButton.Visibility = Visibility.Visible;
        PanelsCaptionText.Text = panel.Sku;

        PanelsSolidSwatch.Visibility = Visibility.Collapsed;
        PanelsPlankSwatch.Visibility = Visibility.Collapsed;
        PanelsWoodEdgeSwatch.Visibility = Visibility.Collapsed;

        switch (panel.SwatchStyle)
        {
            case "Plank":
                PanelsPlankSwatch.Visibility = Visibility.Visible;
                PanelsPlankFace.Fill = panel.SwatchColor;
                PanelsPlankSideA.Fill = panel.SwatchSecondaryColor;
                PanelsPlankSideB.Fill = panel.SwatchSecondaryColor;
                break;
            case "WoodEdge":
                PanelsWoodEdgeSwatch.Visibility = Visibility.Visible;
                PanelsWoodFace.Fill = panel.SwatchColor;
                PanelsWoodEdgeA.Fill = panel.SwatchEdgeColorA;
                PanelsWoodEdgeB.Fill = panel.SwatchEdgeColorB;
                break;
            default:
                PanelsSolidSwatch.Visibility = Visibility.Visible;
                PanelsSolidSwatch.Background = panel.SwatchColor;
                break;
        }
    }

    private void PanelsRemove_Click(object sender, RoutedEventArgs e)
    {
        _selectedTiles.Remove(PanelsTile);

        PanelsPlusIcon.Visibility = Visibility.Visible;
        PanelsSwatchHost.Visibility = Visibility.Collapsed;
        PanelsRemoveButton.Visibility = Visibility.Collapsed;
        PanelsCaptionText.Text = "Select";
        SelectedPanel = null;

        UpdateMaterialsContinueState();
    }

    private void AngleExtrusionTile_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SelectExtrusion("Double Angle Extrusion", "Single Angle Extrusion") { Owner = this };
        if (dialog.ShowDialog() == true && dialog.SelectedExtrusion != null)
        {
            _selectedTiles.Add(AngleExtrusionTile);
            SelectedAngleExtrusion = dialog.SelectedExtrusion;
            ShowSelectedExtrusion(dialog.SelectedExtrusion);
        }

        UpdateMaterialsContinueState();
    }

    private void ShowSelectedExtrusion(ExtrusionRow extrusion)
    {
        AngleExtrusionPlusIcon.Visibility = Visibility.Collapsed;
        AngleExtrusionSwatchHost.Visibility = Visibility.Visible;
        AngleExtrusionRemoveButton.Visibility = Visibility.Visible;
        AngleExtrusionCaptionText.Text = extrusion.Sku;

        AngleExtrusionAngleSwatch.Visibility = Visibility.Collapsed;
        AngleExtrusionCasemakerSwatch.Visibility = Visibility.Collapsed;
        AngleExtrusionSingleAngleSwatch.Visibility = Visibility.Collapsed;

        switch (extrusion.SwatchStyle)
        {
            case "Casemaker":
                AngleExtrusionCasemakerSwatch.Visibility = Visibility.Visible;
                break;
            case "SingleAngle":
                AngleExtrusionSingleAngleSwatch.Visibility = Visibility.Visible;
                break;
            default:
                AngleExtrusionAngleSwatch.Visibility = Visibility.Visible;
                break;
        }
    }

    private void AngleExtrusionRemove_Click(object sender, RoutedEventArgs e)
    {
        _selectedTiles.Remove(AngleExtrusionTile);

        AngleExtrusionPlusIcon.Visibility = Visibility.Visible;
        AngleExtrusionSwatchHost.Visibility = Visibility.Collapsed;
        AngleExtrusionRemoveButton.Visibility = Visibility.Collapsed;
        AngleExtrusionCaptionText.Text = "Select";
        SelectedAngleExtrusion = null;

        UpdateMaterialsContinueState();
    }

    private void LidExtrusionTile_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SelectExtrusion("Hybrid Extrusion", "Tongue & Groove Extrusion") { Owner = this };
        if (dialog.ShowDialog() == true && dialog.SelectedExtrusion != null)
        {
            _selectedTiles.Add(LidExtrusionTile);
            SelectedLidExtrusion = dialog.SelectedExtrusion;
            ShowSelectedLidExtrusion(dialog.SelectedExtrusion);
        }

        UpdateMaterialsContinueState();
    }

    private void ShowSelectedLidExtrusion(ExtrusionRow extrusion)
    {
        LidExtrusionPlusIcon.Visibility = Visibility.Collapsed;
        LidExtrusionSwatchHost.Visibility = Visibility.Visible;
        LidExtrusionRemoveButton.Visibility = Visibility.Visible;
        LidExtrusionCaptionText.Text = extrusion.Sku;

        LidExtrusionAngleSwatch.Visibility = Visibility.Collapsed;
        LidExtrusionCasemakerSwatch.Visibility = Visibility.Collapsed;
        LidExtrusionSingleAngleSwatch.Visibility = Visibility.Collapsed;

        switch (extrusion.SwatchStyle)
        {
            case "Casemaker":
                LidExtrusionCasemakerSwatch.Visibility = Visibility.Visible;
                break;
            case "SingleAngle":
                LidExtrusionSingleAngleSwatch.Visibility = Visibility.Visible;
                break;
            default:
                LidExtrusionAngleSwatch.Visibility = Visibility.Visible;
                break;
        }

        // Base Extrusion is linked to Lid Extrusion (chain-link indicator between the two tiles) and
        // mirrors whatever Lid Extrusion has selected.
        BaseExtrusionPlusIcon.Visibility = Visibility.Collapsed;
        BaseExtrusionSwatchHost.Visibility = Visibility.Visible;
        BaseExtrusionCaptionText.Text = extrusion.Sku;

        BaseExtrusionAngleSwatch.Visibility = Visibility.Collapsed;
        BaseExtrusionCasemakerSwatch.Visibility = Visibility.Collapsed;
        BaseExtrusionSingleAngleSwatch.Visibility = Visibility.Collapsed;

        switch (extrusion.SwatchStyle)
        {
            case "Casemaker":
                BaseExtrusionCasemakerSwatch.Visibility = Visibility.Visible;
                break;
            case "SingleAngle":
                BaseExtrusionSingleAngleSwatch.Visibility = Visibility.Visible;
                break;
            default:
                BaseExtrusionAngleSwatch.Visibility = Visibility.Visible;
                break;
        }
    }

    private void LidExtrusionRemove_Click(object sender, RoutedEventArgs e)
    {
        _selectedTiles.Remove(LidExtrusionTile);

        LidExtrusionPlusIcon.Visibility = Visibility.Visible;
        LidExtrusionSwatchHost.Visibility = Visibility.Collapsed;
        LidExtrusionRemoveButton.Visibility = Visibility.Collapsed;
        LidExtrusionCaptionText.Text = "Select";

        BaseExtrusionPlusIcon.Visibility = Visibility.Visible;
        BaseExtrusionSwatchHost.Visibility = Visibility.Collapsed;
        BaseExtrusionCaptionText.Text = "Select";
        SelectedLidExtrusion = null;

        UpdateMaterialsContinueState();
    }

    private void LidBracesTile_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SelectHardware("Brace", "Brace") { Owner = this };
        if (dialog.ShowDialog() == true && dialog.SelectedHardware != null)
        {
            _selectedTiles.Add(LidBracesTile);
            ShowSelectedLidBraces(dialog.SelectedHardware);
        }

        UpdateMaterialsContinueState();
    }

    private void ShowSelectedLidBraces(HardwareLibraryRow hardware)
    {
        LidBracesPlusIcon.Visibility = Visibility.Collapsed;
        LidBracesSwatchHost.Visibility = Visibility.Visible;
        LidBracesRemoveButton.Visibility = Visibility.Visible;
        LidBracesCaptionText.Text = hardware.Sku;

        // Base Braces is linked to Lid Braces (chain-link indicator between the two tiles) and
        // mirrors whatever Lid Braces has selected.
        BaseBracesPlusIcon.Visibility = Visibility.Collapsed;
        BaseBracesSwatchHost.Visibility = Visibility.Visible;
        BaseBracesCaptionText.Text = hardware.Sku;
    }

    private void LidBracesRemove_Click(object sender, RoutedEventArgs e)
    {
        _selectedTiles.Remove(LidBracesTile);

        LidBracesPlusIcon.Visibility = Visibility.Visible;
        LidBracesSwatchHost.Visibility = Visibility.Collapsed;
        LidBracesRemoveButton.Visibility = Visibility.Collapsed;
        LidBracesCaptionText.Text = "Select";

        BaseBracesPlusIcon.Visibility = Visibility.Visible;
        BaseBracesSwatchHost.Visibility = Visibility.Collapsed;
        BaseBracesCaptionText.Text = "Select";

        UpdateMaterialsContinueState();
    }

    private void LidCornersTile_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SelectHardware("Corner", "Castor & Wheel", "Corner") { Owner = this };
        if (dialog.ShowDialog() == true && dialog.SelectedHardware != null)
        {
            _selectedTiles.Add(LidCornersTile);
            ShowSelectedLidCorners(dialog.SelectedHardware);
        }

        UpdateMaterialsContinueState();
    }

    private void ShowSelectedLidCorners(HardwareLibraryRow hardware)
    {
        LidCornersPlusIcon.Visibility = Visibility.Collapsed;
        LidCornersSwatchHost.Visibility = Visibility.Visible;
        LidCornersRemoveButton.Visibility = Visibility.Visible;
        LidCornersCaptionText.Text = hardware.Sku;

        LidCornersBraceSwatch.Visibility = Visibility.Collapsed;
        LidCornersCastorSwatch.Visibility = Visibility.Collapsed;
        LidCornersCornerSwatch.Visibility = Visibility.Collapsed;

        // Base Corners is linked to Lid Corners (chain-link indicator between the two tiles) and
        // mirrors whatever Lid Corners has selected.
        BaseCornersPlusIcon.Visibility = Visibility.Collapsed;
        BaseCornersSwatchHost.Visibility = Visibility.Visible;
        BaseCornersCaptionText.Text = hardware.Sku;

        BaseCornersBraceSwatch.Visibility = Visibility.Collapsed;
        BaseCornersCastorSwatch.Visibility = Visibility.Collapsed;
        BaseCornersCornerSwatch.Visibility = Visibility.Collapsed;

        switch (hardware.SwatchStyle)
        {
            case "Castor":
                LidCornersCastorSwatch.Visibility = Visibility.Visible;
                BaseCornersCastorSwatch.Visibility = Visibility.Visible;
                break;
            case "Corner":
                LidCornersCornerSwatch.Visibility = Visibility.Visible;
                BaseCornersCornerSwatch.Visibility = Visibility.Visible;
                break;
            default:
                LidCornersBraceSwatch.Visibility = Visibility.Visible;
                BaseCornersBraceSwatch.Visibility = Visibility.Visible;
                break;
        }
    }

    private void LidCornersRemove_Click(object sender, RoutedEventArgs e)
    {
        _selectedTiles.Remove(LidCornersTile);

        LidCornersPlusIcon.Visibility = Visibility.Visible;
        LidCornersSwatchHost.Visibility = Visibility.Collapsed;
        LidCornersRemoveButton.Visibility = Visibility.Collapsed;
        LidCornersCaptionText.Text = "Select";

        BaseCornersPlusIcon.Visibility = Visibility.Visible;
        BaseCornersSwatchHost.Visibility = Visibility.Collapsed;
        BaseCornersCaptionText.Text = "Select";

        UpdateMaterialsContinueState();
    }

    private void UpdateMaterialsContinueState()
    {
        // Continue only requires Panels, Angle Extrusion, and Lid Extrusion to be picked - the other
        // tiles (Lid Braces, Lid Corners) can be left as a bare "+ Select".
        MaterialsContinueButton.IsEnabled = Array.TrueForAll(RequiredTiles, _selectedTiles.Contains);
    }

    private void MaterialsCancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private void MaterialsContinue_Click(object sender, RoutedEventArgs e)
    {
        // Materials is the only thing standing between opening the workspace and reaching the 3D
        // viewport, and it must not be dismissible any other way (no close X) - only this handler, once
        // every material is selected, can close it with a positive result.
        DialogResult = true;
        Close();
    }
}
