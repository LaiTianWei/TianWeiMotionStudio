using PropertyChanged;
using System.Windows.Controls;
/* 项目“TianWeiToolsPro (net7.0-windows)”的未合并的更改
在此之前:
using System.Windows;

/* 项目“TianWeiToolsPro (net7.0-windows)”的未合并的更改
在此之后:
using System.Windows.Controls;
/* 项目“TianWeiToolsPro (net7.0-windows)”的未合并的更改
*/


/* 项目“TianWeiToolsPro (net7.0-windows)”的未合并的更改
在此之前:
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
在此之后:
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
*/

namespace TianWeiToolsPro.Controls;

[TemplatePart(Name = PART_LayoutRoot, Type = typeof(Border))]
[TemplatePart(Name = PART_TitleBar, Type = typeof(Border))]
[TemplatePart(Name = PART_MinimizeButton, Type = typeof(FilletButton))]
[TemplatePart(Name = PART_MaximizeButton, Type = typeof(FilletButton))]
[TemplatePart(Name = PART_CloseButton, Type = typeof(FilletButton))]
[AddINotifyPropertyChangedInterface]
public class FilletWindow : Window
{

    #region 字段

    internal const string PART_LayoutRoot = "PART_LayoutRoot";
    internal const string PART_TitleBar = "PART_TitleBar";
    internal const string PART_MinimizeButton = "PART_MinimizeButton";
    internal const string PART_MaximizeButton = "PART_MaximizeButton";
    internal const string PART_CloseButton = "PART_CloseButton";

    #endregion

    #region 属性

    #region 依赖属性

    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    // Using a DependencyProperty as the backing store for CornerRadius.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="CornerRadius"/> dependency property.</summary>
    public static readonly DependencyProperty CornerRadiusProperty =
        DependencyProperty.Register(nameof(CornerRadius), typeof(CornerRadius), typeof(FilletWindow));


    public double TitleBarHeight
    {
        get => (double)GetValue(TitleBarHeightProperty);
        set => SetValue(TitleBarHeightProperty, value);
    }

    // Using a DependencyProperty as the backing store for TitleBarHeight.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="TitleBarHeight"/> dependency property.</summary>
    public static readonly DependencyProperty TitleBarHeightProperty =
        DependencyProperty.Register(nameof(TitleBarHeight), typeof(double), typeof(FilletWindow));


    public Brush TitleBarBackground
    {
        get => (Brush)GetValue(TitleBarBackgroundProperty);
        set => SetValue(TitleBarBackgroundProperty, value);
    }

    // Using a DependencyProperty as the backing store for TitleBarBackground.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="TitleBarBackground"/> dependency property.</summary>
    public static readonly DependencyProperty TitleBarBackgroundProperty =
        DependencyProperty.Register(nameof(TitleBarBackground), typeof(Brush), typeof(FilletWindow));


    public Brush TitleBarBorderBrush
    {
        get => (Brush)GetValue(TitleBarBorderBrushProperty);
        set => SetValue(TitleBarBorderBrushProperty, value);
    }

    // Using a DependencyProperty as the backing store for MenuBorderBrush.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="TitleBarBorderBrush"/> dependency property.</summary>
    public static readonly DependencyProperty TitleBarBorderBrushProperty =
        DependencyProperty.Register(nameof(TitleBarBorderBrush), typeof(Brush), typeof(FilletWindow));



    public Thickness TitleBarBorderThickness
    {
        get => (Thickness)GetValue(TitleBarBorderThicknessProperty);
        set => SetValue(TitleBarBorderThicknessProperty, value);
    }

    // Using a DependencyProperty as the backing store for MenuBorderThickness.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="TitleBarBorderThickness"/> dependency property.</summary>
    public static readonly DependencyProperty TitleBarBorderThicknessProperty =
        DependencyProperty.Register(nameof(TitleBarBorderThickness), typeof(Thickness), typeof(FilletWindow));




    public object MenuBar
    {
        get => GetValue(MenuBarProperty);
        set => SetValue(MenuBarProperty, value);
    }

    // Using a DependencyProperty as the backing store for Menu.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="MenuBar"/> dependency property.</summary>
    public static readonly DependencyProperty MenuBarProperty =
        DependencyProperty.Register(nameof(MenuBar), typeof(object), typeof(FilletWindow));


    public Brush MenuBarBackground
    {
        get => (Brush)GetValue(MenuBarBackgroundProperty);
        set => SetValue(MenuBarBackgroundProperty, value);
    }

    // Using a DependencyProperty as the backing store for MenuBackground.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="MenuBarBackground"/> dependency property.</summary>
    public static readonly DependencyProperty MenuBarBackgroundProperty =
        DependencyProperty.Register(nameof(MenuBarBackground), typeof(Brush), typeof(FilletWindow));




    public Brush MenuBarBorderBrush
    {
        get => (Brush)GetValue(MenuBarBorderBrushProperty);
        set => SetValue(MenuBarBorderBrushProperty, value);
    }

    // Using a DependencyProperty as the backing store for MenubarBorderBrush.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="MenuBarBorderBrush"/> dependency property.</summary>
    public static readonly DependencyProperty MenuBarBorderBrushProperty =
        DependencyProperty.Register(nameof(MenuBarBorderBrush), typeof(Brush), typeof(FilletWindow));




    public Thickness MenuBarBorderThickness
    {
        get => (Thickness)GetValue(MenuBarBorderThicknessProperty);
        set => SetValue(MenuBarBorderThicknessProperty, value);
    }

    // Using a DependencyProperty as the backing store for MenubarBorderThickness.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="MenuBarBorderThickness"/> dependency property.</summary>
    public static readonly DependencyProperty MenuBarBorderThicknessProperty =
        DependencyProperty.Register(nameof(MenuBarBorderThickness), typeof(Thickness), typeof(FilletWindow));






    public object StatusBar
    {
        get => GetValue(StatusBarProperty);
        set => SetValue(StatusBarProperty, value);
    }

    // Using a DependencyProperty as the backing store for Tools.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="StatusBar"/> dependency property.</summary>
    public static readonly DependencyProperty StatusBarProperty =
        DependencyProperty.Register(nameof(StatusBar), typeof(object), typeof(FilletWindow));


    public Brush StatusBarBackground
    {
        get => (Brush)GetValue(StatusBarBackgroundProperty);
        set => SetValue(StatusBarBackgroundProperty, value);
    }

    // Using a DependencyProperty as the backing store for ToolsBackground.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="StatusBarBackground"/> dependency property.</summary>
    public static readonly DependencyProperty StatusBarBackgroundProperty =
        DependencyProperty.Register(nameof(StatusBarBackground), typeof(Brush), typeof(FilletWindow));




    public Brush StatusBarBorderBrush
    {
        get => (Brush)GetValue(StatusBarBorderBrushProperty);
        set => SetValue(StatusBarBorderBrushProperty, value);
    }

    // Using a DependencyProperty as the backing store for StatusBarBorderBrush.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="StatusBarBorderBrush"/> dependency property.</summary>
    public static readonly DependencyProperty StatusBarBorderBrushProperty =
        DependencyProperty.Register(nameof(StatusBarBorderBrush), typeof(Brush), typeof(FilletWindow));




    public Thickness StatusBarBorderThickness
    {
        get => (Thickness)GetValue(StatusBarBorderThicknessProperty);
        set => SetValue(StatusBarBorderThicknessProperty, value);
    }

    // Using a DependencyProperty as the backing store for StatusBarBorderThickness.  This enables animation, styling, binding, etc...
    /// <summary>Identifies the <see cref="StatusBarBorderThickness"/> dependency property.</summary>
    public static readonly DependencyProperty StatusBarBorderThicknessProperty =
        DependencyProperty.Register(nameof(StatusBarBorderThickness), typeof(Thickness), typeof(FilletWindow));




    public bool IsContentCanDragMove { get; set; } = true;

    #endregion

    #endregion

    #region 构造初始化


    static FilletWindow()
    {

        DefaultStyleKeyProperty.OverrideMetadata(typeof(FilletWindow), new FrameworkPropertyMetadata(typeof(FilletWindow)));
    }

    public FilletWindow()
    {
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
    }

    protected virtual void Init()
    {
        InitFields();
        InitProperties();
        InitCommands();
        InitEvents();
        SetDataContext();
    }


    protected virtual void InitFields()
    {

    }



    protected virtual void InitProperties()
    {

    }

    protected virtual void InitCommands()
    {

    }

    protected virtual void InitEvents()
    {

    }


    protected virtual void SetDataContext()
    {
        DataContext = this;
    }

    #endregion

    #region 事件

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        if (GetTemplateChild(PART_MinimizeButton) is FilletButton minimizeButton)
        {
            minimizeButton.Click += MinimizeButton_Click;
        }

        if (GetTemplateChild(PART_MaximizeButton) is FilletButton maximizeButton)
        {
            maximizeButton.Click += MaximizeButton_Click;
        }

        if (GetTemplateChild(PART_CloseButton) is FilletButton closeButton)
        {
            closeButton.Click += CloseButton_Click;
        }
    }


    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void MaximizeButton_Click(object sender, RoutedEventArgs e)
    {
        switch (WindowState)
        {
            case WindowState.Normal:
                SetCurrentValue(WindowStateProperty, WindowState.Maximized);
                break;
            case WindowState.Maximized:
                SetCurrentValue(WindowStateProperty, WindowState.Normal);
                break;
        }
    }


    private void MinimizeButton_Click(object sender, RoutedEventArgs e)
    {
        SetCurrentValue(WindowStateProperty, WindowState.Minimized);
    }

    #endregion
}
