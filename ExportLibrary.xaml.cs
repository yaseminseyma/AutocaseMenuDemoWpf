using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace AutocaseMenuDemoWpf;

public partial class ExportLibrary : Window
{
    private static readonly Geometry CollapsedGlyph = Geometry.Parse("M1,4 L7,4 M4,1 L4,7");
    private static readonly Geometry ExpandedGlyph = Geometry.Parse("M1,4 L7,4");

    public ExportLibrary()
    {
        InitializeComponent();
        NativeMethods.ApplyRoundedCorners(this);
        NativeMethods.FixMaximizedBounds(this);
    }

    private static void ToggleTreeNode(FrameworkElement childrenPanel, Path expandIcon)
    {
        bool willExpand = childrenPanel.Visibility != Visibility.Visible;
        childrenPanel.Visibility = willExpand ? Visibility.Visible : Visibility.Collapsed;
        expandIcon.Data = willExpand ? ExpandedGlyph : CollapsedGlyph;
    }

    private void LibraryExpand_Click(object sender, RoutedEventArgs e)
    {
        ToggleTreeNode(LibraryChildren, LibraryExpandIcon);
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
        Close();
    }

    private void Export_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
