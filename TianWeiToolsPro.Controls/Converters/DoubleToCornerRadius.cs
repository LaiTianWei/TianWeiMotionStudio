using System.Globalization;
using System.Windows.Data;

namespace TianWeiToolsPro.Controls.Converters;

[ValueConversion(typeof(double), typeof(CornerRadius))]
public sealed class DoubleToCornerRadius : IValueConverter
{
    public static readonly DoubleToCornerRadius Default = new();

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not double dv)
        {
            return new CornerRadius();
        }

        if (parameter is CornerRadius para)
        {
            CornerRadius target = new()
            {
                TopLeft = para.TopLeft * dv,
                TopRight = para.TopRight * dv,
                BottomLeft = para.BottomLeft * dv,
                BottomRight = para.BottomRight * dv,
            };
            return target;
        }
        return new CornerRadius(dv);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not CornerRadius source)
        {
            return double.NaN;
        }

        if (parameter is CornerRadius para)
        {
            return (source.TopLeft * para.TopLeft) +
                (source.TopRight * para.TopRight) +
                (source.BottomLeft * para.BottomLeft) +
                (source.BottomRight * para.BottomRight);
        }
        return source.TopLeft;
    }
}
