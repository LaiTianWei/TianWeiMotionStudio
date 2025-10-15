using System.Collections;
using System.Globalization;
using System.Windows.Data;

namespace TianWeiToolsPro.Controls.Converters;

public class ItemToListConverter : IValueConverter
{
    public static readonly ItemToListConverter Default = new();

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value != null)
        {
            Type argType = value.GetType();
            Type listType = typeof(List<>).MakeGenericType(argType);
            var list = Activator.CreateInstance(listType) as IList;
            list?.Add(value);

            return list;
        }

        return value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
