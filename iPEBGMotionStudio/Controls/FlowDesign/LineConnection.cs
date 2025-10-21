using Nodify;
using System.Windows.Media;

namespace iPEBGMotionStudio.Controls;

public class LineConnection : BaseConnection
{
    private readonly StreamGeometry geometry = new()
    {
        FillRule = FillRule.EvenOdd
    };


    public ConnectorOrientation SourceDirection
    {
        get => (ConnectorOrientation)GetValue(SourceDirectionProperty);
        set => SetValue(SourceDirectionProperty, value);
    }

    // Using a DependencyProperty as the backing store for SourceDirection.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty SourceDirectionProperty =
        DependencyProperty.Register("SourceDirection", typeof(ConnectorOrientation), typeof(LineConnection), new PropertyMetadata(ConnectorOrientation.Right));



    public ConnectorOrientation TargetDirection
    {
        get => (ConnectorOrientation)GetValue(TargetDirectionProperty);
        set => SetValue(TargetDirectionProperty, value);
    }

    // Using a DependencyProperty as the backing store for TargetDirection.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty TargetDirectionProperty =
        DependencyProperty.Register("TargetDirection", typeof(ConnectorOrientation), typeof(LineConnection), new PropertyMetadata(ConnectorOrientation.Left));




    static LineConnection()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(LineConnection), new FrameworkPropertyMetadata(typeof(LineConnection)));
    }

    protected override ((Point ArrowStartSource, Point ArrowStartTarget), (Point ArrowEndSource, Point ArrowEndTarget)) DrawLineGeometry(StreamGeometryContext context, Point source, Point target)
    {

        var sourceInfo = new ConnectorInfo()
        {
            IsInput = false,
            Position = source,
            Orientation = SourceDirection,
        };

        var targetInfo = new ConnectorInfo()
        {
            IsInput = true,
            Position = target,
            Orientation = TargetDirection,
        };


        double direction = Direction == ConnectionDirection.Forward ? 1d : -1d;
        var spacing = new Vector(Spacing * direction, 0d);
        var arrowOffset = new Vector(ArrowSize.Width * direction, 0d);
        Point endPoint = Spacing > 0 ? target - arrowOffset : target;


        List<Point> points = PathFinder.GetConnectionLine(sourceInfo, targetInfo, true);

        context.BeginFigure(source, false, false);

        for (int i = 1; i < points.Count - 1; i++)
        {
            context.LineTo(points[i], true, true);
        }

        context.LineTo(target, true, true);

        return ((target, source), (source, target));
    }


    protected override Geometry DefiningGeometry
    {
        get
        {
            using (StreamGeometryContext context = geometry.Open())
            {
                (Vector sourceOffset, Vector targetOffset) = GetOffset();

                //ConnectionDirection.Forward 方向向右，起始方向
                double direction = Direction == ConnectionDirection.Forward ? 1d : -1d;
                Point source = Source + (sourceOffset * direction);
                Point target = Target + targetOffset;

                ((Point ArrowStartSource, Point ArrowStartTarget) arrowStart, (Point ArrowEndSource, Point ArrowEndTarget) arrowEnd) = DrawLineGeometry(context, source, target);

                if (ArrowSize.Width != 0d && ArrowSize.Height != 0d)
                {
                    ConnectionDirection reverseDirection = Direction == ConnectionDirection.Forward ? ConnectionDirection.Backward : ConnectionDirection.Forward;
                    switch (ArrowEnds)
                    {
                        case ArrowHeadEnds.Start:
                            DrawArrowGeometry(context, arrowStart.ArrowStartSource, arrowStart.ArrowStartTarget, reverseDirection, ArrowShape);
                            break;
                        case ArrowHeadEnds.End:
                            DrawArrowGeometry(context, arrowEnd.ArrowEndSource, arrowEnd.ArrowEndTarget, Direction, ArrowShape);
                            break;
                        case ArrowHeadEnds.Both:
                            DrawArrowGeometry(context, arrowEnd.ArrowEndSource, arrowEnd.ArrowEndTarget, Direction, ArrowShape);
                            DrawArrowGeometry(context, arrowStart.ArrowStartSource, arrowStart.ArrowStartTarget, reverseDirection, ArrowShape);
                            break;
                        case ArrowHeadEnds.None:
                        default:
                            break;
                    }
                }
            }

            return geometry;
        }
    }

}