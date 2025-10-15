namespace TianWeiToolsPro.Controls;

public class FilletButton : ButtonBase
{

    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    // Using a DependencyProperty as the backing store for CornerRadius.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="CornerRadius"/> dependency property.</summary>
    public static readonly DependencyProperty CornerRadiusProperty =
        DependencyProperty.Register(nameof(CornerRadius), typeof(CornerRadius), typeof(FilletButton));


    static FilletButton()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(FilletButton), new FrameworkPropertyMetadata(typeof(FilletButton)));
    }
}
