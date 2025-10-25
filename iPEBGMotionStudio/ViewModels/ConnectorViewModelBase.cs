using PropertyChanged;

namespace iPEBGMotionStudio.ViewModels;

[AddINotifyPropertyChangedInterface]
public abstract class ConnectorViewModelBase
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SourceId { get; set; }
    public Guid ParentId { get; set; }
    public string ParaName { get; set; }

    /// <summary> 获取参数的类型。 </summary>
    public abstract ParaTypes ParaType { get; }

    /// <summary>
    /// 以 object 形式获取或设置值，主要用于数据绑定。
    /// </summary>
    public abstract object ValueAsObject { get; set; }

    public bool IsInput { get; set; }
    public bool IsConnected { get; set; }
    public Point Anchor { get; set; }


    public NodifyObservableCollection<ConnectorViewModelBase> Observers { get; } = [];

    /// <summary>
    /// 检查另一个连接器是否与此连接器类型兼容。
    /// </summary>
    public bool IsCompatibleWith(ConnectorViewModelBase other)
    {
        // 类型相同，且一个是输入，另一个是输出
        return other != null && ParaType == other.ParaType && IsInput != other.IsInput;
    }

    /// <summary>
    /// 将值重置为其类型的默认值。
    /// </summary>
    public abstract void SetDefaultValue();

}