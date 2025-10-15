namespace TianWeiToolsPro.Controls;public static class BrushesHelper{    public static Brush GetMouseOverBackground(DependencyObject obj)    {        return (Brush)obj.GetValue(MouseOverBackgroundProperty);    }    public static void SetMouseOverBackground(DependencyObject obj, Brush value)    {        obj.SetValue(MouseOverBackgroundProperty, value);    }

    // Using a DependencyProperty as the backing store for MouseOverBackground.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty MouseOverBackgroundProperty =
DependencyProperty.RegisterAttached("MouseOverBackground", typeof(Brush), typeof(BrushesHelper));    public static Brush GetMouseOverForeground(DependencyObject obj)    {        return (Brush)obj.GetValue(MouseOverForegroundProperty);    }    public static void SetMouseOverForeground(DependencyObject obj, Brush value)    {        obj.SetValue(MouseOverForegroundProperty, value);    }

    // Using a DependencyProperty as the backing store for MouseOverForeground.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty MouseOverForegroundProperty =
DependencyProperty.RegisterAttached("MouseOverForeground", typeof(Brush), typeof(BrushesHelper));    public static Brush GetMouseOverBorderBrush(DependencyObject obj)    {        return (Brush)obj.GetValue(MouseOverBorderBrushProperty);    }    public static void SetMouseOverBorderBrush(DependencyObject obj, Brush value)    {        obj.SetValue(MouseOverBorderBrushProperty, value);    }

    // Using a DependencyProperty as the backing store for MouseOverBorderBrush.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty MouseOverBorderBrushProperty =
DependencyProperty.RegisterAttached("MouseOverBorderBrush", typeof(Brush), typeof(BrushesHelper));    public static Brush GetMousePressedBackground(DependencyObject obj)    {        return (Brush)obj.GetValue(MousePressedBackgroundProperty);    }    public static void SetMousePressedBackground(DependencyObject obj, Brush value)    {        obj.SetValue(MousePressedBackgroundProperty, value);    }

    // Using a DependencyProperty as the backing store for MousePressedBackground.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty MousePressedBackgroundProperty =
DependencyProperty.RegisterAttached("MousePressedBackground", typeof(Brush), typeof(BrushesHelper));    public static Brush GetMousePressedForeground(DependencyObject obj)    {        return (Brush)obj.GetValue(MousePressedForegroundProperty);    }    public static void SetMousePressedForeground(DependencyObject obj, Brush value)    {        obj.SetValue(MousePressedForegroundProperty, value);    }

    // Using a DependencyProperty as the backing store for MousePressedForeground.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty MousePressedForegroundProperty =
DependencyProperty.RegisterAttached("MousePressedForeground", typeof(Brush), typeof(BrushesHelper));    public static Brush GetMousePressedBorderBrush(DependencyObject obj)    {        return (Brush)obj.GetValue(MousePressedBorderBrushProperty);    }    public static void SetMousePressedBorderBrush(DependencyObject obj, Brush value)    {        obj.SetValue(MousePressedBorderBrushProperty, value);    }

    // Using a DependencyProperty as the backing store for MousePressedBorderBrush.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty MousePressedBorderBrushProperty =
DependencyProperty.RegisterAttached("MousePressedBorderBrush", typeof(Brush), typeof(BrushesHelper));    public static Brush GetDisabledBrush(DependencyObject obj)    {        return (Brush)obj.GetValue(DisabledBrushProperty);    }    public static void SetDisabledBrush(DependencyObject obj, Brush value)    {        obj.SetValue(DisabledBrushProperty, value);    }

    // Using a DependencyProperty as the backing store for DisabledBrush.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty DisabledBrushProperty =
DependencyProperty.RegisterAttached("DisabledBrush", typeof(Brush), typeof(BrushesHelper));    public static double GetAnimationFactor(DependencyObject obj)    {        return (double)obj.GetValue(AnimationFactorProperty);    }    public static void SetAnimationFactor(DependencyObject obj, double value)    {        obj.SetValue(AnimationFactorProperty, value);    }

    // Using a DependencyProperty as the backing store for AnimationFactor.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty AnimationFactorProperty =
DependencyProperty.RegisterAttached("AnimationFactor", typeof(double), typeof(BrushesHelper));}