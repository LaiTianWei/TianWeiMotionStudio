using PropertyChanged;

namespace iPEBGMotionStudio.ViewModels;

[AddINotifyPropertyChangedInterface]
public class Connection
{
    public Connector Input { get; set; } = default!;

    public Connector Output { get; set; } = default!;

    public Connection()
    {

    }

    public Connection(Connector input, Connector output)
    {
        Input = input;
        Output = output;
    }
}
