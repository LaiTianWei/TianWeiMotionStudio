namespace TianWeiToolsPro.Controls;

/// <summary>圆柱形进度条</summary>
public class CylindricalProgressBar : System.Windows.Controls.ProgressBar
{

    /// <summary>圆柱形进度条内所有圆角矩形的X方向的半径</summary>
    public double EllipseRadiusX
    {
        get => (double)GetValue(EllipseRadiusXProperty);
        set => SetValue(EllipseRadiusXProperty, value);
    }

    // Using a DependencyProperty as the backing store for EllipseRadiusX.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="EllipseRadiusX"/> dependency property.</summary>
    public static readonly DependencyProperty EllipseRadiusXProperty =
        DependencyProperty.Register(nameof(EllipseRadiusX), typeof(double), typeof(CylindricalProgressBar), new PropertyMetadata(12.0));



    /// <summary>圆柱形进度条内所有圆角矩形的Y方向的半径</summary>
    public double EllipseRadiusY
    {
        get => (double)GetValue(EllipseRadiusYProperty);
        set => SetValue(EllipseRadiusYProperty, value);
    }

    // Using a DependencyProperty as the backing store for EllipseRadiusY.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="EllipseRadiusY"/> dependency property.</summary>
    public static readonly DependencyProperty EllipseRadiusYProperty =
        DependencyProperty.Register(nameof(EllipseRadiusY), typeof(double), typeof(CylindricalProgressBar), new PropertyMetadata(6.0));



    /// <summary>圆柱形进度条内所有位于顶部底部圆角矩形的高度</summary>
    public double EllipseHeight
    {
        get => (double)GetValue(EllipseHeightProperty);
        set => SetValue(EllipseHeightProperty, value);
    }

    // Using a DependencyProperty as the backing store for EllipseHeight.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="EllipseHeight"/> dependency property.</summary>
    public static readonly DependencyProperty EllipseHeightProperty =
        DependencyProperty.Register(nameof(EllipseHeight), typeof(double), typeof(CylindricalProgressBar), new PropertyMetadata(12.0));



    /// <summary>前景底部圆角矩形的颜色刷子</summary>
    public Brush ForegroundTopBrush
    {
        get => (Brush)GetValue(ForegroundTopBrushProperty);
        set => SetValue(ForegroundTopBrushProperty, value);
    }

    // Using a DependencyProperty as the backing store for InternalTopBrush.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="ForegroundTopBrush"/> dependency property.</summary>
    public static readonly DependencyProperty ForegroundTopBrushProperty =
        DependencyProperty.Register(nameof(ForegroundTopBrush), typeof(Brush), typeof(CylindricalProgressBar));



    public double StrokeThickness
    {
        get => (double)GetValue(StrokeThicknessProperty);
        set => SetValue(StrokeThicknessProperty, value);
    }

    // Using a DependencyProperty as the backing store for StrokeThickness.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="StrokeThickness"/> dependency property.</summary>
    public static readonly DependencyProperty StrokeThicknessProperty =
        DependencyProperty.Register(nameof(StrokeThickness), typeof(double), typeof(CylindricalProgressBar));



    public Brush Stroke
    {
        get => (Brush)GetValue(StrokeProperty);
        set => SetValue(StrokeProperty, value);
    }

    // Using a DependencyProperty as the backing store for Stroke.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="Stroke"/> dependency property.</summary>
    public static readonly DependencyProperty StrokeProperty =
        DependencyProperty.Register(nameof(Stroke), typeof(Brush), typeof(CylindricalProgressBar));





    static CylindricalProgressBar()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(CylindricalProgressBar), new FrameworkPropertyMetadata(typeof(CylindricalProgressBar)));
    }
}
