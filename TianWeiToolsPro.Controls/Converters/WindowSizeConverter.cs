using System.Globalization;
using System.Windows.Data;

namespace TianWeiToolsPro.Controls.Converters;

[ValueConversion(typeof(string), typeof(double))]
public sealed class WindowSizeConverter : IValueConverter
{
    public static readonly WindowSizeConverter Default = new();

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (parameter is string str)
        {
            switch (str)
            {
                case "Height":
                    return SystemParameters.WorkArea.Height + 14;
                case "Width":
                    return SystemParameters.WorkArea.Width + 14;
            }
        }
        return value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
