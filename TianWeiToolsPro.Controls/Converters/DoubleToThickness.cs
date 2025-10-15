using System.Globalization;

namespace TianWeiToolsPro.Controls.Converters;
public class DoubleToThickness
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not double dv)
        {
            return new Thickness();
        }

        if (parameter is Thickness thickness)
        {
            Thickness thickness1 = new()
            {
                Top = thickness.Top * dv,
                Left = thickness.Left * dv,
                Bottom = thickness.Bottom * dv,
                Right = thickness.Right * dv,
            };
            return thickness1;
        }
        return new Thickness(dv);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not Thickness thickness)
        {
            return double.NaN;
        }

        if (parameter is Thickness thickness1)
        {
            return (thickness.Top * thickness1.Top) +
                (thickness.Left * thickness1.Left) +
                (thickness.Right * thickness1.Right) +
                (thickness.Bottom * thickness1.Bottom);
        }
        return thickness.Left;
    }
}
