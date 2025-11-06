using PropertyChanged;
using ProtoBuf;

namespace iPEBGMotionStudio.ViewModels;

[ProtoContract]
[ProtoInclude(1, typeof(WorkConditionSettings))]
[ProtoInclude(2, typeof(WorkCycleSettings))]
[ProtoInclude(3, typeof(WorkDelaySettings))]
[ProtoInclude(4, typeof(SingleAxisMotionSettings))]
[AddINotifyPropertyChangedInterface]
public abstract class WorkSettingsBase
{

}
