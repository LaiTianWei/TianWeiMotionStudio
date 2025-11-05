namespace iPEBGMotionStudio.Extensions;

public static class VisionToolsExtensions
{
    public static Rect GetBoundingBox(this IEnumerable<WorkBase> nodes, double padding = 0, int gridCellSize = 15)
    {
        double minX = double.MaxValue;
        double minY = double.MaxValue;

        double maxX = double.MinValue;
        double maxY = double.MinValue;

        const int width = 200; //node.Width
        const int height = 100; //node.Height

        foreach (WorkBase node in nodes)
        {
            if (node.Location.X < minX)
            {
                minX = node.Location.X;
            }

            if (node.Location.Y < minY)
            {
                minY = node.Location.Y;
            }

            double sizeX = node.Location.X + width;
            if (sizeX > maxX)
            {
                maxX = sizeX;
            }

            double sizeY = node.Location.Y + height;
            if (sizeY > maxY)
            {
                maxY = sizeY;
            }
        }

        var result = new Rect(minX - padding, minY - padding, maxX - minX + padding * 2, maxY - minY + padding * 2);
        result.X = (int)result.X / gridCellSize * gridCellSize;
        result.Y = (int)result.Y / gridCellSize * gridCellSize;
        return result;
    }

    public static bool IsZero(this Rect rect)
    {
        return rect.X == 0 && rect.Y == 0 && rect.Width == 0 && rect.Height == 0;
    }

    public static bool IsZero(this Size size)
    {
        return size.Width <= 0 || size.Height <= 0;
    }

    /// <summary> Wraps a value within a specified range.</summary>
    public static double WrapToRange(this double value, double min, double max)
    {
        double range = max - min;
        value = (value - min) % range;

        return value < 0 ? value + range + min : value + min;
    }

    public static double Clamp(this double value, double min, double max)
    {
        if (value < min)
        {
            return min;
        }
        else if (value > max)
        {
            return max;
        }

        return value;
    }
}