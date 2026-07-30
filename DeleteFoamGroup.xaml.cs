using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace AutocaseMenuDemoWpf;

public class FoamGroup
{
    public string Name { get; set; } = "";
    public bool IsChecked { get; set; }
}

// Opened from SelectFoam's "View Group:" combobox when "Delete Foam Group" is picked. Same
// self-contained, non-persisting pattern as DeleteHardwareGroup/DeletePanelGroup/DeleteAngleGroup - none
// of those Create dialogs save a group anywhere, so this list is honestly empty rather than showing
// invented placeholder group names.
public partial class DeleteFoamGroup : Window
{
    private readonly List<FoamGroup> _groups;

    public DeleteFoamGroup()
    {
        InitializeComponent();
        NativeMethods.ApplyRoundedCorners(this);
        NativeMethods.FixMaximizedBounds(this);

        _groups = new List<FoamGroup>();
        FoamGroupDataGrid.ItemsSource = _groups;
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

    private void RowCheckBox_Changed(object sender, RoutedEventArgs e)
    {
        DeleteButton.IsEnabled = _groups.Any(g => g.IsChecked);
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }
}
