using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.ViewModels;

// 工作运行控制相关
public partial class WorkFlowEngine
{

    protected override async Task<OperateResult> DoStartRunAsync()
    {
        IsWorkRunning = true;

        // 若没有任何流程连线，沿用原串行执行（Children 顺序）
        if (!Connections.Any(c => c is FlowTransition))
        {
            OperateResult seqResult = new();
            foreach (var work in Children)
            {
                // 检查引擎是否已被取消
                cts.Token.ThrowIfCancellationRequested();
                var tempResult = await work.StartRunAsync();
                if (!tempResult.IsSuccess)
                {
                    IsWorkRunning = false;
                    WorkState = WorkStates.Error;
                    return tempResult;
                }
            }
            IsWorkRunning = false;
            WorkState = WorkStates.Completed;
            seqResult.IsSuccess = true;
            return seqResult;
        }

        // 基于 FlowTransition 的并行拓扑调度（支持条件边）
        var (adj, indeg) = BuildFlowGraph();
        var runResult = await ExecuteFlowGraphAsync(adj, indeg);
        IsWorkRunning = false;
        return runResult;
    }


    // 基于 FlowTransition 构建图：邻接表、入度表
    private (Dictionary<WorkBase, List<WorkBase>> adjacencyList, Dictionary<WorkBase, int> inDegreeMap) BuildFlowGraph()
    {
        // 先用当前 Connections 纠正一次 WorkNexts，确保一致性
        RebuildWorkNextsFromConnections();

        var flowConnections = Connections.OfType<FlowTransition>().ToList();
        var hasFlow = flowConnections.Count > 0;

        List<WorkBase> filteredChildren;
        if (hasFlow)
        {
            var childrenById = Children.ToDictionary(c => c.Id);
            var connectedWorks = new HashSet<WorkBase>();
            foreach (var ft in flowConnections)
            {
                if (ft.Source != null && childrenById.TryGetValue(ft.Source.ParentId, out var sourceWork))
                {
                    connectedWorks.Add(sourceWork);
                }
                if (ft.Target != null && childrenById.TryGetValue(ft.Target.ParentId, out var targetWork))
                {
                    connectedWorks.Add(targetWork);
                }
            }
            filteredChildren = [.. connectedWorks];
        }
        else
        {
            filteredChildren = [.. Children];
        }

        var adj = filteredChildren.ToDictionary(c => c, _ => new List<WorkBase>());
        var indeg = filteredChildren.ToDictionary(c => c, _ => 0);
        var filteredSet = new HashSet<WorkBase>(filteredChildren);

        // 1. 先构建完整的邻接表和完整的入度
        foreach (var work in filteredChildren)
        {
            foreach (var next in work.NextWorks)
            {
                if (next == null || work == next || !filteredSet.Contains(next))
                {
                    continue;
                }
                adj[work].Add(next);
                indeg[next]++;
            }
        }

        // 2. 根据您的简化方案：对 WorkCycle 类型的节点，入度减 1
        foreach (var work in filteredChildren)
        {
            if (work.ToolType == WorkTypes.WorkCycle)
            {
                // 确保入度不会成为负数
                if (indeg[work] > 0)
                {
                    indeg[work]--;
                }
            }
        }

        return (adj, indeg);
    }

    #region WorkNexts 同步（由 FlowTransition 维护）

    private void SyncWorkNextsOnConnectionAdded(FlowTransition ft)
    {
        var srcId = ft.Source?.ParentId ?? string.Empty;
        var dstId = ft.Target?.ParentId ?? string.Empty;
        if (srcId == string.Empty || dstId == string.Empty || srcId == dstId)
        {
            return;
        }

        var from = Children.FirstOrDefault(x => x.Id == srcId);
        var to = Children.FirstOrDefault(x => x.Id == dstId);
        if (from == null || to == null)
        {
            return;
        }

        if (!from.NextWorks.Contains(to))
        {
            from.NextWorks.Add(to);
        }
    }

    private void SyncWorkNextsOnConnectionRemoved(FlowTransition ft)
    {
        var srcId = ft.Source?.ParentId ?? string.Empty;
        var dstId = ft.Target?.ParentId ?? string.Empty;
        if (srcId == string.Empty || dstId == string.Empty)
        {
            return;
        }

        var from = Children.FirstOrDefault(x => x.Id == srcId);
        var to = Children.FirstOrDefault(x => x.Id == dstId);
        if (from == null || to == null)
        {
            return;
        }

        from.NextWorks.Remove(to);
    }

    private void RebuildWorkNextsFromConnections()
    {
        foreach (var n in Children)
        {
            n.NextWorks.Clear();
        }

        foreach (var ft in Connections.OfType<FlowTransition>())
        {
            SyncWorkNextsOnConnectionAdded(ft);
        }
    }

    #endregion


    /// <summary>
    /// 封装流程图执行过程中的所有状态
    /// </summary>
    private class FlowExecutionState(
        Dictionary<WorkBase, List<WorkBase>> adj,
        Dictionary<WorkBase, int> inDegreeMap,
        IEnumerable<WorkBase> allWorks,
        Func<WorkBase, WorkBase, List<FlowTransition>> getTransitions)
    {
        public Dictionary<WorkBase, List<WorkBase>> Adj { get; } = adj;
        public Dictionary<WorkBase, int> InDegreeMap { get; } = inDegreeMap;
        public Queue<WorkBase> Ready { get; } = new(inDegreeMap.Where(kv => kv.Value == 0).Select(kv => kv.Key));
        public Dictionary<WorkBase, Task<OperateResult>> Running { get; } = [];
        public HashSet<WorkBase> Completed { get; } = [];
        public Dictionary<WorkBase, int> InitialInDegree { get; } = inDegreeMap.ToDictionary(kv => kv.Key, kv => kv.Value);
        public Dictionary<WorkBase, int> TrueTokens { get; } = [];
        public Dictionary<WorkBase, int> ExecutionCounts { get; } = allWorks.ToDictionary(work => work, _ => 0);
        public Dictionary<WorkBase, HashSet<WorkBase>> CompletedPredecessors { get; } = allWorks.ToDictionary(work => work, _ => new HashSet<WorkBase>());
        public Func<WorkBase, WorkBase, List<FlowTransition>> GetTransitions { get; } = getTransitions;
    }

    // 并行拓扑调度（带条件边）：前驱全部完成且至少有一条入边条件成立才启动后继
    private async Task<OperateResult> ExecuteFlowGraphAsync(Dictionary<WorkBase, List<WorkBase>> adj,
                                                            Dictionary<WorkBase, int> inDegreeMap)
    {
        var state = new FlowExecutionState(adj, inDegreeMap, adj.Keys, (src, dst) =>
        {
            return Connections.OfType<FlowTransition>()
                .Where(ft => ft.Source?.ParentId == src.Id && ft.Target?.ParentId == dst.Id)
                .ToList();
        });

        try
        {
            while (state.Running.Count > 0 || state.Ready.Count > 0)
            {
                // 启动所有就绪节点
                while (state.Ready.TryDequeue(out var readyWork))
                {
                    await pauseGate.WaitAsync(cts.Token);
                    TryStartWork(readyWork, state);
                }

                if (state.Running.Count == 0)
                {
                    break;
                }

                // 等待任何一个正在运行的任务完成或被取消
                var cancellationTask = Task.Delay(Timeout.Infinite, cts.Token);
                var finishedTask = await Task.WhenAny([.. state.Running.Values, cancellationTask]);

                if (finishedTask == cancellationTask)
                {
                    cts.Token.ThrowIfCancellationRequested();
                }

                // 处理完成的任务
                var processResult = await ProcessCompletedWorkAsync(finishedTask, state);
                if (!processResult.IsSuccess)
                {
                    WorkState = WorkStates.Error;
                    ClearAllTransitionsActive();
                    return processResult;
                }
            }
        }
        catch (OperationCanceledException)
        {
            WorkState = WorkStates.Stopped;
            ClearAllTransitionsActive();
            return OperateResult.Success("流程已停止");
        }

        WorkState = WorkStates.Completed;
        ClearAllTransitionsActive();
        return OperateResult.Success();
    }

    private void TryStartWork(WorkBase work, FlowExecutionState state)
    {
        // 如果是再次执行的节点，则重置其状态
        if (state.ExecutionCounts[work] > 0)
        {
            state.TrueTokens.Remove(work);
            state.CompletedPredecessors[work].Clear();
            // 将入度重置为初始值，准备下一次的非循环触发
            state.InDegreeMap[work] = state.InitialInDegree[work];
        }

        state.Completed.Remove(work);
        if (state.Running.ContainsKey(work))
        {
            return;
        }

        SetInboundTransitionsActive(work, true);
        state.Running[work] = work.StartRunAsync();
        state.ExecutionCounts[work]++;
    }

    private async Task<OperateResult> ProcessCompletedWorkAsync(Task finishedTask, FlowExecutionState state)
    {
        var (doneWork, task) = state.Running.First(kv => kv.Value == finishedTask);
        state.Running.Remove(doneWork);

        var result = await task;
        SetInboundTransitionsActive(doneWork, false);

        if (!result.IsSuccess)
        {
            return result;
        }

        state.Completed.Add(doneWork);
        if (!state.Adj.TryGetValue(doneWork, out var successors))
        {
            return result;
        }

        // 关键改动：只处理被激活的路径
        var enabledSuccessors = successors.Where(next => IsPathEnabled(doneWork, next, state));

        foreach (var nextWork in enabledSuccessors)
        {
            // 路径通过，增加TrueToken
            state.TrueTokens.TryAdd(nextWork, 0);
            state.TrueTokens[nextWork]++;

            // 只有在路径实际激活时，才减少后继节点的入度
            state.InDegreeMap[nextWork]--;
            state.CompletedPredecessors[nextWork].Add(doneWork);

            // 检查后继节点是否就绪
            if (IsWorkReady(nextWork, state))
            {
                state.Ready.Enqueue(nextWork);
            }
        }

        return OperateResult.Success();
    }

    private bool IsPathEnabled(WorkBase source, WorkBase target, FlowExecutionState state)
    {
        if (source.SelectedFlowOutputIndex.HasValue)
        {
            var chosenOutput = source.FlowOutputs[source.SelectedFlowOutputIndex.Value];
            var transitions = state.GetTransitions(source, target);
            return transitions.Any(t => t.Source == chosenOutput);
        }
        return true; // 没有指定分支，默认所有出边都通过
    }

    private bool IsWorkReady(WorkBase nextWork, FlowExecutionState state)
    {
        // 简化后的循环触发逻辑：如果目标节点是 WorkCycle 类型，并且有有效路径，就绪
        if (nextWork is WorkCycle)
        {
            // 只要有TrueToken（有效路径），就绪
            if (state.TrueTokens.GetValueOrDefault(nextWork) > 0)
            {
                return true;
            }
        }

        // 对于普通节点（或首次执行/非循环触发的循环节点），所有前驱都需完成
        //修改为《=0，避免循环节中的负入度问题
        if (state.InDegreeMap[nextWork] <= 0)
        {
            // 并且至少有一条有效路径（或没有前驱）
            return state.InitialInDegree[nextWork] == 0 || state.TrueTokens.GetValueOrDefault(nextWork) > 0;
        }

        return false;
    }


    // 将“以该工作为目标”的所有 FlowTransition 的 IsActive 设置为指定状态（仅用于 UI 高亮）
    private void SetInboundTransitionsActive(WorkBase work, bool isActive)
    {
        var flowTransitions = Connections.OfType<FlowTransition>().Where(x => x.Target?.ParentId == work.Id);
        foreach (var ft in flowTransitions)
        {
            ft.IsActive = isActive;
        }
    }


    public async Task<OperateResult> ParallelStartAsync()
    {
        IsWorkRunning = true;
        var tasks = Children.Select(x => x.StartRunAsync());
        var result = await ProcessTasksAsync(tasks, WorkStates.Running);
        return result;
    }


    public override async Task<OperateResult> PauseRunAsync()
    {
        // 先冻结调度器，避免在暂停瞬间继续启动新节点
        pauseGate.Reset();
        var tasks = Children.Select(x => x.PauseRunAsync());
        var result = await ProcessTasksAsync(tasks, WorkStates.Paused);
        IsWorkPaused = true;
        WorkState = WorkStates.Paused; // 更新引擎自身状态
        return result;
    }

    public override async Task<OperateResult> ResumeRunAsync()
    {
        OperateResult result = new();
        foreach (var work in Children)
        {
            var tempResult = await work.ResumeRunAsync();
            if (!tempResult.IsSuccess)
            {
                return tempResult;
            }
        }

        // 子节点恢复后再放开调度
        pauseGate.Set();

        WorkState = WorkStates.Running;
        result.IsSuccess = true;
        IsWorkPaused = false;
        return result;
    }

    public override async Task<OperateResult> StopRunAsync()
    {
        // 1. 核心改动：首先取消引擎自身的 CancellationTokenSource
        // 这将中断 ExecuteFlowGraphAsync 中的主循环
        if (!cts.IsCancellationRequested)
        {
            await cts.CancelAsync();
        }

        // 2. 唤醒可能处于暂停状态的调度器，使其能响应取消操作
        pauseGate.Set();

        // 3. 向所有子节点传播停止指令
        var tasks = Children.Select(x => x.StopRunAsync());
        var result = await ProcessTasksAsync(tasks, WorkStates.Stopped);

        // 4. 更新引擎状态
        IsWorkRunning = false;
        if (IsWorkPaused)
        {
            IsWorkPaused = false;
        }
        WorkState = WorkStates.Stopped; // 确保引擎状态为Stopped

        // 返回聚合结果，如果所有子项都成功停止，则返回成功
        return result;
    }

    private async Task<OperateResult> ProcessTasksAsync(IEnumerable<Task<OperateResult>> tasks, WorkStates successState)
    {
        var results = await Task.WhenAll(tasks);
        if (results.Any(r => !r.IsSuccess))
        {
            WorkState = WorkStates.Error;
            var failures = results.Where(r => !r.IsSuccess).Select(r => r.Message);
            return new OperateResult
            {
                IsSuccess = false,
                Message = string.Join(Environment.NewLine, failures)
            };
        }
        return new OperateResult { IsSuccess = true };
    }



    // 清空所有 FlowTransition 的激活状态
    private void ClearAllTransitionsActive()
    {
        var flowTransitions = Connections.OfType<FlowTransition>();
        foreach (var ft in flowTransitions)
        {
            ft.IsActive = false;
        }
    }

}
