using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AutocaseMenuDemoWpf;

public partial class ChangePanelType : Window
{
    private readonly HashSet<Button> _selectedTiles = new();
    private Button[] Tiles => new[]
    {
        // BaseExtrusionTile is not included: it's linked to LidExtrusionTile (see the chain-link
        // indicator between them) and has no independent selection of its own - it just mirrors
        // whatever Lid Extrusion has selected, so Lid Extrusion's own entry already covers that slot.
        PanelsTile, LidExtrusionTile, AngleExtrusionTile
    };

    public ChangePanelType()
    {
        InitializeComponent();
        NativeMethods.ApplyRoundedCorners(this);
        NativeMethods.FixMaximizedBounds(this);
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

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private void PanelsTile_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SelectPanel { Owner = this };
        if (dialog.ShowDialog() == true && dialog.SelectedPanel != null)
        {
            _selectedTiles.Add(PanelsTile);
            ShowSelectedPanel(dialog.SelectedPanel);
        }

        UpdateContinueState();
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

        UpdateContinueState();
    }

    private void LidExtrusionTile_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SelectExtrusion("Hybrid Extrusion", "Tongue & Groove Extrusion") { Owner = this };
        if (dialog.ShowDialog() == true && dialog.SelectedExtrusion != null)
        {
            _selectedTiles.Add(LidExtrusionTile);
            ShowSelectedLidExtrusion(dialog.SelectedExtrusion);
        }

        UpdateContinueState();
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

        UpdateContinueState();
    }

    private void AngleExtrusionTile_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SelectExtrusion("Double Angle Extrusion", "Single Angle Extrusion") { Owner = this };
        if (dialog.ShowDialog() == true && dialog.SelectedExtrusion != null)
        {
            _selectedTiles.Add(AngleExtrusionTile);
            ShowSelectedAngleExtrusion(dialog.SelectedExtrusion);
        }

        UpdateContinueState();
    }

    private void ShowSelectedAngleExtrusion(ExtrusionRow extrusion)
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

        UpdateContinueState();
    }

    private void UpdateContinueState()
    {
        ContinueButton.IsEnabled = _selectedTiles.Count == Tiles.Length;
    }

    private void Continue_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }
}
