using PropertyChanged;

namespace iPEBGMotionStudio.ViewModels;

[AddINotifyPropertyChangedInterface]
public class PendingConnection
{
    public ConnectorViewModel Source { get; set; }

    public ConnectorViewModel Target { get; set; }

    public bool IsVisible { get; set; }

    public Point TargetLocation { get; set; }
}
