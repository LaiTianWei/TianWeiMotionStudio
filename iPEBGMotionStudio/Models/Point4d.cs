using ProtoBuf;

namespace iPEBGMotionStudio.Models;

[ProtoContract]
public struct Point4d(double x, double y, double z, double a)
{
    [ProtoMember(1)]
    /// <summary>X坐标</summary>
    public double X { get; set; } = x;

    [ProtoMember(2)]
    /// <summary>Y坐标 </summary>
    public double Y { get; set; } = y;

    [ProtoMember(3)]
    /// <summary>Z坐标</summary>
    public double Z { get; set; } = z;

    [ProtoMember(4)]
    /// <summary>角度 </summary>
    public double A { get; set; } = a;

    public override readonly string ToString() => $"{X},{Y},{Z},{A}°";

}

[Serializable]
public class Point4dList : List<Point4d>
{
    public override string ToString()
    {
        string str = null;
        foreach (Point4d point in this)
        {
            str += $"{point.X},{point.Y}\n";
        }
        return str?.TrimEnd('\n');
    }
}
