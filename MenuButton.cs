namespace AutocaseMenuDemoWpf;

public class MenuButton : System.Windows.Controls.Button
{
    public static readonly System.Windows.DependencyProperty NormalSourceProperty =
        System.Windows.DependencyProperty.Register(nameof(NormalSource), typeof(System.Windows.Media.ImageSource), typeof(MenuButton));
    public System.Windows.Media.ImageSource NormalSource
    {
        get => (System.Windows.Media.ImageSource)GetValue(NormalSourceProperty);
        set => SetValue(NormalSourceProperty, value);
    }

    public static readonly System.Windows.DependencyProperty HoverSourceProperty =
        System.Windows.DependencyProperty.Register(nameof(HoverSource), typeof(System.Windows.Media.ImageSource), typeof(MenuButton));
    public System.Windows.Media.ImageSource HoverSource
    {
        get => (System.Windows.Media.ImageSource)GetValue(HoverSourceProperty);
        set => SetValue(HoverSourceProperty, value);
    }

    public static readonly System.Windows.DependencyProperty IsSelectedProperty =
        System.Windows.DependencyProperty.Register(nameof(IsSelected), typeof(bool), typeof(MenuButton),
            new System.Windows.FrameworkPropertyMetadata(false));
    public bool IsSelected
    {
        get => (bool)GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }
}
