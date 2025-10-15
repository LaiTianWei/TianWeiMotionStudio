using System.Windows.Controls;

namespace TianWeiToolsPro.Controls;


public class DockMenu : ContentControl
{

    public bool IsChecked
    {
        get { return (bool)GetValue(IsCheckedProperty); }
        set { SetValue(IsCheckedProperty, value); }
    }

    // Using a DependencyProperty as the backing store for IsChecked.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty IsCheckedProperty =
        DependencyProperty.Register("IsChecked", typeof(bool), typeof(DockMenu));



    public CornerRadius CornerRadius
    {
        get { return (CornerRadius)GetValue(CornerRadiusProperty); }
        set { SetValue(CornerRadiusProperty, value); }
    }

    // Using a DependencyProperty as the backing store for CornerRadius.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty CornerRadiusProperty =
        DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(DockMenu));



    public double AnimationFactor
    {
        get { return (double)GetValue(AnimationFactorProperty); }
        set { SetValue(AnimationFactorProperty, value); }
    }

    // Using a DependencyProperty as the backing store for AnimationFactor.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty AnimationFactorProperty =
        DependencyProperty.Register("AnimationFactor", typeof(double), typeof(DockMenu));



    static DockMenu()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(DockMenu), new FrameworkPropertyMetadata(typeof(DockMenu)));
    }

}
