using System.ComponentModel;using System.Windows.Controls;using System.Windows.Media;namespace TianWeiToolsPro.Controls;public class RoundHeaderControl : HeaderedContentControl{    [TypeConverter(typeof(CornerRadiusConverter))]    public CornerRadius CornerRadius    {        get { return (CornerRadius)GetValue(CornerRadiusProperty); }        set { SetValue(CornerRadiusProperty, value); }    }

    // Using a DependencyProperty as the backing store for CornerRadius.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty CornerRadiusProperty =
DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(RoundHeaderControl));    [TypeConverter(typeof(LengthConverter))]    public double HeaderWidth    {        get => (double)GetValue(HeaderWidthProperty);        set => SetValue(HeaderWidthProperty, value);    }

    // Using a DependencyProperty as the backing store for HeaderWidth.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty HeaderWidthProperty =
DependencyProperty.Register("HeaderWidth", typeof(double), typeof(RoundHeaderControl));    [TypeConverter(typeof(BrushConverter))]    public Brush HeaderBackground    {        get => (Brush)GetValue(HeaderBackgroundProperty);        set => SetValue(HeaderBackgroundProperty, value);    }

    // Using a DependencyProperty as the backing store for HeaderBackground.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty HeaderBackgroundProperty =
DependencyProperty.Register("HeaderBackground", typeof(Brush), typeof(RoundHeaderControl));    [TypeConverter(typeof(BrushConverter))]    public Brush HeaderForeground    {        get { return (Brush)GetValue(HeaderForegroundProperty); }        set { SetValue(HeaderForegroundProperty, value); }    }

    // Using a DependencyProperty as the backing store for HeaderForeground.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty HeaderForegroundProperty =
DependencyProperty.Register("HeaderForeground", typeof(Brush), typeof(RoundHeaderControl));    public HorizontalAlignment HeaderHorizontalAlignment    {        get => (HorizontalAlignment)GetValue(HeaderHorizontalAlignmentProperty);        set => SetValue(HeaderHorizontalAlignmentProperty, value);    }

    // Using a DependencyProperty as the backing store for HeaderHorizontalAlignment.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty HeaderHorizontalAlignmentProperty =
DependencyProperty.Register("HeaderHorizontalAlignment", typeof(HorizontalAlignment), typeof(RoundHeaderControl));    public Thickness HeaderMargin    {        get => (Thickness)GetValue(HeaderMarginProperty);        set => SetValue(HeaderMarginProperty, value);    }

    // Using a DependencyProperty as the backing store for HeaderMargin.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty HeaderMarginProperty =
DependencyProperty.Register("HeaderMargin", typeof(Thickness), typeof(RoundHeaderControl));    public Brush ContentBackground    {        get => (Brush)GetValue(ContentBackgroundProperty);        set => SetValue(ContentBackgroundProperty, value);    }

    // Using a DependencyProperty as the backing store for TextBackground.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty ContentBackgroundProperty =
DependencyProperty.Register("ContentBackground", typeof(Brush), typeof(RoundHeaderControl));    public Brush ContentForeground    {        get => (Brush)GetValue(ContentForegroundProperty);        set => SetValue(ContentForegroundProperty, value);    }

    // Using a DependencyProperty as the backing store for TextForeground.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty ContentForegroundProperty =
DependencyProperty.Register("ContentForeground", typeof(Brush), typeof(RoundHeaderControl));    public Brush ContentBorderBrush    {        get { return (Brush)GetValue(ContentBorderBrushProperty); }        set { SetValue(ContentBorderBrushProperty, value); }    }

    // Using a DependencyProperty as the backing store for TextBorderBrush.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty ContentBorderBrushProperty =
DependencyProperty.Register("ContentBorderBrush", typeof(Brush), typeof(RoundHeaderControl));    public Thickness ContentMargin    {        get => (Thickness)GetValue(ContentMarginProperty);        set => SetValue(ContentMarginProperty, value);    }

    // Using a DependencyProperty as the backing store for TextMargin.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty ContentMarginProperty =
DependencyProperty.Register("ContentMargin", typeof(Thickness), typeof(RoundHeaderControl));    public double ContentFontSize    {        get => (double)GetValue(ContentFontSizeProperty);        set => SetValue(ContentFontSizeProperty, value);    }

    // Using a DependencyProperty as the backing store for TextFontSize.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty ContentFontSizeProperty =
DependencyProperty.Register("ContentFontSize", typeof(double), typeof(RoundHeaderControl));    public FontWeight ContentFontWeight    {        get => (FontWeight)GetValue(ContentFontWeightProperty);        set => SetValue(ContentFontWeightProperty, value);    }

    // Using a DependencyProperty as the backing store for TextFontWeight.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty ContentFontWeightProperty =
DependencyProperty.Register("ContentFontWeight", typeof(FontWeight), typeof(RoundHeaderControl));}