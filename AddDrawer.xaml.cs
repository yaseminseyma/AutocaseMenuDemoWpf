using System;
using System.Windows;
using System.Windows.Input;

namespace AutocaseMenuDemoWpf;

// Opened from Drawers placement mode's confirm button (see DrawersConfirm_Click in
// ProjectWorkspace.xaml.cs). Chrome copied verbatim from the other dialogs in this project.
public partial class AddDrawer : Window
{
    private PanelRow? _sidePanelsMaterial;
    private PanelRow? _bottomPanelMaterial;
    private DrawerSlideRow? _runner;

    public AddDrawer()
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

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    // "Side Panels Material"/"Bottom Panel Material" both reuse the same Panel catalog (SelectPanel.xaml,
    // titled "Panel") that the rest of the app already uses for panel materials elsewhere (e.g.
    // MaterialsDialog.xaml's Panels/Lid/Base tiles) - just wired to two independent slots here.
    private void SidePanelsMaterialButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SelectPanel { Owner = this };
        if (dialog.ShowDialog() == true && dialog.SelectedPanel != null)
        {
            _sidePanelsMaterial = dialog.SelectedPanel;
            SidePanelsMaterialButton.Content = dialog.SelectedPanel.Finish;
        }
    }

    private void BottomPanelMaterialButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SelectPanel { Owner = this };
        if (dialog.ShowDialog() == true && dialog.SelectedPanel != null)
        {
            _bottomPanelMaterial = dialog.SelectedPanel;
            BottomPanelMaterialButton.Content = dialog.SelectedPanel.Finish;
        }
    }

    private void RunnerButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new DrawerSlides { Owner = this };
        if (dialog.ShowDialog() == true && dialog.SelectedDrawerSlide != null)
        {
            _runner = dialog.SelectedDrawerSlide;
            RunnerButton.Content = dialog.SelectedDrawerSlide.Sku;
        }
    }
}
