using PropertyChanged;

namespace iPEBGMotionStudio.ViewModels;

[AddINotifyPropertyChangedInterface]
public class Connection
{
    public ConnectorViewModelBase Input { get; set; } = default!;

    public ConnectorViewModelBase Output { get; set; } = default!;

    public Connection()
    {

    }

    public Connection(ConnectorViewModelBase input, ConnectorViewModelBase output)
    {
        Input = input;
        Output = output;
    }
}
