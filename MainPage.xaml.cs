using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AutocaseMenuDemoWpf;

public partial class MainPage : Window
{
    // guards against a rapid double-click re-entering a ShowDialog() handler before the first click's
    // dialog has actually appeared, which could otherwise open a second overlapping child dialog
    private bool _isNavigating;

    public MainPage()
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
        // this is the Get Started overlay's own close (X): it only dismisses the overlay panel,
        // revealing the empty ribbon shell behind it, not the whole application window
        GetStartedOverlay.Visibility = Visibility.Collapsed;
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

    private void GetStartedTab_Checked(object sender, RoutedEventArgs e)
    {
        ShowRibbonTab(GetStartedRibbonGroups, showOverlay: true);
    }

    private void CustomersTab_Checked(object sender, RoutedEventArgs e)
    {
        // each top tab swaps in its own ribbon icon groups instead of opening a popup; the content
        // area underneath stays empty (no Get Started overlay) for every tab except Get Started itself
        ShowRibbonTab(CustomersRibbonGroups, showOverlay: false);
    }

    private void LibraryTab_Checked(object sender, RoutedEventArgs e)
    {
        ShowRibbonTab(LibraryRibbonGroups, showOverlay: false);
    }

    private void NestingTab_Checked(object sender, RoutedEventArgs e)
    {
        ShowRibbonTab(NestingRibbonGroups, showOverlay: false);
    }

    private void ShowRibbonTab(StackPanel active, bool showOverlay)
    {
        if (GetStartedOverlay == null || GetStartedRibbonGroups == null || CustomersRibbonGroups == null
            || LibraryRibbonGroups == null || NestingRibbonGroups == null)
        {
            return;
        }
        GetStartedOverlay.Visibility = showOverlay ? Visibility.Visible : Visibility.Collapsed;
        GetStartedRibbonGroups.Visibility = ReferenceEquals(active, GetStartedRibbonGroups) ? Visibility.Visible : Visibility.Collapsed;
        CustomersRibbonGroups.Visibility = ReferenceEquals(active, CustomersRibbonGroups) ? Visibility.Visible : Visibility.Collapsed;
        LibraryRibbonGroups.Visibility = ReferenceEquals(active, LibraryRibbonGroups) ? Visibility.Visible : Visibility.Collapsed;
        NestingRibbonGroups.Visibility = ReferenceEquals(active, NestingRibbonGroups) ? Visibility.Visible : Visibility.Collapsed;
    }

    private void StubTab_Checked(object sender, RoutedEventArgs e)
    {
        if (sender is System.Windows.Controls.RadioButton { IsChecked: true } radio)
        {
            MessageBox.Show($"{radio.Content} clicked");
        }
    }

    private void NewProject_Click(object sender, RoutedEventArgs e)
    {
        if (_isNavigating)
        {
            return;
        }
        _isNavigating = true;
        try
        {
            // the ribbon shell is now a persistent main window, so it stays visible behind child
            // dialogs like a normal owner window instead of hiding itself while they're open
            new NewProject { Owner = this }.ShowDialog();
        }
        finally
        {
            _isNavigating = false;
        }
    }

    private void OpenProject_Click(object sender, RoutedEventArgs e)
    {
        if (_isNavigating)
        {
            return;
        }
        _isNavigating = true;
        try
        {
            new OpenProject { Owner = this }.ShowDialog();
        }
        finally
        {
            _isNavigating = false;
        }
    }

    private void Customers_Click(object sender, RoutedEventArgs e)
    {
        if (_isNavigating)
        {
            return;
        }
        _isNavigating = true;
        try
        {
            new Customers { Owner = this }.ShowDialog();
        }
        finally
        {
            _isNavigating = false;
        }
    }

    private void AddNewCustomer_Click(object sender, RoutedEventArgs e)
    {
        if (_isNavigating)
        {
            return;
        }
        _isNavigating = true;
        try
        {
            new NewCustomer { Owner = this }.ShowDialog();
        }
        finally
        {
            _isNavigating = false;
        }
    }

    private void SearchCustomer_Click(object sender, RoutedEventArgs e)
    {
        if (_isNavigating)
        {
            return;
        }
        _isNavigating = true;
        try
        {
            new FindCustomer { Owner = this }.ShowDialog();
        }
        finally
        {
            _isNavigating = false;
        }
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        if (_isNavigating)
        {
            return;
        }
        _isNavigating = true;
        try
        {
            new Settings { Owner = this }.ShowDialog();
        }
        finally
        {
            _isNavigating = false;
        }
    }

    private void Import_Click(object sender, RoutedEventArgs e)
    {
        if (_isNavigating)
        {
            return;
        }
        _isNavigating = true;
        try
        {
            new ImportProjects { Owner = this }.ShowDialog();
        }
        finally
        {
            _isNavigating = false;
        }
    }

    private void Export_Click(object sender, RoutedEventArgs e)
    {
        if (_isNavigating)
        {
            return;
        }
        _isNavigating = true;
        try
        {
            new ExportProjects { Owner = this }.ShowDialog();
        }
        finally
        {
            _isNavigating = false;
        }
    }

    private void Create_Click(object sender, RoutedEventArgs e)
    {
        if (_isNavigating)
        {
            return;
        }
        _isNavigating = true;
        try
        {
            new Quotations { Owner = this }.ShowDialog();
        }
        finally
        {
            _isNavigating = false;
        }
    }

    private void View_Click(object sender, RoutedEventArgs e)
    {
        if (_isNavigating)
        {
            return;
        }
        _isNavigating = true;
        try
        {
            new ViewQuotations { Owner = this }.ShowDialog();
        }
        finally
        {
            _isNavigating = false;
        }
    }

    private void ReportBug_Click(object sender, RoutedEventArgs e)
    {
        if (_isNavigating)
        {
            return;
        }
        _isNavigating = true;
        try
        {
            new ReportBug { Owner = this }.ShowDialog();
        }
        finally
        {
            _isNavigating = false;
        }
    }

    private void Deactivate_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Deactivate clicked");
    }

    private void Tutorials_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Tutorials clicked");
    }

    private void LibraryButton_Click(object sender, RoutedEventArgs e)
    {
        if (_isNavigating)
        {
            return;
        }
        _isNavigating = true;
        try
        {
            new LibraryManager { Owner = this }.ShowDialog();
        }
        finally
        {
            _isNavigating = false;
        }
    }

    private void LibraryImport_Click(object sender, RoutedEventArgs e)
    {
        if (_isNavigating)
        {
            return;
        }
        _isNavigating = true;
        try
        {
            new ImportLibrary { Owner = this }.ShowDialog();
        }
        finally
        {
            _isNavigating = false;
        }
    }

    private void LibraryExport_Click(object sender, RoutedEventArgs e)
    {
        if (_isNavigating)
        {
            return;
        }
        _isNavigating = true;
        try
        {
            new ExportLibrary { Owner = this }.ShowDialog();
        }
        finally
        {
            _isNavigating = false;
        }
    }

    private void AddCustomExtrusion_Click(object sender, RoutedEventArgs e)
    {
        new AddCustomExtrusion().Show();
    }

    private void AddCustomHardware_Click(object sender, RoutedEventArgs e)
    {
        new AddCustomHardware().Show();
    }

    private void AddCustomPianoHinge_Click(object sender, RoutedEventArgs e)
    {
        new AddPianoHingeToLibrary { Owner = this }.ShowDialog();
    }

    private void AddCustomCastorBoard_Click(object sender, RoutedEventArgs e)
    {
        new AddCustomCastorBoard().Show();
    }

    private void AddCustomMaterial_Click(object sender, RoutedEventArgs e)
    {
        new AddMaterialToLibrary { Owner = this }.ShowDialog();
    }

    private void NestingButton_Click(object sender, RoutedEventArgs e)
    {
        if (_isNavigating) { return; }
        _isNavigating = true;
        try { new Nesting { Owner = this }.ShowDialog(); }
        finally { _isNavigating = false; }
    }

    private void OutputFolder_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Output Folder clicked");
    }
}
