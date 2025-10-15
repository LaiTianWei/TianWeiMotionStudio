using System.Windows.Controls;

namespace TianWeiToolsPro.Controls;

public class GroupPanel : HeaderedContentControl
{

    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    // Using a DependencyProperty as the backing store for CornerRadius.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="CornerRadius"/> dependency property.</summary>
    public static readonly DependencyProperty CornerRadiusProperty =
        DependencyProperty.Register(nameof(CornerRadius), typeof(CornerRadius), typeof(GroupPanel));


    public CornerRadius HeaderCornerRadius
    {
        get => (CornerRadius)GetValue(HeaderCornerRadiusProperty);
        set => SetValue(HeaderCornerRadiusProperty, value);
    }

    // Using a DependencyProperty as the backing store for HeaderCornerRadius.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="HeaderCornerRadius"/> dependency property.</summary>
    public static readonly DependencyProperty HeaderCornerRadiusProperty =
        DependencyProperty.Register(nameof(HeaderCornerRadius), typeof(CornerRadius), typeof(GroupPanel));




    public HorizontalAlignment HeaderHorizontalAlignment
    {
        get => (HorizontalAlignment)GetValue(HeaderHorizontalAlignmentProperty);
        set => SetValue(HeaderHorizontalAlignmentProperty, value);
    }

    // Using a DependencyProperty as the backing store for HeaderHorizontalAlignment.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="HeaderHorizontalAlignment"/> dependency property.</summary>
    public static readonly DependencyProperty HeaderHorizontalAlignmentProperty =
        DependencyProperty.Register(nameof(HeaderHorizontalAlignment), typeof(HorizontalAlignment), typeof(GroupPanel));




    public Thickness HeaderBorderThickness
    {
        get => (Thickness)GetValue(HeaderBorderThicknessProperty);
        set => SetValue(HeaderBorderThicknessProperty, value);
    }

    // Using a DependencyProperty as the backing store for HeaderBorderThickness.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="HeaderBorderThickness"/> dependency property.</summary>
    public static readonly DependencyProperty HeaderBorderThicknessProperty =
        DependencyProperty.Register(nameof(HeaderBorderThickness), typeof(Thickness), typeof(GroupPanel));



    public Brush HeaderBackground
    {
        get => (Brush)GetValue(HeaderBackgroundProperty);
        set => SetValue(HeaderBackgroundProperty, value);
    }

    // Using a DependencyProperty as the backing store for HeaderBackground.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="HeaderBackground"/> dependency property.</summary>
    public static readonly DependencyProperty HeaderBackgroundProperty =
        DependencyProperty.Register(nameof(HeaderBackground), typeof(Brush), typeof(GroupPanel));



    public Thickness HeaderPadding
    {
        get => (Thickness)GetValue(HeaderPaddingProperty);
        set => SetValue(HeaderPaddingProperty, value);
    }

    // Using a DependencyProperty as the backing store for HeaderPadding.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="HeaderPadding"/> dependency property.</summary>
    public static readonly DependencyProperty HeaderPaddingProperty =
        DependencyProperty.Register(nameof(HeaderPadding), typeof(Thickness), typeof(GroupPanel));




    static GroupPanel()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(GroupPanel), new FrameworkPropertyMetadata(typeof(GroupPanel)));
    }
}
