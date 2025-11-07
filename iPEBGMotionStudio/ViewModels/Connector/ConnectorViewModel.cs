using Nodify;
using PropertyChanged;
using System.ComponentModel;

namespace iPEBGMotionStudio.ViewModels;



[AddINotifyPropertyChangedInterface]
public abstract class ConnectorViewModel 
{
    public string Id { get; set; } = IdFactory.NewId();
    public string ParentId { get; set; }

    public abstract IoTypes IoType { get; }
    public bool IsConnected { get; set; }

    public Point Anchor 
    { 
        get; 
        set;
    }

    public ConnectorPosition IoPosition { get; set; }

    public bool IsSameTypeWith(ConnectorViewModel other)
    {
        if (other == null)
        {
            return false;
        }

        if (other is FlowInputOutput && this is FlowInputOutput)
        {
            return true;
        }

        if (other is ValueInputOutput && this is ValueInputOutput)
        {
            return true;
        }

        return false;
    }

}
