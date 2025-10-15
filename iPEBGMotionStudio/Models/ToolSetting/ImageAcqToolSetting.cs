using ProtoBuf;

namespace iPEBGMotionStudio.Models.ToolSetting;

[ProtoContract]
public class ImageAcqToolSetting : ToolSetting
{
    [ProtoMember(1)]
    public ImageSources Source;

    [ProtoMember(2)]
    public string CameraName;

    [ProtoMember(3)]
    public string ImageDirectory;

    [ProtoMember(4)]
    public string ImageName;

    [ProtoMember(5)]
    public bool IsToGrayImg;

    public ImageAcqToolSetting()
    {

    }
}
