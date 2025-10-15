using System.Windows.Controls.Primitives;

namespace TianWeiToolsPro.Controls;
public class CustomExpander : ToggleButton
{

    public object Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    // Using a DependencyProperty as the backing store for Icon.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="Icon"/> dependency property.</summary>
    public static readonly DependencyProperty IconProperty =
        DependencyProperty.Register(nameof(Icon), typeof(object), typeof(CustomExpander));




    public Brush IconBrush
    {
        get => (Brush)GetValue(IconBrushProperty);
        set => SetValue(IconBrushProperty, value);
    }

    // Using a DependencyProperty as the backing store for IconBrush.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="IconBrush"/> dependency property.</summary>
    public static readonly DependencyProperty IconBrushProperty =
        DependencyProperty.Register(nameof(IconBrush), typeof(Brush), typeof(CustomExpander));



    public string Header
    {
        get => (string)GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    // Using a DependencyProperty as the backing store for Header.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="Header"/> dependency property.</summary>
    public static readonly DependencyProperty HeaderProperty =
        DependencyProperty.Register(nameof(Header), typeof(string), typeof(CustomExpander));




    public Brush HeadeForeground
    {
        get => (Brush)GetValue(HeadeForegroundProperty);
        set => SetValue(HeadeForegroundProperty, value);
    }

    // Using a DependencyProperty as the backing store for HeadeForeground.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="HeadeForeground"/> dependency property.</summary>
    public static readonly DependencyProperty HeadeForegroundProperty =
        DependencyProperty.Register(nameof(HeadeForeground), typeof(Brush), typeof(CustomExpander));




    public Brush HeaderBackground
    {
        get => (Brush)GetValue(HeaderBackgroundProperty);
        set => SetValue(HeaderBackgroundProperty, value);
    }

    // Using a DependencyProperty as the backing store for HeaderBackground.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="HeaderBackground"/> dependency property.</summary>
    public static readonly DependencyProperty HeaderBackgroundProperty =
        DependencyProperty.Register(nameof(HeaderBackground), typeof(Brush), typeof(CustomExpander));



    public double HeaderHeight
    {
        get => (double)GetValue(HeaderHeightProperty);
        set => SetValue(HeaderHeightProperty, value);
    }

    // Using a DependencyProperty as the backing store for HeaderHeight.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="HeaderHeight"/> dependency property.</summary>
    public static readonly DependencyProperty HeaderHeightProperty =
        DependencyProperty.Register(nameof(HeaderHeight), typeof(double), typeof(CustomExpander), new PropertyMetadata(40.0));




    public double AnimationFactor
    {
        get => (double)GetValue(AnimationFactorProperty);
        set => SetValue(AnimationFactorProperty, value);
    }

    // Using a DependencyProperty as the backing store for AnimationFactor.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="AnimationFactor"/> dependency property.</summary>
    public static readonly DependencyProperty AnimationFactorProperty =
        DependencyProperty.Register(nameof(AnimationFactor), typeof(double), typeof(CustomExpander));


    static CustomExpander()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(CustomExpander), new FrameworkPropertyMetadata(typeof(CustomExpander)));
    }

}
