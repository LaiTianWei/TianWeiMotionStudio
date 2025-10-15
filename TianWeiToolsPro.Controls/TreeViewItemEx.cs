using System.ComponentModel;
using System.Windows.Controls;
using System.Windows.Input;

namespace TianWeiToolsPro.Controls;
public class TreeViewItemEx : TreeViewItem, ICommandSource
{

    /// <summary>
    ///     Event corresponds to left mouse button click
    /// </summary>
    public static readonly RoutedEvent ClickEvent = EventManager.RegisterRoutedEvent("Click", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(TreeViewItemEx));

    /// <summary>
    ///     Add / Remove Click handler
    /// </summary>
    [Category("Behavior")]
    public event RoutedEventHandler Click
    {
        add
        {
            AddHandler(ClickEvent, value);
        }

        remove
        {
            RemoveHandler(ClickEvent, value);
        }
    }



    public static readonly DependencyProperty CommandProperty = ButtonBase.CommandProperty.AddOwner(typeof(TreeViewItemEx));
    [Bindable(true), Category("Action")]
    [Localizability(LocalizationCategory.NeverLocalize)]
    public ICommand Command
    {
        get { return (ICommand)GetValue(CommandProperty); }
        set { SetValue(CommandProperty, value); }
    }


    public static readonly DependencyProperty CommandParameterProperty = ButtonBase.CommandParameterProperty.AddOwner(typeof(TreeViewItemEx));
    [Bindable(true), Category("Action")]
    [Localizability(LocalizationCategory.NeverLocalize)]
    public object CommandParameter
    {
        get { return GetValue(CommandParameterProperty); }
        set { SetValue(CommandParameterProperty, value); }
    }


    public static readonly DependencyProperty CommandTargetProperty = ButtonBase.CommandTargetProperty.AddOwner(typeof(TreeViewItemEx));
    [Bindable(true), Category("Action")]
    public IInputElement CommandTarget
    {
        get { return (IInputElement)GetValue(CommandTargetProperty); }
        set { SetValue(CommandTargetProperty, value); }
    }

    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    public static readonly DependencyProperty CornerRadiusProperty =
        DependencyProperty.Register(nameof(CornerRadius), typeof(CornerRadius), typeof(TreeViewItemEx));

    public object Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public static readonly DependencyProperty IconProperty =
        DependencyProperty.Register(nameof(Icon), typeof(object), typeof(TreeViewItemEx));

    public Brush IconForeground
    {
        get => (Brush)GetValue(IconForegroundProperty);
        set => SetValue(IconForegroundProperty, value);
    }

    public static readonly DependencyProperty IconForegroundProperty =
        DependencyProperty.Register(nameof(IconForeground), typeof(Brush), typeof(TreeViewItemEx));

    public Thickness IconMargin
    {
        get => (Thickness)GetValue(IconMarginProperty);
        set => SetValue(IconMarginProperty, value);
    }

    public static readonly DependencyProperty IconMarginProperty =
        DependencyProperty.Register(nameof(IconMargin), typeof(Thickness), typeof(TreeViewItemEx));

    public Thickness HeaderMargin
    {
        get => (Thickness)GetValue(HeaderMarginProperty);
        set => SetValue(HeaderMarginProperty, value);
    }

    public static readonly DependencyProperty HeaderMarginProperty =
        DependencyProperty.Register(nameof(HeaderMargin), typeof(Thickness), typeof(TreeViewItemEx));


    public double AnimationFactor
    {
        get { return (double)GetValue(AnimationFactorProperty); }
        set { SetValue(AnimationFactorProperty, value); }
    }

    // Using a DependencyProperty as the backing store for AnimationFactor.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty AnimationFactorProperty =
        DependencyProperty.Register("AnimationFactor", typeof(double), typeof(TreeViewItemEx));


    static TreeViewItemEx()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(TreeViewItemEx), new FrameworkPropertyMetadata(typeof(TreeViewItemEx)));
    }

    protected override void OnMouseDown(MouseButtonEventArgs e)
    {
        base.OnMouseDown(e);
        if (Command != null && Command.CanExecute(CommandParameter))
        {
            Command.Execute(CommandParameter);
        }
    }

}
