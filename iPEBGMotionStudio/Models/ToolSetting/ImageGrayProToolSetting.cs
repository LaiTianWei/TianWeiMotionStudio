namespace iPEBGMotionStudio.Models.ToolSetting;

[Serializable]
public class ImageGrayProToolSetting
{
    public string GrayOperation = "腐蚀运算";

    public string MaskShape = "正八边形";

    public byte MaskSize = 3;

    public byte RepeatTimes = 1;
}
