using System.Globalization;
using System.Windows.Data;
/* 项目“TianWeiToolsPro (net462)”的未合并的更改
在此之前:
using System.Windows;
在此之后:
using System.Windows.Data;
*/

/* 项目“TianWeiToolsPro (net47)”的未合并的更改
在此之前:
using System.Windows;
在此之后:
using System.Windows.Data;
*/

/* 项目“TianWeiToolsPro (net48)”的未合并的更改
在此之前:
using System.Windows;
在此之后:
using System.Windows.Data;
*/

/* 项目“TianWeiToolsPro (net7.0-windows)”的未合并的更改
在此之前:
using System.Windows;
在此之后:
using System.Windows.Data;
*/

/* 项目“TianWeiToolsPro (net452)”的未合并的更改
在此之前:
using System.Windows;
在此之后:
using System.Windows.Data;
*/


namespace TianWeiToolsPro.Controls.Converters;

[ValueConversion(typeof(Thickness), typeof(double), ParameterType = typeof(ThicknessSideType))]
public class ThicknessToDoubleConverter : IValueConverter
{
    public ThicknessSideType TakeThicknessSide { get; set; } = ThicknessSideType.None;

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is Thickness thickness)
        {
            ThicknessSideType takeThicknessSide = TakeThicknessSide;

            // yes, we can override it with the parameter value
            if (parameter is ThicknessSideType sideType)
            {
                takeThicknessSide = sideType;
            }

            return takeThicknessSide switch
            {
                ThicknessSideType.Left => thickness.Left,
                ThicknessSideType.Top => thickness.Top,
                ThicknessSideType.Right => thickness.Right,
                ThicknessSideType.Bottom => thickness.Bottom,
                _ => default
            };
        }

        return default(double);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return DependencyProperty.UnsetValue;
    }
}