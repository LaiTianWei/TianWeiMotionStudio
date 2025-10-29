using ProtoBuf;

namespace iPEBGMotionStudio.Models;

[ProtoContract]
public struct Point2d(double x, double y)
{
    [ProtoMember(1)]
    /// <summary>行：等效于纵坐标 </summary>
    public double X { get; set; } = x;

    [ProtoMember(2)]
    /// <summary>列：等效于横坐标 </summary>
    public double Y { get; set; } = y;

    public override readonly string ToString() => $"({X},{Y})";
}

