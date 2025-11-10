using System.Collections.ObjectModel;

namespace iPEBGMotionStudio.ViewModels;

/// <summary>
/// WorkSwitch 的设置类
/// </summary>
public class WorkSwitchSettings : WorkSettingsBase
{
    /// <summary>
    /// 用于匹配的 Case 列表
    /// </summary>
    public ObservableCollection<string> Cases { get; set; } = [];


    public static ParaTypes[] ParaTypeSources { get; } =
    [
        ParaTypes.Byte,
        ParaTypes.Short,
        ParaTypes.Int,
        ParaTypes.Long,
        ParaTypes.String,
    ];


    private ParaTypes paraType = ParaTypes.String;
    public ParaTypes ParaType
    {
        get => paraType;
        set
        {
            if (paraType == value)
            {
                return;
            }
            paraType = value;
            // 当 ParaType 变化时，可以在这里添加额外的逻辑（如果需要）
        }
    }
}