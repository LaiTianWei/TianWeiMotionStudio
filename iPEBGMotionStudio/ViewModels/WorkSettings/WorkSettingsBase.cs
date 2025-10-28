using PropertyChanged;
using ProtoBuf;

namespace iPEBGMotionStudio.ViewModels;

[ProtoContract]
[ProtoInclude(1, typeof(WorkDelaySettings))]
[ProtoInclude(2, typeof(SingleAxisMotionSettings))]
//[ProtoInclude(3, typeof(FindCircleToolSetting))]
[AddINotifyPropertyChangedInterface]
public abstract class WorkSettingsBase
{

}
