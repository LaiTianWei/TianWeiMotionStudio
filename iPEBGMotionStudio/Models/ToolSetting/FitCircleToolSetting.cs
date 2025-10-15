namespace iPEBGMotionStudio.Models.ToolSetting;

[Serializable]
public class FitCircleToolSetting : ToolSetting
{

    /// <summary> 显示结果圆 </summary>
    public bool IsDisplayCircle = true;

    /// <summary> 显示结果圆圆心 </summary>
    public bool IsDisplayCircleCenter = true;

    /// <summary> 显示搜索区域 </summary>
    public bool IsShowSearchRegion = true;

    public Point3D InitRelPoint;

    //public HObject Roi;

    //public HObject SearchRegion;

    //public string Algorithm = FitAlgorithms.Atukey;

    //public string BackgroundColor = RegionBackgrounds.Black;

    public byte BinaryThreshold;

    public uint MinGrayGradient = 20;

    public uint MaxGrayGradient = 40;

    public uint MinContourLength = 30;

    public uint MaxContourLength = 1000;

    public double DalitionSize = 1.5;

}
