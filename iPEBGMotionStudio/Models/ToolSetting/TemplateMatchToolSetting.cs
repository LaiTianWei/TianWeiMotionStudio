using ProtoBuf;

namespace iPEBGMotionStudio.Models.ToolSetting;

[ProtoContract]
public class TemplateMatchToolSetting : ToolSetting
{
    //public HTuple ModelHandle = -1;

    //public HObject StandardImage = null;

    ////模板区域
    //public HObject TotalRegion = null;

    [ProtoMember(15)]
    public string RootPath;

    [ProtoMember(1)]
    public string ModelFileName = "Model.shm";

    [ProtoMember(2)]
    public string StandardImageFileName = "StandardImage.png";

    //模板区域
    [ProtoMember(3)]
    public string TotalRegionFileName = "TotalRegion.hobj";

    //[ProtoMember(4)]
    ///// <summary>匹配模式 </summary>
    //public MatchModes MathcMode;

    [ProtoMember(5)]
    /// <summary>是否显示模板 </summary>
    public bool IsShowTemplate = true;

    [ProtoMember(6)]
    /// <summary>是否显示中心十字架 </summary>
    public bool IsShowCross = true;

    [ProtoMember(7)]
    /// <summary>是否显示特征 </summary>
    public bool IsShowFeature = true;

    [ProtoMember(8)]
    /// <summary>匹配允许最小的缩放 </summary>
    public double MinScale = 0.8;

    [ProtoMember(9)]
    /// <summary>匹配允许最大的缩放 </summary>
    public double MaxScale = 1.2;

    [ProtoMember(10)]
    /// <summary>匹配允许最小的分数 </summary>
    public double MinScore = 0.5;

    [ProtoMember(11)]
    /// <summary>匹配搜索的起始角度</summary>
    public double StartAngle = 0;

    [ProtoMember(12)]
    /// <summary>匹配搜索的角度范围 </summary>
    public double AngleRange = 360;

    [ProtoMember(13)]
    public double MaxOverlap = 0.5;

    [ProtoMember(14)]
    /// <summary>匹配极性 </summary>
    public string Polarity = "use_polarity";

}
