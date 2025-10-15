using System.Windows.Controls;


namespace TianWeiToolsPro.Controls;
public class GroupBox : HeaderedContentControl
{
    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    // Using a DependencyProperty as the backing store for CornerRadius.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty CornerRadiusProperty =
        DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(GroupBox));




    public Brush HeaderBackground
    {
        get => (Brush)GetValue(HeaderBackgroundProperty);
        set => SetValue(HeaderBackgroundProperty, value);
    }

    // Using a DependencyProperty as the backing store for HeaderBackground.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty HeaderBackgroundProperty =
        DependencyProperty.Register("HeaderBackground", typeof(Brush), typeof(GroupBox));



    public Thickness HeaderBorderThickness
    {
        get => (Thickness)GetValue(HeaderBorderThicknessProperty);
        set => SetValue(HeaderBorderThicknessProperty, value);
    }

    // Using a DependencyProperty as the backing store for HeaderBorderThickness.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty HeaderBorderThicknessProperty =
        DependencyProperty.Register("HeaderBorderThickness", typeof(Thickness), typeof(GroupBox));



    public Thickness HeaderPadding
    {
        get => (Thickness)GetValue(HeaderPaddingProperty);
        set => SetValue(HeaderPaddingProperty, value);
    }

    // Using a DependencyProperty as the backing store for HeaderPadding.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty HeaderPaddingProperty =
        DependencyProperty.Register("HeaderPadding", typeof(Thickness), typeof(GroupBox));



    public HorizontalAlignment HeaderHorizontalAlignment
    {
        get => (HorizontalAlignment)GetValue(HeaderHorizontalAlignmentProperty);
        set => SetValue(HeaderHorizontalAlignmentProperty, value);
    }

    // Using a DependencyProperty as the backing store for HeaderHorizontalAlignment.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty HeaderHorizontalAlignmentProperty =
        DependencyProperty.Register("HeaderHorizontalAlignment", typeof(HorizontalAlignment), typeof(GroupBox));



    public VerticalAlignment HeaderVerticalAlignment
    {
        get => (VerticalAlignment)GetValue(HeaderVerticalAlignmentProperty);
        set => SetValue(HeaderVerticalAlignmentProperty, value);
    }

    // Using a DependencyProperty as the backing store for HeaderVerticalAlignment.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty HeaderVerticalAlignmentProperty =
        DependencyProperty.Register("HeaderVerticalAlignment", typeof(VerticalAlignment), typeof(GroupBox));



    public Thickness ContentPadding
    {
        get => (Thickness)GetValue(ContentPaddingProperty);
        set => SetValue(ContentPaddingProperty, value);
    }

    // Using a DependencyProperty as the backing store for ContentPadding.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty ContentPaddingProperty =
        DependencyProperty.Register("ContentPadding", typeof(Thickness), typeof(GroupBox));



    public Thickness ContentBorderThickness
    {
        get => (Thickness)GetValue(ContentBorderThicknessProperty);
        set => SetValue(ContentBorderThicknessProperty, value);
    }

    // Using a DependencyProperty as the backing store for ContentBorderThickness.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty ContentBorderThicknessProperty =
        DependencyProperty.Register("ContentBorderThickness", typeof(Thickness), typeof(GroupBox));




    public Brush ContentBackground
    {
        get => (Brush)GetValue(ContentBackgroundProperty);
        set => SetValue(ContentBackgroundProperty, value);
    }

    // Using a DependencyProperty as the backing store for ContentBackground.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty ContentBackgroundProperty =
        DependencyProperty.Register("ContentBackground", typeof(Brush), typeof(GroupBox));




}
