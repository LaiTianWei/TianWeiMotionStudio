using ProtoBuf;

namespace iPEBGMotionStudio.Models;

[ProtoContract]
public struct Point3d(double x, double y, double z)
{
    [ProtoMember(1)]
    /// <summary>X坐标</summary>
    public double X { get; set; } = x;

    [ProtoMember(2)]
    /// <summary>Y坐标 </summary>
    public double Y { get; set; } = y;

    [ProtoMember(3)]
    /// <summary>Z坐标或者角度 </summary>
    public double Z { get; set; } = z;

    public override readonly string ToString() => $"{X},{Y},{Z}";

}

[Serializable]
public class Point3dList : List<Point3d>
{
    public override string ToString()
    {
        string str = null;
        foreach (Point3d point in this)
        {
            str += $"{point.X},{point.Y}\n";
        }
        return str?.TrimEnd('\n');
    }
}
