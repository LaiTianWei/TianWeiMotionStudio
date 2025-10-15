using PropertyChanged;

namespace iPEBGMotionStudio.ViewModels;


[AddINotifyPropertyChangedInterface]
public class ViewModelBase
{

    protected virtual void Init()
    {
        InitFields();
        InitProperties();
        InitCommands();
        InitEvents();
    }

    protected virtual void InitFields()
    {

    }

    protected virtual void InitProperties()
    {

    }

    protected virtual void InitCommands()
    {

    }

    protected virtual void InitEvents()
    {

    }

}


[AddINotifyPropertyChangedInterface]
public class PendingToolConnectionViewModel
{
    public ConnectorViewModel Source { get; set; }

    public ConnectorViewModel Target { get; set; }

    public bool IsVisible { get; set; }

    public Point TargetLocation { get; set; }
}
