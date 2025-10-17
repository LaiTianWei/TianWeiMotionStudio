using System.Windows.Controls;

namespace TianWeiToolsPro.Controls;

public class TabItemEx : TabItem
{
    public static readonly DependencyProperty CornerRadiusProperty;

    public static readonly DependencyProperty HeaderMarginProperty;

    public static readonly DependencyProperty HeaderHorizontalAlignmentProperty;

    public static readonly DependencyProperty HeaderVerticalAlignmentProperty;

    public static readonly DependencyProperty MouseOverBrushProperty;

    public static readonly DependencyProperty SelectedBrushProperty;

    public CornerRadius CornerRadius
    {
        get
        {
            return (CornerRadius)GetValue(CornerRadiusProperty);
        }
        set
        {
            SetValue(CornerRadiusProperty, value);
        }
    }

    public Thickness HeaderMargin
    {
        get
        {
            return (Thickness)GetValue(HeaderMarginProperty);
        }
        set
        {
            SetValue(HeaderMarginProperty, value);
        }
    }

    public HorizontalAlignment HeaderHorizontalAlignment
    {
        get
        {
            return (HorizontalAlignment)GetValue(HeaderHorizontalAlignmentProperty);
        }
        set
        {
            SetValue(HeaderHorizontalAlignmentProperty, value);
        }
    }

    public VerticalAlignment HeaderVerticalAlignment
    {
        get
        {
            return (VerticalAlignment)GetValue(HeaderVerticalAlignmentProperty);
        }
        set
        {
            SetValue(HeaderVerticalAlignmentProperty, value);
        }
    }

    public Brush MouseOverBrush
    {
        get
        {
            return (Brush)GetValue(MouseOverBrushProperty);
        }
        set
        {
            SetValue(MouseOverBrushProperty, value);
        }
    }

    public Brush SelectedBrush
    {
        get
        {
            return (Brush)GetValue(SelectedBrushProperty);
        }
        set
        {
            SetValue(SelectedBrushProperty, value);
        }
    }

    static TabItemEx()
    {
        CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(TabItemEx));
        HeaderMarginProperty = DependencyProperty.Register("HeaderMargin", typeof(Thickness), typeof(TabItemEx));
        HeaderHorizontalAlignmentProperty = DependencyProperty.Register("HeaderHorizontalAlignment", typeof(HorizontalAlignment), typeof(TabItemEx));
        HeaderVerticalAlignmentProperty = DependencyProperty.Register("HeaderVerticalAlignment", typeof(VerticalAlignment), typeof(TabItemEx));
        MouseOverBrushProperty = DependencyProperty.Register("MouseOverBrush", typeof(Brush), typeof(TabItemEx));
        SelectedBrushProperty = DependencyProperty.Register("SelectedBrush", typeof(Brush), typeof(TabItemEx));
        FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(TabItemEx), new FrameworkPropertyMetadata(typeof(TabItemEx)));
    }
}
