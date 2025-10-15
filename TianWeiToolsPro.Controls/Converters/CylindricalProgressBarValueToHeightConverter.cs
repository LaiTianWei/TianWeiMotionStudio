using System.Globalization;
using System.Windows.Data;

namespace TianWeiToolsPro.Controls.Converters;
public class CylindricalProgressBarValueToHeightConverter : IMultiValueConverter
{
    private static CylindricalProgressBarValueToHeightConverter instance;
    public static CylindricalProgressBarValueToHeightConverter Instance
    {
        get
        {
            instance ??= new CylindricalProgressBarValueToHeightConverter();
            return instance;
        }
    }

    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length < 3)
        {
            return 0;
        }
        double result = 0;
        if (values[0] is double pbValue && values[1] is double acHeight && values[2] is double radiusY)
        {
            result = pbValue == 0 ? 0 : ((acHeight - (radiusY * 2)) * pbValue / 100.0) + (radiusY * 2);
        }
        return result;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new Exception("Not implemented");
    }
}
