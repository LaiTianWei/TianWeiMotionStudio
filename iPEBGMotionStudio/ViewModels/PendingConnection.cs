using PropertyChanged;

namespace iPEBGMotionStudio.ViewModels;

[AddINotifyPropertyChangedInterface]
public class PendingConnection
{
    public ConnectorViewModelBase Source { get; set; }

    public ConnectorViewModelBase Target { get; set; }

    public bool IsVisible { get; set; }

    public Point TargetLocation { get; set; }
}
