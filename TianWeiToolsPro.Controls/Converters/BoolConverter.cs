using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;

namespace TianWeiToolsPro.Controls.Converters;

[ValueConversion(typeof(bool), typeof(bool))]
public sealed class BoolConverter : IValueConverter
{
    public static readonly BoolConverter Default = new();

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return !(bool)value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return !(bool)value;
    }
}
