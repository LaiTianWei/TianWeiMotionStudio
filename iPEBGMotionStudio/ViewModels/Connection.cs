using PropertyChanged;
using System.Windows.Media;

namespace iPEBGMotionStudio.ViewModels;

[AddINotifyPropertyChangedInterface]
public class Connection
{
    private static readonly Random random = new();

    public Brush Stroke { get; set; }

    public ConnectorViewModelBase Input { get; set; } = default!;

    public ConnectorViewModelBase Output { get; set; } = default!;

    public Connection()
    {

    }

    public Connection(ConnectorViewModelBase input, ConnectorViewModelBase output)
    {
        Input = input;
        Output = output;
        // Generate a random color for the connection stroke
        Color color=Color.FromRgb(
            (byte)random.Next(100, 256),
            (byte)random.Next(100, 256),
            (byte)random.Next(100, 256));
        Stroke = new SolidColorBrush(color);
        Stroke.Freeze();

    }
}
