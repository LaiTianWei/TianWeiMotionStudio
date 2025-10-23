using PropertyChanged;

namespace iPEBGMotionStudio.ViewModels;

[AddINotifyPropertyChangedInterface]
public class Connection
{
    public ConnectorViewModel Input { get; set; } = default!;

    public ConnectorViewModel Output { get; set; } = default!;

    public Connection()
    {

    }

    public Connection(ConnectorViewModel input, ConnectorViewModel output)
    {
        Input = input;
        Output = output;
    }
}
