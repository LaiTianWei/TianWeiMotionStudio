using Nodify;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Media;

namespace iPEBGMotionStudio.Controls;

public class StepConnectionEx : LineConnection
{
    public static readonly DependencyProperty SourcePositionProperty = DependencyProperty.Register(nameof(SourcePosition), typeof(ConnectorPosition), typeof(StepConnectionEx), new FrameworkPropertyMetadata(ConnectorPosition.Right, FrameworkPropertyMetadataOptions.AffectsRender, OnConnectorPositionChanged));
    public static readonly DependencyProperty TargetPositionProperty = DependencyProperty.Register(nameof(TargetPosition), typeof(ConnectorPosition), typeof(StepConnectionEx), new FrameworkPropertyMetadata(ConnectorPosition.Left, FrameworkPropertyMetadataOptions.AffectsRender, OnConnectorPositionChanged));

    private static void OnConnectorPositionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var connection = (StepConnectionEx)d;
        connection.CoerceValue(DirectionProperty);
        connection.CoerceValue(SourceOrientationProperty);
        connection.CoerceValue(TargetOrientationProperty);
    }

    static StepConnectionEx()
    {
        SourceOrientationProperty.OverrideMetadata(typeof(StepConnectionEx), new FrameworkPropertyMetadata(Orientation.Horizontal, null, CoerceSourceOrientation));
        TargetOrientationProperty.OverrideMetadata(typeof(StepConnectionEx), new FrameworkPropertyMetadata(Orientation.Horizontal, null, CoerceTargetOrientation));
        DirectionProperty.OverrideMetadata(typeof(StepConnectionEx), new FrameworkPropertyMetadata(ConnectionDirection.Forward, null, CoerceConnectionDirection));
        NodifyEditor.CuttingConnectionTypes.Add(typeof(StepConnectionEx));
    }

    private static object CoerceSourceOrientation(DependencyObject d, object baseValue)
    {
        var connection = (StepConnectionEx)d;
        return connection.SourcePosition == ConnectorPosition.Left || connection.SourcePosition == ConnectorPosition.Right
            ? Orientation.Horizontal
            : Orientation.Vertical;
    }

    private static object CoerceTargetOrientation(DependencyObject d, object baseValue)
    {
        var connection = (StepConnectionEx)d;
        return connection.TargetPosition == ConnectorPosition.Left || connection.TargetPosition == ConnectorPosition.Right
            ? Orientation.Horizontal
            : Orientation.Vertical;
    }

    private static object CoerceConnectionDirection(DependencyObject d, object baseValue)
    {
        var connection = (StepConnectionEx)d;
        return connection.TargetPosition == ConnectorPosition.Left || connection.TargetPosition == ConnectorPosition.Top
           ? ConnectionDirection.Forward
           : ConnectionDirection.Backward;
    }

    /// <summary>
    /// Gets or sets the position of the source connector.
    /// </summary>
    public ConnectorPosition SourcePosition
    {
        get => (ConnectorPosition)GetValue(SourcePositionProperty);
        set => SetValue(SourcePositionProperty, value);
    }

    /// <summary>
    /// Gets or sets the position of the target connector.
    /// </summary>
    public ConnectorPosition TargetPosition
    {
        get => (ConnectorPosition)GetValue(TargetPositionProperty);
        set => SetValue(TargetPositionProperty, value);
    }


    protected override (Vector SourceOffset, Vector TargetOffset) GetOffset()
    {
        Vector delta2 = Target - Source;
        Vector delta3 = Source - Target;
        double num = ((Direction == ConnectionDirection.Forward) ? 1.0 : (-1.0));
        double sourceNum = SourcePosition == TargetPosition ? -num : num;
        Vector item = GetOffset(SourceOffsetMode, delta2, SourceOffset, sourceNum);
        Vector item2 = GetOffset(TargetOffsetMode, delta3, TargetOffset, 0.0 - num);
        if (SourceOrientation == Orientation.Vertical)
        {
            ref Vector reference = ref item;
            double y = item.Y;
            double x = item.X;
            item.X = y;
            reference.Y = x;
        }

        if (TargetOrientation == Orientation.Vertical)
        {
            ref Vector reference = ref item2;
            double x = item2.Y;
            double y = item2.X;
            item2.X = x;
            reference.Y = y;
        }

        return (SourceOffset: item, TargetOffset: item2);

        static Vector GetCircleModeOffset(Vector delta, Size offset)
        {
            if (delta.LengthSquared > 0.0)
            {
                delta.Normalize();
            }

            return new Vector(delta.X * offset.Width, delta.Y * offset.Height);
        }

        static Vector GetEdgeModeOffset(Vector delta, Size offset)
        {
            double x3 = Math.Min(Math.Abs(delta.X) / 2.0, offset.Width) * (double)Math.Sign(delta.X);
            double y3 = Math.Min(Math.Abs(delta.Y) / 2.0, offset.Height) * (double)Math.Sign(delta.Y);
            return new Vector(x3, y3);
        }

        static Vector GetOffset(ConnectionOffsetMode mode, Vector delta, Size currentOffset, double arrowDirection)
        {
            return mode switch
            {
                ConnectionOffsetMode.Rectangle => GetRectangleModeOffset(delta, currentOffset),
                ConnectionOffsetMode.Circle => GetCircleModeOffset(delta, currentOffset),
                ConnectionOffsetMode.Edge => GetEdgeModeOffset(delta, currentOffset),
                ConnectionOffsetMode.Static => GetStaticModeOffset(arrowDirection, currentOffset),
                ConnectionOffsetMode.None => ZeroVector,
                _ => throw new NotImplementedException(),
            };
        }

        static Vector GetRectangleModeOffset(Vector delta, Size offset)
        {
            if (delta.LengthSquared > 0.0)
            {
                delta.Normalize();
            }

            double a = Math.Atan2(delta.Y, delta.X);
            Vector result = default(Vector);
            if (offset.Width * 2.0 * Math.Abs(delta.Y) < offset.Height * 2.0 * Math.Abs(delta.X))
            {
                result.X = (double)Math.Sign(delta.X) * offset.Width;
                result.Y = Math.Tan(a) * result.X;
            }
            else
            {
                result.Y = (double)Math.Sign(delta.Y) * offset.Height;
                result.X = 1.0 / Math.Tan(a) * result.Y;
            }

            return result;
        }

        static Vector GetStaticModeOffset(double direction, Size offset)
        {
            double x2 = offset.Width * direction;
            double y2 = offset.Height * direction;
            return new Vector(x2, y2);
        }
    }

    protected override ((Point ArrowStartSource, Point ArrowStartTarget), (Point ArrowEndSource, Point ArrowEndTarget)) DrawLineGeometry(StreamGeometryContext context, Point source, Point target)
    {
        var (p0, p1, p2, p3) = GetLinePoints(source, target);

        if (CornerRadius > 0)
        {
            DrawSmoothLine(context);
        }
        else
        {
            DrawDefaultLine(context);
        }

        if (Spacing < 1d)
        {
            return ((p1, source), (p2, target));
        }

        return ((target, source), (source, target));

        void DrawDefaultLine(StreamGeometryContext context)
        {
            context.BeginFigure(source, false, false);
            context.LineTo(p0, true, true);
            context.LineTo(p1, true, true);
            context.LineTo(p2, true, true);
            context.LineTo(p3, true, true);
            context.LineTo(target, true, true);
        }

        void DrawSmoothLine(StreamGeometryContext context)
        {
            context.BeginFigure(source, false, false);
            AddSmoothCorner(context, source, p0, p1, CornerRadius);

            if (p1 == p2)
            {
                // skip p1 or p2 because they overlap
                AddSmoothCorner(context, p0, p1, p3, CornerRadius);
            }
            else
            {
                AddSmoothCorner(context, p0, p1, p2, CornerRadius);
                AddSmoothCorner(context, p1, p2, p3, CornerRadius);
            }

            AddSmoothCorner(context, p2, p3, target, CornerRadius);
            context.LineTo(target, true, true);
        }
    }

    protected override Point GetTextPosition(FormattedText text, Point source, Point target)
    {
        var (p0, p1, p2, p3) = GetLinePoints(source, target);

        Vector delta1 = p1 - p0;
        Vector delta2 = p2 - p1;
        Vector delta3 = p3 - p2;

        var max = GetMax(delta1, GetMax(delta2, delta3));

        if (max == delta1)
        {
            return new Point((p0.X + p1.X - text.Width) / 2, (p0.Y + p1.Y - text.Height) / 2);
        }
        else if (max == delta2)
        {
            return new Point((p2.X + p1.X - text.Width) / 2, (p2.Y + p1.Y - text.Height) / 2);
        }

        return new Point((p3.X + p2.X - text.Width) / 2, (p3.Y + p2.Y - text.Height) / 2);

        static Vector GetMax(in Vector a, in Vector b)
            => a.LengthSquared > b.LengthSquared ? a : b;
    }

    protected override void DrawDirectionalArrowsGeometry(StreamGeometryContext context, Point source, Point target)
    {
        var (p0, p1, p2, p3) = GetLinePoints(source, target);

        double spacing = 1d / (DirectionalArrowsCount + 1);
        for (int i = 1; i <= DirectionalArrowsCount; i++)
        {
            double t = (spacing * i + DirectionalArrowsOffset).WrapToRange(0d, 1d);
            var (segment, to) = InterpolateLine(p0, p1, p2, p3, t);

            var direction = segment.SegmentStart - segment.SegmentEnd;
            DrawDirectionalArrowheadGeometry(context, direction, to);
        }
    }

    private (Point P0, Point P1, Point P2, Point P3) GetLinePoints(Point source, Point target)
    {
        var sourceDir = GetConnectorDirection(SourcePosition);
        var targetDir = GetConnectorDirection(TargetPosition);

        Point startPoint = source + new Vector(Spacing * sourceDir.X, Spacing * sourceDir.Y);
        Point endPoint = target + new Vector(Spacing * targetDir.X, Spacing * targetDir.Y);

        var connectionDir = GetConnectionDirection(startPoint, SourcePosition, endPoint);
        bool horizontalConnection = connectionDir.X != 0;

        if (IsOppositePosition(SourcePosition, TargetPosition))
        {
            var (p1, p2) = GetOppositePositionPoints();
            return (startPoint, p1, p2, endPoint);
        }

        // same: left to left / top to top etc
        if (SourcePosition == TargetPosition)
        {
            var p = GetSamePositionPoint();
            return (startPoint, p, p, endPoint);
        }

        // mixed: right to bottom / left to top etc
        bool isSameDir = horizontalConnection ? sourceDir.X == targetDir.Y : sourceDir.Y == targetDir.X;
        bool startGreaterThanEnd = horizontalConnection ? startPoint.Y > endPoint.Y : startPoint.X > endPoint.X;

        bool positiveDir = horizontalConnection ? sourceDir.X == 1 : sourceDir.Y == 1;
        bool shouldFlip = positiveDir
            ? isSameDir ? !startGreaterThanEnd : startGreaterThanEnd
            : isSameDir ? startGreaterThanEnd : !startGreaterThanEnd;

        if (shouldFlip)
        {
            var sourceTarget = new Point(startPoint.X, endPoint.Y);
            var targetSource = new Point(endPoint.X, startPoint.Y);

            var pf = horizontalConnection ? sourceTarget : targetSource;
            return (startPoint, pf, pf, endPoint);
        }

        var pp = GetSamePositionPoint();
        return (startPoint, pp, pp, endPoint);

        (Point P1, Point P2) GetOppositePositionPoints()
        {
            var center = startPoint + (endPoint - startPoint) / 2;

            (Point P1, Point P2) verticalSplit = (new Point(center.X, startPoint.Y), new Point(center.X, endPoint.Y));
            (Point P1, Point P2) horizontalSplit = (new Point(startPoint.X, center.Y), new Point(endPoint.X, center.Y));

            if (horizontalConnection)
            {
                // left to right / right to left
                return sourceDir.X == connectionDir.X ? verticalSplit : horizontalSplit;
            }

            // top to bottom / bottom to top
            return sourceDir.Y == connectionDir.Y ? horizontalSplit : verticalSplit;
        }

        Point GetSamePositionPoint()
        {
            var sourceTarget = new Point(startPoint.X, endPoint.Y);
            var targetSource = new Point(endPoint.X, startPoint.Y);

            if (horizontalConnection)
            {
                // left to left / right to right
                return sourceDir.X == connectionDir.X ? targetSource : sourceTarget;
            }

            // top to top / bottom to bottom
            return sourceDir.Y == connectionDir.Y ? sourceTarget : targetSource;
        }

        static Point GetConnectionDirection(in Point source, ConnectorPosition sourcePosition, in Point target)
        {
            return sourcePosition == ConnectorPosition.Left || sourcePosition == ConnectorPosition.Right
                ? new Point(Math.Sign(target.X - source.X), 0)
                : new Point(0, Math.Sign(target.Y - source.Y));
        }

        static Point GetConnectorDirection(ConnectorPosition position)
            => position switch
            {
                ConnectorPosition.Top => new Point(0, -1),
                ConnectorPosition.Left => new Point(-1, 0),
                ConnectorPosition.Bottom => new Point(0, 1),
                ConnectorPosition.Right => new Point(1, 0),
                _ => default,
            };

        static bool IsOppositePosition(ConnectorPosition sourcePosition, ConnectorPosition targetPosition)
        {
            return sourcePosition == ConnectorPosition.Left && targetPosition == ConnectorPosition.Right
                || sourcePosition == ConnectorPosition.Right && targetPosition == ConnectorPosition.Left
                || sourcePosition == ConnectorPosition.Top && targetPosition == ConnectorPosition.Bottom
                || sourcePosition == ConnectorPosition.Bottom && targetPosition == ConnectorPosition.Top;
        }
    }
}
