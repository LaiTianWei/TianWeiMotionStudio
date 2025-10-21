namespace iPEBGMotionStudio.Controls;

/// <summary>
/// 提供一个稳健的正交路径寻径算法。
/// 该算法基于 Hanan 网格和带有转折惩罚的 A* 搜索，用于在源和汇之间找到一条美观的、避开障碍的正交路径。
/// 它旨在无缝替换旧的实现，同时保持 API 的兼容性。
/// </summary>
internal class PathFinder
{
    /// <summary> 初始规划路径时，起点离连接点的距离</summary>
    private const int StartMargin = 12;

    /// <summary> 初始规划路径时，终点离连接点的距离</summary>
    private const int EndMargin = 12;

    /// <summary>路径最后会再添加一个起点，该值指示起点离连接点的距离</summary>
    private const int StartPointOffset = 12;

    /// <summary>路径最后会再添加一个终点，该值指示终点离连接点的距离</summary>
    private const int EndPointOffset = 12;

    /// <summary>A* 算法中的转折惩罚值，用于鼓励算法生成转折更少的路径。</summary>
    private const double BendPenalty = 8.0;

    /// <summary>
    /// 计算源连接点和汇连接点之间的连接线路径。
    /// </summary>
    /// <param name="source">源连接点信息。</param>
    /// <param name="sink">汇连接点信息。</param>
    /// <param name="showLastLine">是否在路径的起点和终点添加额外的偏移段。</param>
    /// <param name="otherObstacles">要避开的其他矩形障碍物列表。</param>
    /// <returns>表示连接线的点列表。</returns>
    internal static List<Point> GetConnectionLine(ConnectorInfo source, ConnectorInfo sink, bool showLastLine, IEnumerable<Rect> otherObstacles = null)
    {
        // 1. 根据连接点创建扩展矩形作为障碍物。
        var rectSource = GetRectWithMargin(source, StartMargin);
        var rectSink = GetRectWithMargin(sink, EndMargin);

        // 2. 根据连接点的方向，计算路径的实际起点和终点。
        var start = GetOffsetPoint(source, rectSource);
        var end = GetOffsetPoint(sink, rectSink);

        var obstacleList = new List<Rect> { rectSource, rectSink };
        if (otherObstacles != null && otherObstacles.Any())
        {
            obstacleList.AddRange(otherObstacles);
        }
        var obstacles = obstacleList.ToArray();

        // 3. 使用 A* 算法在 Hanan 网格上寻找正交路径。
        var path = RouteOrthogonal(start, end, obstacles);

        // 4. 对路径进行后处理，以简化和优化。
        //    - 可见性裁剪：移除路径中可以被单一直线段替代的中间点。
        //    - 共线合并：合并连续的共线点，减少路径数据量。
        path = SimplifyVisible(path, obstacles);
        path = MergeCollinear(path);

        // 5. 根据 showLastLine 参数，添加最终的起点和终点，以兼容旧实现。
        CheckPathEnd(source, sink, showLastLine, path);
        return path;
    }

    #region Core Router (Hanan Grid + A*)
    /// <summary>
    /// 表示 A* 搜索状态中的移动方向。
    /// </summary>
    private enum Dir { None, Horizontal, Vertical }

    /// <summary>
    /// A* 搜索的状态节点，包含网格节点索引和进入该节点的方向。
    /// 方向信息对于计算转折惩罚至关重要。
    /// </summary>
    private sealed class State(int node, PathFinder.Dir dir) : IEquatable<State>
    {
        public int Node = node;     // 网格结点索引
        public Dir Dir = dir;      // 进入该结点的方向（首结点为 None）

        public bool Equals(State other) => other != null && Node == other.Node && Dir == other.Dir;
        public override bool Equals(object obj) => obj is State s && Equals(s);
        public override int GetHashCode() => HashCode.Combine(Node, (int)Dir);
    }

    /// <summary>
    /// 核心寻路方法，使用 A* 算法在 Hanan 网格上寻找最短正交路径。
    /// </summary>
    /// <param name="start">路径起点。</param>
    /// <param name="end">路径终点。</param>
    /// <param name="obstacles">障碍物矩形数组。</param>
    /// <returns>从起点到终点的点列表路径。</returns>
    private static List<Point> RouteOrthogonal(Point start, Point end, Rect[] obstacles)
    {
        // 1) 构建 Hanan 网格：
        // Hanan 网格由所有障碍物的边界线以及起点和终点的坐标线构成。
        // 路径的拐点必然位于这些网格线的交点上。
        var xs = new SortedSet<double>(new DoubleComparer()) { start.X, end.X };
        var ys = new SortedSet<double>(new DoubleComparer()) { start.Y, end.Y };

        foreach (var r in obstacles)
        {
            xs.Add(r.Left);
            xs.Add(r.Right);
            ys.Add(r.Top);
            ys.Add(r.Bottom);
        }

        var xList = xs.ToList();
        var yList = ys.ToList();

        // 2) 生成网格节点：
        // 遍历所有网格线交点，如果一个交点不在任何障碍物内部，则将其作为有效路径节点。
        var nodeIndex = new Dictionary<(int xi, int yi), int>(); // (x索引, y索引) -> 节点列表索引
        var nodes = new List<Point>(); // 存储所有有效节点的坐标
        for (int yi = 0; yi < yList.Count; yi++)
        {
            for (int xi = 0; xi < xList.Count; xi++)
            {
                var p = new Point(xList[xi], yList[yi]);
                if (IsFreePoint(p, obstacles))
                {
                    int idx = nodes.Count;
                    nodes.Add(p);
                    nodeIndex[(xi, yi)] = idx;
                }
            }
        }

        // 查找起点和终点在节点列表中的索引。
        int sx = xList.BinarySearch(start.X, new DoubleComparer());
        int sy = yList.BinarySearch(start.Y, new DoubleComparer());
        int tx = xList.BinarySearch(end.X, new DoubleComparer());
        int ty = yList.BinarySearch(end.Y, new DoubleComparer());

        if (!nodeIndex.TryGetValue((sx, sy), out var startIdx) ||
            !nodeIndex.TryGetValue((tx, ty), out var endIdx))
        {
            // 极端情况：如果起点或终点被判定为在障碍物内，则直接返回两点直线，避免寻路失败。
            return [start, end];
        }

        // 3) 构建邻接关系：
        // 为了 A* 搜索，需要知道每个节点可以移动到哪些邻居节点。
        // 邻居必须在同一行或同一列，并且它们之间的连线不能穿过任何障碍物。
        var rowNodes = new Dictionary<int, List<int>>(); // yi -> 按X排序的节点索引列表
        var colNodes = new Dictionary<int, List<int>>(); // xi -> 按Y排序的节点索引列表

        for (int yi = 0; yi < yList.Count; yi++)
        {
            var row = new List<(int xi, int idx)>();
            for (int xi = 0; xi < xList.Count; xi++)
            {
                if (nodeIndex.TryGetValue((xi, yi), out var idx))
                {
                    row.Add((xi, idx));
                }
            }
            row.Sort((a, b) => a.xi.CompareTo(b.xi));
            rowNodes[yi] = [.. row.Select(r => r.idx)];
        }

        for (int xi = 0; xi < xList.Count; xi++)
        {
            var col = new List<(int yi, int idx)>();
            for (int yi = 0; yi < yList.Count; yi++)
            {
                if (nodeIndex.TryGetValue((xi, yi), out var idx))
                {
                    col.Add((yi, idx));
                }
            }
            col.Sort((a, b) => a.yi.CompareTo(b.yi));
            colNodes[xi] = [.. col.Select(c => c.idx)];
        }

        var nodeToGrid = new (int xi, int yi)[nodes.Count]; // 节点索引 -> (x索引, y索引)
        foreach (var kv in nodeIndex)
        {
            nodeToGrid[kv.Value] = kv.Key;
        }

        // 动态计算一个节点的邻居。
        IEnumerable<(int to, double w, Dir dir)> Neighbors(int u)
        {
            var (ux, uy) = nodeToGrid[u];
            var up = nodes[u];

            // 查找水平方向的邻居
            var row = rowNodes[uy];
            int pos = row.BinarySearch(u);
            if (pos < 0)
            {
                pos = ~pos;
            }

            if (pos - 1 >= 0) // 左邻居
            {
                int v = row[pos - 1];
                var vp = nodes[v];
                if (!SegmentIntersectsAny(up, vp, obstacles))
                {
                    yield return (v, Math.Abs(up.X - vp.X), Dir.Horizontal);
                }
            }
            if (pos + 1 < row.Count) // 右邻居
            {
                int v = row[pos + 1];
                var vp = nodes[v];
                if (!SegmentIntersectsAny(up, vp, obstacles))
                {
                    yield return (v, Math.Abs(up.X - vp.X), Dir.Horizontal);
                }
            }

            // 查找垂直方向的邻居
            var col = colNodes[ux];
            pos = col.BinarySearch(u);
            if (pos < 0)
            {
                pos = ~pos;
            }

            if (pos - 1 >= 0) // 上邻居
            {
                int v = col[pos - 1];
                var vp = nodes[v];
                if (!SegmentIntersectsAny(up, vp, obstacles))
                {
                    yield return (v, Math.Abs(up.Y - vp.Y), Dir.Vertical);
                }
            }
            if (pos + 1 < col.Count) // 下邻居
            {
                int v = col[pos + 1];
                var vp = nodes[v];
                if (!SegmentIntersectsAny(up, vp, obstacles))
                {
                    yield return (v, Math.Abs(up.Y - vp.Y), Dir.Vertical);
                }
            }
        }

        // 4) A* 搜索：
        // 使用优先队列（open set）来存储待探索的节点。
        // 状态（State）包含方向，因此 gScore 记录了到达同一节点但方向不同的成本。
        var open = new PriorityQueue<State, double>();
        var gScore = new Dictionary<State, double>(); // 从起点到当前状态的成本
        var cameFrom = new Dictionary<State, (State prev, int via)>(); // 用于回溯路径

        var startState = new State(startIdx, Dir.None);
        gScore[startState] = 0;
        open.Enqueue(startState, Heuristic(nodes[startIdx], nodes[endIdx]));
        cameFrom[startState] = (null, startIdx);

        State goalState = null;

        while (open.Count > 0)
        {
            var current = open.Dequeue();

            if (current.Node == endIdx)
            {
                goalState = current; // 找到终点
                break;
            }

            if (!gScore.TryGetValue(current, out var gCur))
            {
                continue;
            }

            foreach (var (to, w, dir) in Neighbors(current.Node))
            {
                var next = new State(to, dir);
                // 如果移动方向改变，则增加转折惩罚。
                var turnCost = (current.Dir != Dir.None && current.Dir != dir) ? BendPenalty : 0.0;
                var tentative = gCur + w + turnCost;

                if (!gScore.TryGetValue(next, out var gOld) || tentative < gOld)
                {
                    // 发现更优路径，更新成本和前驱节点。
                    gScore[next] = tentative;
                    cameFrom[next] = (current, to);
                    // f = g + h。启发函数 h (Heuristic) 使用曼哈顿距离，不含转折惩罚以保证可采纳性。
                    var f = tentative + Heuristic(nodes[to], nodes[endIdx]);
                    open.Enqueue(next, f);
                }
            }
        }

        if (goalState == null)
        {
            // 寻路失败（非常罕见），退化为直线连接。
            return [start, end];
        }

        // 5) 回溯并构建路径：
        // 从终点开始，沿着 cameFrom 字典回溯到起点，构建路径点列表。
        var result = new List<Point>();
        var cur = goalState;
        while (true)
        {
            result.Add(nodes[cur.Node]);
            var prev = cameFrom[cur].prev;
            if (prev == null)
            {
                break;
            }

            cur = prev;
        }
        result.Reverse(); // 路径是反向构建的，需要反转。

        return result;
    }

    /// <summary>
    /// A* 算法的启发函数（Heuristic），计算两点之间的曼哈顿距离。
    /// 这是正交移动的最短距离，因此是可采纳的（admissible）。
    /// </summary>
    private static double Heuristic(Point a, Point b) => Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);

    /// <summary>
    /// 自定义 double 比较器，用于处理浮点数的精度问题。
    /// </summary>
    private sealed class DoubleComparer : IComparer<double>, IEqualityComparer<double>
    {
        private const double Eps = 1e-6; // 容忍的误差范围
        public int Compare(double x, double y)
        {
            var d = x - y;
            if (Math.Abs(d) <= Eps)
            {
                return 0;
            }

            return d < 0 ? -1 : 1;
        }
        public bool Equals(double x, double y) => Math.Abs(x - y) <= Eps;
        public int GetHashCode(double obj) => Math.Round(obj / Eps).GetHashCode();
    }

    #endregion

    #region Geometry helpers
    /// <summary>
    /// 检查线段是否与任何障碍物矩形相交。
    /// </summary>
    private static bool SegmentIntersectsAny(Point a, Point b, Rect[] rectangles)
    {
        var seg = new Rect(a, b);
        foreach (var r in rectangles)
        {
            var rr = r;
            // 略微缩小障碍物，允许路径沿其边缘行走而不被视为相交。
            rr.Inflate(-1, -1);
            if (rr.IntersectsWith(seg))
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// 检查一个点是否在任何障碍物之外（即“自由”点）。
    /// </summary>
    private static bool IsFreePoint(Point p, Rect[] rectangles)
    {
        foreach (var r in rectangles)
        {
            var rr = r;
            // 略微缩小障碍物，以容忍边界情况。
            rr.Inflate(-0.5, -0.5);
            if (rr.Contains(p))
            {
                return false;
            }
        }
        return true;
    }

    /// <summary>
    /// 合并路径中连续的共线点，以简化路径。
    /// 例如, A-B-C 变为 A-C。
    /// </summary>
    private static List<Point> MergeCollinear(List<Point> points)
    {
        if (points.Count <= 2)
        {
            return points;
        }

        var res = new List<Point> { points[0] };
        for (int i = 1; i < points.Count - 1; i++)
        {
            var a = res[^1];
            var b = points[i];
            var c = points[i + 1];
            if (!IsCollinear(a, b, c))
            {
                res.Add(b);
            }
        }
        res.Add(points[^1]);
        return res;
    }

    /// <summary>
    /// 检查三个点是否在同一水平或垂直线上。
    /// </summary>
    private static bool IsCollinear(Point a, Point b, Point c)
        => (a.X == b.X && b.X == c.X) || (a.Y == b.Y && b.Y == c.Y);

    /// <summary>
    /// 通过“可见性”来简化路径。
    /// 从路径的一个点，向前查找最远的、可以直接通过直线（水平或垂直）连接且不穿过障碍物的点，
    /// 然后跳过中间的所有点。这有助于消除不必要的“Z”形拐角。
    /// </summary>
    private static List<Point> SimplifyVisible(List<Point> pts, Rect[] obstacles)
    {
        if (pts.Count <= 2)
        {
            return [.. pts];
        }

        var res = new List<Point>();
        int cut = 0;
        for (int i = 0; i < pts.Count; i++)
        {
            if (i >= cut)
            {
                // 从后向前查找可见点
                for (int k = pts.Count - 1; k > i; k--)
                {
                    // 如果两点共线且之间没有障碍物
                    if ((pts[i].X == pts[k].X || pts[i].Y == pts[k].Y) && !SegmentIntersectsAny(pts[i], pts[k], obstacles))
                    {
                        cut = k; // 记录可以跳到的最远点
                        break;
                    }
                }
                res.Add(pts[i]);
            }
        }
        return res;
    }

    #endregion

    #region Legacy-compatible helpers (保持对齐旧实现的接口/行为)

    /// <summary>
    /// 根据连接点信息和边距创建一个矩形。
    /// </summary>
    private static Rect GetRectWithMargin(ConnectorInfo connectorThumb, double margin)
    {
        var rect = new Rect(connectorThumb.Position.X, connectorThumb.Position.Y, 20, 20);
        rect.Inflate(margin, margin);
        return rect;
    }

    /// <summary>
    /// 根据连接器的方向，从其关联的矩形边缘获取一个偏移点。
    /// 这是寻路算法的实际起点或终点。
    /// </summary>
    private static Point GetOffsetPoint(ConnectorInfo connector, Rect rect)
    {
        return connector.Orientation switch
        {
            ConnectorOrientation.Left => new Point(rect.Left, connector.Position.Y),
            ConnectorOrientation.Top => new Point(connector.Position.X, rect.Top),
            ConnectorOrientation.Right => new Point(rect.Right, connector.Position.Y),
            ConnectorOrientation.Bottom => new Point(connector.Position.X, rect.Bottom),
            _ => connector.Position
        };
    }

    /// <summary>
    /// 在路径的开头和结尾添加最终的点，以兼容旧的渲染逻辑。
    /// </summary>
    private static void CheckPathEnd(ConnectorInfo source, ConnectorInfo sink, bool showLastLine, List<Point> linePoints)
    {
        if (showLastLine)
        {
            // 添加从连接器中心向外的短线段
            var startPoint = source.Orientation switch
            {
                ConnectorOrientation.Left => new Point(source.Position.X - StartPointOffset, source.Position.Y),
                ConnectorOrientation.Top => new Point(source.Position.X, source.Position.Y - StartPointOffset),
                ConnectorOrientation.Right => new Point(source.Position.X + StartPointOffset, source.Position.Y),
                ConnectorOrientation.Bottom => new Point(source.Position.X, source.Position.Y + StartPointOffset),
                _ => source.Position
            };

            var endPoint = sink.Orientation switch
            {
                ConnectorOrientation.Left => new Point(sink.Position.X - EndPointOffset, sink.Position.Y),
                ConnectorOrientation.Top => new Point(sink.Position.X, sink.Position.Y - EndPointOffset),
                ConnectorOrientation.Right => new Point(sink.Position.X + EndPointOffset, sink.Position.Y),
                ConnectorOrientation.Bottom => new Point(sink.Position.X, sink.Position.Y + EndPointOffset),
                _ => sink.Position
            };
            linePoints.Insert(0, startPoint);
            linePoints.Add(endPoint);
        }
        else
        {
            // 直接使用连接器的位置作为起点和终点
            linePoints.Insert(0, source.Position);
            linePoints.Add(sink.Position);
        }
    }

    #endregion
}
