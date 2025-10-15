using System.ComponentModel;

namespace TianWeiToolsPro.Controls;


public class RoundHeaderBase : Control
{
    [TypeConverter(typeof(CornerRadius))]
    public CornerRadius CornerRadius
    {
        get { return (CornerRadius)GetValue(CornerRadiusProperty); }
        set { SetValue(CornerRadiusProperty, value); }
    }

    // Using a DependencyProperty as the backing store for CornerRadius.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty CornerRadiusProperty =
DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(RoundHeaderBase));


    public string Header
    {
        get => (string)GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    // Using a DependencyProperty as the backing store for Header.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty HeaderProperty =
DependencyProperty.Register("Header", typeof(string), typeof(RoundHeaderBase));




    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    // Using a DependencyProperty as the backing store for Text.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty TextProperty =
DependencyProperty.Register("Text", typeof(string), typeof(RoundHeaderBase));


    [TypeConverter(typeof(LengthConverter))]
    public double HeaderWidth
    {
        get => (double)GetValue(HeaderWidthProperty);
        set => SetValue(HeaderWidthProperty, value);
    }

    // Using a DependencyProperty as the backing store for HeaderWidth.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty HeaderWidthProperty =
DependencyProperty.Register("HeaderWidth", typeof(double), typeof(RoundHeaderBase));



    [TypeConverter(typeof(LengthConverter))]
    public double TextWidth
    {
        get { return (double)GetValue(TextWidthProperty); }
        set { SetValue(TextWidthProperty, value); }
    }

    // Using a DependencyProperty as the backing store for TextWidth.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty TextWidthProperty =
DependencyProperty.Register("TextWidth", typeof(double), typeof(RoundHeaderBase));


    [TypeConverter(typeof(LengthConverter))]
    public double TextMinWidth
    {
        get { return (double)GetValue(TextMinWidthProperty); }
        set { SetValue(TextMinWidthProperty, value); }
    }

    // Using a DependencyProperty as the backing store for TextMinWidth.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty TextMinWidthProperty =
DependencyProperty.Register("TextMinWidth", typeof(double), typeof(RoundHeaderBase));





    [TypeConverter(typeof(Brush))]
    public Brush HeaderBackground
    {
        get => (Brush)GetValue(HeaderBackgroundProperty);
        set => SetValue(HeaderBackgroundProperty, value);
    }

    // Using a DependencyProperty as the backing store for HeaderBackground.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty HeaderBackgroundProperty =
DependencyProperty.Register("HeaderBackground", typeof(Brush), typeof(RoundHeaderBase));


    [TypeConverter(typeof(Brush))]
    public Brush HeaderForeground
    {
        get { return (Brush)GetValue(HeaderForegroundProperty); }
        set { SetValue(HeaderForegroundProperty, value); }
    }

    // Using a DependencyProperty as the backing store for HeaderForeground.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty HeaderForegroundProperty =
DependencyProperty.Register("HeaderForeground", typeof(Brush), typeof(RoundHeaderBase));


    public HorizontalAlignment HeaderHorizontalAlignment
    {
        get => (HorizontalAlignment)GetValue(HeaderHorizontalAlignmentProperty);
        set => SetValue(HeaderHorizontalAlignmentProperty, value);
    }

    // Using a DependencyProperty as the backing store for HeaderHorizontalAlignment.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty HeaderHorizontalAlignmentProperty =
DependencyProperty.Register("HeaderHorizontalAlignment", typeof(HorizontalAlignment), typeof(RoundHeaderBase));


    public Thickness HeaderMargin
    {
        get => (Thickness)GetValue(HeaderMarginProperty);
        set => SetValue(HeaderMarginProperty, value);
    }

    // Using a DependencyProperty as the backing store for HeaderMargin.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty HeaderMarginProperty =
DependencyProperty.Register("HeaderMargin", typeof(Thickness), typeof(RoundHeaderBase));



    public Brush TextBackground
    {
        get => (Brush)GetValue(TextBackgroundProperty);
        set => SetValue(TextBackgroundProperty, value);
    }

    // Using a DependencyProperty as the backing store for TextBackground.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty TextBackgroundProperty =
DependencyProperty.Register("TextBackground", typeof(Brush), typeof(RoundHeaderBase));

    [TypeConverter(typeof(Brush))]
    public Brush TextForeground
    {
        get => (Brush)GetValue(TextForegroundProperty);
        set => SetValue(TextForegroundProperty, value);
    }

    // Using a DependencyProperty as the backing store for TextForeground.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty TextForegroundProperty =
DependencyProperty.Register("TextForeground", typeof(Brush), typeof(RoundHeaderBase));


    [TypeConverter(typeof(Brush))]
    public Brush TextBorderBrush
    {
        get { return (Brush)GetValue(TextBorderBrushProperty); }
        set { SetValue(TextBorderBrushProperty, value); }
    }

    // Using a DependencyProperty as the backing store for TextBorderBrush.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty TextBorderBrushProperty =
DependencyProperty.Register("TextBorderBrush", typeof(Brush), typeof(RoundHeaderBase));



    public HorizontalAlignment TextHorizontalAlignment
    {
        get => (HorizontalAlignment)GetValue(TextHorizontalAlignmentProperty);
        set => SetValue(TextHorizontalAlignmentProperty, value);
    }

    // Using a DependencyProperty as the backing store for TextHorizontalAlignment.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty TextHorizontalAlignmentProperty =
DependencyProperty.Register("TextHorizontalAlignment", typeof(HorizontalAlignment), typeof(RoundHeaderBase));


    public Thickness TextMargin
    {
        get => (Thickness)GetValue(TextMarginProperty);
        set => SetValue(TextMarginProperty, value);
    }

    // Using a DependencyProperty as the backing store for TextMargin.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty TextMarginProperty =
DependencyProperty.Register("TextMargin", typeof(Thickness), typeof(RoundHeaderBase));



    public double TextFontSize
    {
        get => (double)GetValue(TextFontSizeProperty);
        set => SetValue(TextFontSizeProperty, value);
    }

    // Using a DependencyProperty as the backing store for TextFontSize.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty TextFontSizeProperty =
DependencyProperty.Register("TextFontSize", typeof(double), typeof(RoundHeaderBase));



    public FontWeight TextFontWeight
    {
        get => (FontWeight)GetValue(TextFontWeightProperty);
        set => SetValue(TextFontWeightProperty, value);
    }

    // Using a DependencyProperty as the backing store for TextFontWeight.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty TextFontWeightProperty =
DependencyProperty.Register("TextFontWeight", typeof(FontWeight), typeof(RoundHeaderBase));


}