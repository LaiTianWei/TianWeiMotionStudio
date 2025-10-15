namespace TianWeiToolsPro.Controls;
public class AnimationHelper
{
    public static double GetAnimationFactor(DependencyObject obj)
    {
        return (double)obj.GetValue(AnimationFactorProperty);
    }

    public static void SetAnimationFactor(DependencyObject obj, double value)
    {
        obj.SetValue(AnimationFactorProperty, value);
    }

    // Using a DependencyProperty as the backing store for AnimationFactor.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty AnimationFactorProperty =
        DependencyProperty.RegisterAttached("AnimationFactor", typeof(double), typeof(AnimationHelper));


}


public class AxisHelper
{



    public static Brush GetXPositiveArrowFill(DependencyObject obj)
    {
        return (Brush)obj.GetValue(XPositiveArrowFillProperty);
    }

    public static void SetXPositiveArrowFill(DependencyObject obj, Brush value)
    {
        obj.SetValue(XPositiveArrowFillProperty, value);
    }

    // Using a DependencyProperty as the backing store for XPositiveArrowFill.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty XPositiveArrowFillProperty =
        DependencyProperty.RegisterAttached("XPositiveArrowFill", typeof(Brush), typeof(AxisHelper));




    public static Brush GetXNegativeArrowFill(DependencyObject obj)
    {
        return (Brush)obj.GetValue(XNegativeArrowFillProperty);
    }

    public static void SetXNegativeArrowFill(DependencyObject obj, Brush value)
    {
        obj.SetValue(XNegativeArrowFillProperty, value);
    }

    // Using a DependencyProperty as the backing store for XNegativeArrowFill.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty XNegativeArrowFillProperty =
        DependencyProperty.RegisterAttached("XNegativeArrowFill", typeof(Brush), typeof(AxisHelper));



    public static Brush GetYPositiveArrowFill(DependencyObject obj)
    {
        return (Brush)obj.GetValue(YPositiveArrowFillProperty);
    }

    public static void SetYPositiveArrowFill(DependencyObject obj, Brush value)
    {
        obj.SetValue(YPositiveArrowFillProperty, value);
    }

    // Using a DependencyProperty as the backing store for YPositiveArrowFill.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty YPositiveArrowFillProperty =
        DependencyProperty.RegisterAttached("YPositiveArrowFill", typeof(Brush), typeof(AxisHelper));



    public static Brush GetYNegativeArrowFill(DependencyObject obj)
    {
        return (Brush)obj.GetValue(YNegativeArrowFillProperty);
    }

    public static void SetYNegativeArrowFill(DependencyObject obj, Brush value)
    {
        obj.SetValue(YNegativeArrowFillProperty, value);
    }

    // Using a DependencyProperty as the backing store for YNegativeArrowFill.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty YNegativeArrowFillProperty =
        DependencyProperty.RegisterAttached("YNegativeArrowFill", typeof(Brush), typeof(AxisHelper));




    public static Brush GetZPositiveArrowFill(DependencyObject obj)
    {
        return (Brush)obj.GetValue(ZPositiveArrowFillProperty);
    }

    public static void SetZPositiveArrowFill(DependencyObject obj, Brush value)
    {
        obj.SetValue(ZPositiveArrowFillProperty, value);
    }

    // Using a DependencyProperty as the backing store for ZPositiveArrowFill.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty ZPositiveArrowFillProperty =
        DependencyProperty.RegisterAttached("ZPositiveArrowFill", typeof(Brush), typeof(AxisHelper));





    public static Brush GetZNegativeArrowFill(DependencyObject obj)
    {
        return (Brush)obj.GetValue(ZNegativeArrowFillProperty);
    }

    public static void SetZNegativeArrowFill(DependencyObject obj, Brush value)
    {
        obj.SetValue(ZNegativeArrowFillProperty, value);
    }

    // Using a DependencyProperty as the backing store for ZNegativeArrowFill.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty ZNegativeArrowFillProperty =
        DependencyProperty.RegisterAttached("ZNegativeArrowFill", typeof(Brush), typeof(AxisHelper));





    public static bool GetIsXPositiveLimitTriger(DependencyObject obj)
    {
        return (bool)obj.GetValue(IsXPositiveLimitTrigerProperty);
    }

    public static void SetIsXPositiveLimitTriger(DependencyObject obj, bool value)
    {
        obj.SetValue(IsXPositiveLimitTrigerProperty, value);
    }

    // Using a DependencyProperty as the backing store for IsXPostiveLimitTriger.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty IsXPositiveLimitTrigerProperty =
        DependencyProperty.RegisterAttached("IsXPositiveLimitTriger", typeof(bool), typeof(AxisHelper));




    public static bool GetIsXNegativeLimitTriger(DependencyObject obj)
    {
        return (bool)obj.GetValue(IsXNegativeLimitTrigerProperty);
    }

    public static void SetIsXNegativeLimitTriger(DependencyObject obj, bool value)
    {
        obj.SetValue(IsXNegativeLimitTrigerProperty, value);
    }

    // Using a DependencyProperty as the backing store for IsXNegativeLimitTriger.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty IsXNegativeLimitTrigerProperty =
        DependencyProperty.RegisterAttached("IsXNegativeLimitTriger", typeof(bool), typeof(AxisHelper));




    public static bool GetIsYPositiveLimitTriger(DependencyObject obj)
    {
        return (bool)obj.GetValue(IsYPositiveLimitTrigerProperty);
    }

    public static void SetIsYPositiveLimitTriger(DependencyObject obj, bool value)
    {
        obj.SetValue(IsYPositiveLimitTrigerProperty, value);
    }

    // Using a DependencyProperty as the backing store for IsYPositiveLimitTriger.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty IsYPositiveLimitTrigerProperty =
        DependencyProperty.RegisterAttached("IsYPositiveLimitTriger", typeof(bool), typeof(AxisHelper));




    public static bool GetIsYNegativeLimitTriger(DependencyObject obj)
    {
        return (bool)obj.GetValue(IsYNegativeLimitTrigerProperty);
    }

    public static void SetIsYNegativeLimitTriger(DependencyObject obj, bool value)
    {
        obj.SetValue(IsYNegativeLimitTrigerProperty, value);
    }

    // Using a DependencyProperty as the backing store for IsYNegativeLimitTriger.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty IsYNegativeLimitTrigerProperty =
        DependencyProperty.RegisterAttached("IsYNegativeLimitTriger", typeof(bool), typeof(AxisHelper));




    public static bool GetIsZPositiveLimitTriger(DependencyObject obj)
    {
        return (bool)obj.GetValue(IsZPositiveLimitTrigerProperty);
    }

    public static void SetIsZPositiveLimitTriger(DependencyObject obj, bool value)
    {
        obj.SetValue(IsZPositiveLimitTrigerProperty, value);
    }

    // Using a DependencyProperty as the backing store for IsZPositiveLimitTriger.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty IsZPositiveLimitTrigerProperty =
        DependencyProperty.RegisterAttached("IsZPositiveLimitTriger", typeof(bool), typeof(AxisHelper));




    public static bool GetIsZNegativeLimitTriger(DependencyObject obj)
    {
        return (bool)obj.GetValue(IsZNegativeLimitTrigerProperty);
    }

    public static void SetIsZNegativeLimitTriger(DependencyObject obj, bool value)
    {
        obj.SetValue(IsZNegativeLimitTrigerProperty, value);
    }

    // Using a DependencyProperty as the backing store for IsZNegativeLimitTriger.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty IsZNegativeLimitTrigerProperty =
        DependencyProperty.RegisterAttached("IsZNegativeLimitTriger", typeof(bool), typeof(AxisHelper));


}


