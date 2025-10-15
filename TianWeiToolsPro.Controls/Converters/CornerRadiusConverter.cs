using System.Globalization;
using System.Windows.Data;

namespace TianWeiToolsPro.Controls.Converters;

[ValueConversion(typeof(CornerRadius), typeof(CornerRadius))]
public class CornerRadiusConverter : IValueConverter
{

    private static CornerRadiusConverter instance;
    public static CornerRadiusConverter Instance
    {
        get
        {
            instance ??= new CornerRadiusConverter();
            return instance;
        }
    }

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is CornerRadius radius && parameter is CornerRadius radius1)
        {
            CornerRadius radius2 = new()
            {
                TopLeft = radius.TopLeft * radius1.TopLeft,
                TopRight = radius.TopRight * radius1.TopRight,
                BottomLeft = radius.BottomLeft * radius1.BottomLeft,
                BottomRight = radius.BottomRight * radius1.BottomRight
            };
            return radius2;
        }

        return null;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
