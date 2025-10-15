using System.Globalization;
using System.Windows.Data;

namespace TianWeiToolsPro.Controls.Converters;

public class MultiConverter : IMultiValueConverter
{
    private static MultiConverter instance;
    public static MultiConverter Instance
    {
        get
        {
            instance ??= new MultiConverter();
            return instance;
        }
    }

    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        double result = 1.0;
        foreach (object obj in values)
        {
            if (obj is double value)
            {
                result *= value;
            }
        }
        return result;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new Exception("Not implemented");
    }
}
