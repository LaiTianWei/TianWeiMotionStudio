namespace TianWeiToolsPro.Common.Extensions;
public static class StringExtension
{
    public static bool IsNullOrEmpty(this string value)
    {
        return string.IsNullOrEmpty(value);
    }


    public static bool IsNullOrWhiteSpace(this string value)
    {
        return string.IsNullOrWhiteSpace(value);
    }


    public static string Join(this IEnumerable<string> values, string separator)
    {
        return string.Join(separator, values);
    }
}
