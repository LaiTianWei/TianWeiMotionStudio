namespace TianWeiToolsPro.Common.Extensions;

public static class MathExtensions
{
    /// <summary> 计算指定数字的绝对值 </summary>
    public static short Abs(this short number)
    {
        return Math.Abs(number);
    }

    /// <summary> 计算指定数字的绝对值 </summary>
    public static int Abs(this int number)
    {
        return Math.Abs(number);
    }

    /// <summary> 计算指定数字的绝对值 </summary>
    public static float Abs(this float number)
    {
        return Math.Abs(number);
    }

    /// <summary> 计算指定数字的绝对值 </summary>
    public static double Abs(this double number)
    {
        return Math.Abs(number);
    }

    /// <summary> 计算指定数字的平方根 </summary>
    public static double Sqrt(this double number)
    {
        return Math.Sqrt(number);
    }

    /// <summary> 计算指定数字的指数次幂 </summary>
    public static double Pow(this double number, double exponent)
    {
        return Math.Pow(number, exponent);
    }

    /// <summary> 四舍五入到指定小数位数 </summary>
    public static double Round(this double number, int digits)
    {
        return Math.Round(number, digits);
    }

    /// <summary> 将值限制在指定范围内 </summary>
    public static double Clamp(this double value, double min, double max)
    {
        return Math.Max(min, Math.Min(max, value));
    }

    /// <summary> 将角度转换为弧度 </summary>
    public static double ToRadians(this double degrees)
    {
        return degrees * Math.PI / 180.0;
    }


    /// <summary> 将弧度转换为角度 </summary>
    public static double ToDegrees(this double radians)
    {
        return radians * 180.0 / Math.PI;
    }

    /// <summary>返回指定角度的正弦值，角度以度为单位 </summary>
    public static double Sin(this double angleInDegrees)
    {
        return Math.Sin(angleInDegrees.ToRadians());
    }

    /// <summary>返回指定角度的余弦值，角度以度为单位 </summary>
    public static double Cos(this double angleInDegrees)
    {
        return Math.Cos(angleInDegrees.ToRadians());
    }


    /// <summary>返回指定角度的正切值，角度以度为单位 </summary>
    public static double Tan(this double angleInDegrees)
    {
        return Math.Tan(angleInDegrees.ToRadians());
    }


    /// <summary> 返回指定数字的反正弦值，结果以度为单位表示 </summary>
    public static double Asin(this double value)
    {
        return Math.Asin(value).ToDegrees();
    }


    /// <summary> 返回指定数字的反余弦值，结果以度为单位表示 </summary>
    public static double Acos(this double value)
    {
        return Math.Acos(value).ToDegrees();
    }

    /// <summary> 返回指定数字的反正切值，结果以度为单位表示 </summary>
    public static double Atan(this double value)
    {
        return Math.Atan(value).ToDegrees();
    }

    /// <summary> 返回 y/x 的反正切值，结果以度为单位表示 </summary>
    public static double Atan2(this double y, double x)
    {
        return Math.Atan2(y, x).ToDegrees();
    }


    /// <summary>返回两个数的平方根 </summary>
    public static double Hypot(this double x, double y)
    {
        return Math.Sqrt(x * x + y * y);
    }


    /// <summary> 计算两个整数的最大公约数 </summary>
    public static int GCD(this int a, int b)
    {
        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return Math.Abs(a);
    }
}
