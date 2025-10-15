namespace TianWeiToolsPro.Controls;


public class FilletHeaderTextblock : Control
{

    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    // Using a DependencyProperty as the backing store for TextCornerRadius.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="CornerRadius"/> dependency property.</summary>
    public static readonly DependencyProperty CornerRadiusProperty =
        DependencyProperty.Register(nameof(CornerRadius), typeof(CornerRadius), typeof(FilletHeaderTextblock));


    public Thickness HeaderPadding
    {
        get => (Thickness)GetValue(HeaderPaddingProperty);
        set => SetValue(HeaderPaddingProperty, value);
    }

    // Using a DependencyProperty as the backing store for HeaderPadding.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="HeaderPadding"/> dependency property.</summary>
    public static readonly DependencyProperty HeaderPaddingProperty =
        DependencyProperty.Register(nameof(HeaderPadding), typeof(Thickness), typeof(FilletHeaderTextblock));

    public Brush TextBackground
    {
        get => (Brush)GetValue(TextBackgroundProperty);
        set => SetValue(TextBackgroundProperty, value);
    }

    // Using a DependencyProperty as the backing store for HeaderBackground.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="TextBackground"/> dependency property.</summary>
    public static readonly DependencyProperty TextBackgroundProperty =
        DependencyProperty.Register(nameof(TextBackground), typeof(Brush), typeof(FilletHeaderTextblock));


    public Brush HeaderForeground
    {
        get => (Brush)GetValue(HeaderForegroundProperty);
        set => SetValue(HeaderForegroundProperty, value);
    }

    // Using a DependencyProperty as the backing store for HeaderForeground.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="HeaderForeground"/> dependency property.</summary>
    public static readonly DependencyProperty HeaderForegroundProperty =
        DependencyProperty.Register(nameof(HeaderForeground), typeof(Brush), typeof(FilletHeaderTextblock));



    public string Header
    {
        get => (string)GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    // Using a DependencyProperty as the backing store for Header.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="Header"/> dependency property.</summary>
    public static readonly DependencyProperty HeaderProperty =
        DependencyProperty.Register(nameof(Header), typeof(string), typeof(FilletHeaderTextblock));



    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    // Using a DependencyProperty as the backing store for Text.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="Text"/> dependency property.</summary>
    public static readonly DependencyProperty TextProperty =
        DependencyProperty.Register(nameof(Text), typeof(string), typeof(FilletHeaderTextblock));


    public TextWrapping TextWrapping
    {
        get => (TextWrapping)GetValue(TextWrappingProperty);
        set => SetValue(TextWrappingProperty, value);
    }

    // Using a DependencyProperty as the backing store for TextWrapping.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="TextWrapping"/> dependency property.</summary>
    public static readonly DependencyProperty TextWrappingProperty =
        DependencyProperty.Register(nameof(TextWrapping), typeof(TextWrapping), typeof(FilletHeaderTextblock));


    static FilletHeaderTextblock()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(FilletHeaderTextblock), new FrameworkPropertyMetadata(typeof(FilletHeaderTextblock)));
    }
}
