using ProtoBuf;

namespace iPEBGMotionStudio.Models.ToolSetting;

[ProtoContract]
public class FindCircleToolSetting : ToolSetting
{
    [ProtoMember(1)]
    /// <summary> 显示卡尺 </summary>
    public bool IsDisplayCaliper = true;

    [ProtoMember(2)]
    /// <summary> 显示特征点</summary>
    public bool IsDisplayFeature = true;

    [ProtoMember(3)]
    /// <summary> 显示结果圆 </summary>
    public bool IsDisplayCircle = true;

    [ProtoMember(4)]
    /// <summary> 显示结果圆圆心 </summary>
    public bool IsDisplayCircleCenter = true;

    [ProtoMember(5)]
    /// <summary>匹配允许最小的分数 </summary>
    public double MinScore = 0.8;

    [ProtoMember(6)]
    /// <summary>卡尽长度 </summary>
    public int CaliperLength = 10;

    [ProtoMember(7)]
    /// <summary>卡尽宽度 </summary>
    public int CaliperWidth = 5;

    [ProtoMember(8)]
    /// <summary>卡尺数量 </summary>
    public int CaliperNumber = 30;

    [ProtoMember(9)]
    /// <summary>边缘最小对比度 </summary>
    public int MinContrast = 6;

    //[ProtoMember(10)]
    ///// <summary>边缘极性 </summary>
    //public string Polarity = EdgePolarities.Uniform;

    [ProtoMember(11)]
    /// <summary> 初始圆形卡尺三维：中心点坐标及半径</summary>
    public Point3D InitCirclePosition = new(150, 150, 50);

    [ProtoMember(12)]
    /// <summary> 预期圆形卡尺三维：中心点坐标及半径</summary>
    public Point3D ExpCirclePosition = new(150, 150, 50);

    [ProtoMember(13)]
    /// <summary> 初始相对点 </summary>
    public Point3D InitRelaPoint = new();
}
