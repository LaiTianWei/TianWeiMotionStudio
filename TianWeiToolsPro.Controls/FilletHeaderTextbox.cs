using System.ComponentModel;
using System.Windows.Controls;

namespace TianWeiToolsPro.Controls;


public class FilletHeaderTextbox : HeaderedContentControl
{
    [TypeConverter(typeof(BooleanConverter))]
    public bool IsReadOnly
    {
        get => (bool)GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    // Using a DependencyProperty as the backing store for IsReadOnly.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="IsReadOnly"/> dependency property.</summary>
    public static readonly DependencyProperty IsReadOnlyProperty =
        DependencyProperty.Register(nameof(IsReadOnly), typeof(bool), typeof(FilletHeaderTextbox));


    [TypeConverter(typeof(CornerRadiusConverter))]
    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    // Using a DependencyProperty as the backing store for TextCornerRadius.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="CornerRadius"/> dependency property.</summary>
    public static readonly DependencyProperty CornerRadiusProperty =
        DependencyProperty.Register(nameof(CornerRadius), typeof(CornerRadius), typeof(FilletHeaderTextbox));


    public Thickness HeaderPadding
    {
        get => (Thickness)GetValue(HeaderPaddingProperty);
        set => SetValue(HeaderPaddingProperty, value);
    }

    // Using a DependencyProperty as the backing store for HeaderPadding.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="HeaderPadding"/> dependency property.</summary>
    public static readonly DependencyProperty HeaderPaddingProperty =
        DependencyProperty.Register(nameof(HeaderPadding), typeof(Thickness), typeof(FilletHeaderTextbox));



    public Brush TextBackground
    {
        get => (Brush)GetValue(TextBackgroundProperty);
        set => SetValue(TextBackgroundProperty, value);
    }

    // Using a DependencyProperty as the backing store for TextBackground.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="TextBackground"/> dependency property.</summary>
    public static readonly DependencyProperty TextBackgroundProperty =
        DependencyProperty.Register(nameof(TextBackground), typeof(Brush), typeof(FilletHeaderTextbox));




    public Brush HeaderForeground
    {
        get => (Brush)GetValue(HeaderForegroundProperty);
        set => SetValue(HeaderForegroundProperty, value);
    }

    // Using a DependencyProperty as the backing store for HeaderForeground.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="HeaderForeground"/> dependency property.</summary>
    public static readonly DependencyProperty HeaderForegroundProperty =
        DependencyProperty.Register(nameof(HeaderForeground), typeof(Brush), typeof(FilletHeaderTextbox));



    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    // Using a DependencyProperty as the backing store for Text.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="Text"/> dependency property.</summary>
    public static readonly DependencyProperty TextProperty =
        DependencyProperty.Register(nameof(Text), typeof(string), typeof(FilletHeaderTextbox), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));




    public double TextBoxMinWidth
    {
        get => (double)GetValue(TextBoxMinWidthProperty);
        set => SetValue(TextBoxMinWidthProperty, value);
    }

    // Using a DependencyProperty as the backing store for TextBoxMinWidth.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="TextBoxMinWidth"/> dependency property.</summary>
    public static readonly DependencyProperty TextBoxMinWidthProperty =
        DependencyProperty.Register(nameof(TextBoxMinWidth), typeof(double), typeof(FilletHeaderTextbox));



    public TextWrapping TextWrapping
    {
        get => (TextWrapping)GetValue(TextWrappingProperty);
        set => SetValue(TextWrappingProperty, value);
    }

    // Using a DependencyProperty as the backing store for TextWrapping.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="TextWrapping"/> dependency property.</summary>
    public static readonly DependencyProperty TextWrappingProperty =
        DependencyProperty.Register(nameof(TextWrapping), typeof(TextWrapping), typeof(FilletHeaderTextbox));




    static FilletHeaderTextbox()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(FilletHeaderTextbox), new FrameworkPropertyMetadata(typeof(FilletHeaderTextbox)));
    }
}
