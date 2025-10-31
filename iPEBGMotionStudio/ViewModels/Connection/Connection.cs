using PropertyChanged;
using System.Windows.Media;

namespace iPEBGMotionStudio.ViewModels;

[AddINotifyPropertyChangedInterface]
public abstract class Connection
{
    private static readonly Random random = new();

    public Brush Stroke { get; set; }

    public ConnectorViewModel Source { get; set; } = default!;

    public ConnectorViewModel Target { get; set; } = default!;

    public bool IsFlowConnection => this is FlowTransition;

    public bool IsActive { get; set; }


    /// <summary> Generate a random color for the connection stroke </summary>
    protected void GenerateStroke()
    {

        Color color = Color.FromRgb(
            (byte)random.Next(100, 256),
            (byte)random.Next(100, 256),
            (byte)random.Next(100, 256));
        Stroke = new SolidColorBrush(color);
        Stroke.Freeze();
    }
}
