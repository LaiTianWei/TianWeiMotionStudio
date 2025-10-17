using PropertyChanged;

namespace iPEBGMotionStudio.ViewModels;

[AddINotifyPropertyChangedInterface]
public class PendingConnection
{
    public Connector Source { get; set; }

    public Connector Target { get; set; }

    public bool IsVisible { get; set; }

    public Point TargetLocation { get; set; }
}
