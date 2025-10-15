using TianWeiToolsPro.Controls;

namespace iPEBGMotionStudio.Controls;


public class Connector : BindableControl
{

    public Guid Id
    {
        get => (Guid)GetValue(IdProperty);
        set => SetValue(IdProperty, value);
    }

    // Using a DependencyProperty as the backing store for Id.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty IdProperty =
        DependencyProperty.Register("Id", typeof(Guid), typeof(Connector));


    public Guid SourceId
    {
        get => (Guid)GetValue(SourceIdProperty);
        set => SetValue(SourceIdProperty, value);
    }

    // Using a DependencyProperty as the backing store for SourceId.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty SourceIdProperty =
        DependencyProperty.Register("SourceId", typeof(Guid), typeof(Connector));



    public ParaTypes ParaType
    {
        get => (ParaTypes)GetValue(ParaTypeProperty);
        set => SetValue(ParaTypeProperty, value);
    }

    // Using a DependencyProperty as the backing store for ParaType.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty ParaTypeProperty =
        DependencyProperty.Register("ParaType", typeof(ParaTypes), typeof(Connector));


    public bool IsInput { get; set; }

    public ConnectorOrientation Orientation
    {
        get => (ConnectorOrientation)GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    // Using a DependencyProperty as the backing store for Orientation.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty OrientationProperty =
        DependencyProperty.Register("Orientation", typeof(ConnectorOrientation), typeof(Connector));


    // center position of this Connector relative to the DesignerCanvas
    private Point position;
    public Point Position
    {
        get => position;
        set => SetProperty(ref position, value);
    }


    public Connector()
    {

    }

    internal ConnectorInfo GetInfo()
    {
        var info = new ConnectorInfo
        {
            IsInput = IsInput,
            Orientation = Orientation,
            Position = Position
        };
        return info;
    }


}

// provides compact info about a connector; used for the 
// routing algorithm, instead of hand over a full fledged Connector
internal struct ConnectorInfo
{
    public Point Position { get; set; }
    public ConnectorOrientation Orientation { get; set; }
    public bool IsInput { get; set; }
}

public enum ConnectorOrientation
{
    None,
    Left,
    Top,
    Right,
    Bottom
}
