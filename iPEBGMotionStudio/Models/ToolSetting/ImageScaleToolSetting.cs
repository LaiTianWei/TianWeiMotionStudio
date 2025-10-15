namespace iPEBGMotionStudio.Models.ToolSetting;

[Serializable]
public class ImageScaleToolSetting : ToolSetting
{
    public double Mult { get; set; } = 1;

    public double Add { get; set; } = 0;
}
