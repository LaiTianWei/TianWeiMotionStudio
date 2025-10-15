using PropertyChanged;

namespace iPEBGMotionStudio.ViewModels;

[AddINotifyPropertyChangedInterface]
public class ConnectionViewModel
{
    public ConnectorViewModel Input { get; set; } = default!;

    public ConnectorViewModel Output { get; set; } = default!;

    public ConnectionViewModel()
    {

    }

    public ConnectionViewModel(ConnectorViewModel input, ConnectorViewModel output)
    {
        Input = input;
        Output = output;
    }
}
