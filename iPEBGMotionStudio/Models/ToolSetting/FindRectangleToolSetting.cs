namespace iPEBGMotionStudio.Models.ToolSetting;

[Serializable]
public class FindRectangleToolSetting : ToolSetting
{
    /// <summary> 显示卡尺 </summary>
    public bool IsDisplayCaliper = true;

    /// <summary> 显示特征点</summary>
    public bool IsDisplayFeature = true;

    /// <summary> 显示结果圆 </summary>
    public bool IsDisplayRect = false;

    /// <summary> 显示结果圆圆心 </summary>
    public bool IsDisplayRectCenter = true;

    /// <summary>匹配允许最小的分数 </summary>
    public double MinScore = 0.8;

    /// <summary>卡尽长度 </summary>
    public int CaliperLength = 10;

    /// <summary>卡尽宽度 </summary>
    public int CaliperWidth = 5;

    /// <summary>卡尺数量 </summary>
    public int CaliperNumber = 30;

    /// <summary>边缘最小对比度 </summary>
    public int MinContrast = 30;

    //public string Polarity = EdgePolarities.Uniform;

    /// <summary> 初始矩形卡尺三维：中心点坐标及角度</summary>
    public Point3D InitRectRCA;

    /// <summary> 预期矩形卡尺三维：中心点坐标及角度</summary>
    public Point3D ExpRectRCA = new(200, 200, 0);

    /// <summary> 预期矩形卡尺大小，长宽的一半</summary>
    public Point2D ExpRectSize = new(100, 50);

    /// <summary> 初始的相对点，记录下来用于运行时的仿射变换调用</summary>
    public Point3D InitRelaPoint;
}
