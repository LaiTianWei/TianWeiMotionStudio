using iPEBGMotionStudio.Services;
using iPEBGMotionStudio.Views;
using System.Windows.Controls;
using TianWeiToolsPro.Common.Models;
using TianWeiToolsPro.Service;

namespace iPEBGMotionStudio.ViewModels;

// 将类拆分为多个 partial，保持对外 API 不变
public partial class WorkFlowEngine : WorkBase
{
    #region 属性（核心）

    public override string WorkName { get; set; } = "工作流引擎";

    public override WorkTypes ToolType => WorkTypes.WorkEngine;

    public NodifyObservableCollection<WorkBase> SelectedTools { get; set; } = [];

    public NodifyObservableCollection<Connection> Connections { get; } = [];

    public PendingConnection PendingConnection { get; set; } = new PendingConnection();

    public bool IsWorkRunning { get; private set; }

    public bool IsWorkPaused { get; private set; }

    public UserControl WorkSettingView { get; private set; }

    public override WorkSettingsBase Settings { get; set; }

    #endregion

    #region 命令声明（核心）

    public DelegateCommand<ConnectorViewModel> StartConnectionCommand { get; private set; }

    public DelegateCommand CreateConnectionCommand { get; private set; }

    public DelegateCommand<ConnectorViewModel> DisconnectConnectorCommand { get; private set; }

    public DelegateCommand DeleteSelectionCommand { get; private set; }

    public DelegateCommand<string> ToolsAlignCommand { get; private set; }

    #endregion

    #region 构造

    public WorkFlowEngine()
    {
    }

    #endregion

    #region 子项增删（核心）

    internal void AddWork(WorkBase job)
    {
        Children.Add(job);
        job.IndexInParent = Children.IndexOf(job) + 1;
    }

    internal void RemoveWork(WorkBase job)
    {
        Children.Remove(job);
    }

    #endregion
}


//命令与事件初始化相关
public partial class WorkFlowEngine
{
    protected override void InitCommands()
    {
        StartConnectionCommand = new DelegateCommand<ConnectorViewModel>(StartConnection, CanStartConnection);
        CreateConnectionCommand = new DelegateCommand(CreateConnection, CanCreateConnection);
        DisconnectConnectorCommand = new DelegateCommand<ConnectorViewModel>(DisconnectConnector);
        DeleteSelectionCommand = new DelegateCommand(DeleteSelection, CanDeleteSelection);

        ToolsAlignCommand = new DelegateCommand<string>(ToolsAlign, CanOperateTools)
            .ObservesProperty(() => SelectedTools);
    }

    protected override void InitEvents()
    {
        // 选中项变化 -> 刷新绑定
        SelectedTools.WhenAdded(_ => RaisePropertyChanged(nameof(SelectedTools)));
        SelectedTools.WhenRemoved(_ => RaisePropertyChanged(nameof(SelectedTools)));
        SelectedTools.WhenCleared(_ => RaisePropertyChanged(nameof(SelectedTools)));

        // 连接增删
        Connections.WhenAdded(c =>
        {
            c.Source.IsConnected = true;
            c.Target.IsConnected = true;

            if (c.Target is ValueInputOutput valueInput && c.Source is ValueInputOutput valueOutput)
            {
                valueOutput.Observers.Add(valueInput);
            }

            // 同步 WorkNexts（仅对流程线）
            if (c is FlowTransition ft)
            {
                SyncWorkNextsOnConnectionAdded(ft);
            }
        });

        Connections.WhenRemoved(c =>
        {
            if (!Connections.Any(con => con.Source == c.Source))
            {
                c.Source.IsConnected = false;
            }
            c.Target.IsConnected = false;

            if (c.Source is ValueInputOutput valueOutput && c.Target is ValueInputOutput valueInput)
            {
                valueOutput.Observers.Remove(valueInput);
            }

            // 同步 WorkNexts（仅对流程线）
            if (c is FlowTransition ft)
            {
                SyncWorkNextsOnConnectionRemoved(ft);
            }
        });

        // 子节点的连接器被移除时，清理相关连接
        Children.WhenAdded(child =>
        {
            child.ValueInputs.WhenRemoved(RemoveConnectionsForConnector);
            child.ValueOutputs.WhenRemoved(RemoveConnectionsForConnector);
            child.FlowInputs.WhenRemoved(RemoveConnectionsForConnector);
            child.FlowOutputs.WhenRemoved(RemoveConnectionsForConnector);
        });

        // 子节点移除时，清理连接与 WorkNexts
        Children.WhenRemoved(child =>
        {
            var connectors = child.ValueInputs.Concat(child.ValueOutputs).ToList();
            var connectionsToRemove = Connections.Where(c => connectors.Contains(c.Source) || connectors.Contains(c.Target)).ToList();
            connectionsToRemove.ForEach(c => Connections.Remove(c));

            var flowConnectors = child.FlowInputs.Concat(child.FlowOutputs).ToList();
            var flowConnectionsToRemove = Connections.Where(c => flowConnectors.Contains(c.Source) || flowConnectors.Contains(c.Target)).ToList();
            flowConnectionsToRemove.ForEach(c => Connections.Remove(c));

            foreach (var node in Children)
            {
                node.NextWorks.Remove(child);
            }
            child.NextWorks.Clear();
        });
    }
}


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
            filteredChildren = connectedWorks.ToList();
        }
        else
        {
            filteredChildren = Children.ToList();
        }

        var adj = filteredChildren.ToDictionary(c => c, _ => new List<WorkBase>());
        var indeg = filteredChildren.ToDictionary(c => c, _ => 0);
        var filteredSet = new HashSet<WorkBase>(filteredChildren);

        foreach (var work in filteredChildren)
        {
            foreach (var next in work.NextWorks)
            {
                if (next == null || work == next)
                {
                    continue;
                }

                // 仅在两端都在过滤后的集合内时建立边
                if (!filteredSet.Contains(next))
                {
                    continue;
                }

                adj[work].Add(next);
                indeg[next]++;
            }
        }

        return (adj, indeg);
    }


    // 并行拓扑调度（带条件边）：前驱全部完成且至少有一条入边条件成立才启动后继
    private async Task<OperateResult> ExecuteFlowGraphAsync(Dictionary<WorkBase, List<WorkBase>> adj,
                                                            Dictionary<WorkBase, int> inDegreeMap)
    {
        var ready = new Queue<WorkBase>(inDegreeMap.Where(kv => kv.Value == 0).Select(kv => kv.Key));
        var running = new Dictionary<WorkBase, Task<OperateResult>>();
        var completed = new HashSet<WorkBase>();

        // 保留初始入度，用于循环时的重置
        var initialIndeg = inDegreeMap.ToDictionary(kv => kv.Key, kv => kv.Value);

        // 记录每个节点收到的“有效令牌”（至少 1 表示存在通过的前驱边）
        var trueTokens = new Dictionary<WorkBase, int>();

        // 快速查找：由 (src, dst) 索引所有 FlowTransition
        var flowByPair = Connections
            .OfType<FlowTransition>()
            .GroupBy(ft => (
                src: Children.FirstOrDefault(c => c.Id == ft.Source?.ParentId),
                dst: Children.FirstOrDefault(c => c.Id == ft.Target?.ParentId)
            ))
            .Where(g => g.Key.src != null && g.Key.dst != null)
            .ToDictionary(g => g.Key, g => g.ToList());

        // 新增：记录每个节点的执行次数
        var executionCounts = adj.Keys.ToDictionary(work => work, _ => 0);

        // 新增：记录每个节点已完成的前驱节点
        var completedPredecessors = adj.Keys.ToDictionary(work => work, _ => new HashSet<WorkBase>());


        void TryStart(WorkBase work)
        {
            // 如果一个节点要再次启动，需要先将其从 completed 集合中移除
            completed.Remove(work);

            if (running.ContainsKey(work)) // 已经在运行，防止重入
            {
                return;
            }

            // 目标开始运行：激活所有入边 FlowTransition（视觉效果）
            SetInboundTransitionsActive(work, true);

            running[work] = work.StartRunAsync();
            executionCounts[work]++; // 增加执行次数
        }

        try
        {
            // 主循环：在“还有任务在运行 或 还有就绪节点”时持续推进
            while (running.Count > 0 || ready.Count > 0)
            {
                // 启动所有就绪节点；若暂停，则在此处阻塞调度
                while (true)
                {
                    if (ready.Count == 0)
                    {
                        break;
                    }
                    await pauseGate.WaitAsync(cts.Token);
                    var readyWork = ready.Dequeue();
                    TryStart(readyWork);
                }

                // 没有运行中的任务且没有就绪节点，说明流程结束
                if (running.Count == 0)
                {
                    break;
                }

                // **核心修改：改造等待逻辑**
                // 创建一个在取消时会完成的任务
                var cancellationTask = Task.Delay(Timeout.Infinite, cts.Token);
                // 等待任何一个正在运行的任务完成，或者等待取消信号
                var finishedTask = await Task.WhenAny([.. running.Values, cancellationTask]);

                // 如果是取消任务完成了，说明收到了停止指令，立即抛出异常以中断流程
                if (finishedTask == cancellationTask)
                {
                    cts.Token.ThrowIfCancellationRequested();
                }

                var done = running.First(kv => kv.Value == finishedTask);
                var doneWork = done.Key;
                running.Remove(doneWork);

                var result = await (Task<OperateResult>)finishedTask;

                // 目标运行完成：关闭所有入边 FlowTransition（视觉效果）
                SetInboundTransitionsActive(doneWork, false);

                if (!result.IsSuccess)
                {
                    WorkState = WorkStates.Error;
                    // 出错时确保整体清理一次
                    ClearAllTransitionsActive();
                    return new OperateResult
                    {
                        IsSuccess = false,
                        Message = result.Message
                    };
                }

                completed.Add(doneWork);

                // 释放后继（按条件边判定是否为目标记入“有效令牌”）
                if (adj.TryGetValue(doneWork, out var nexts))
                {
                    foreach (var nextWork in nexts)
                    {
                        bool passAny = false;

                        // 优先处理来自工作节点自身的分支指令
                        if (doneWork.SelectedFlowOutputIndex.HasValue)
                        {
                            // 获取被选中的输出端口
                            var chosenOutput = doneWork.FlowOutputs[doneWork.SelectedFlowOutputIndex.Value];
                            // 检查 doneWork -> nextWork 之间的连接是否源自这个端口
                            if (flowByPair.TryGetValue((doneWork, nextWork), out var transitions))
                            {
                                if (transitions.Any(t => t.Source == chosenOutput))
                                {
                                    passAny = true;
                                }
                            }
                        }
                        else // 如果没有分支指令，则默认所有出边都通过
                        {
                            passAny = true;
                        }


                        if (passAny)
                        {
                            if (trueTokens.TryGetValue(nextWork, out var t))
                            {
                                trueTokens[nextWork] = t + 1;
                            }
                            else
                            {
                                trueTokens[nextWork] = 1;
                            }

                            // 仅在条件通过时才扣减“待决入度”
                            inDegreeMap[nextWork]--;
                        }


                        // 记录刚刚完成的前驱
                        completedPredecessors[nextWork].Add(doneWork);

                        // 核心修改：如果后继节点已经完成（意味着这是一个环），则重置其状态
                        if (completed.Contains(nextWork))
                        {
                            inDegreeMap[nextWork] = initialIndeg[nextWork];
                            completedPredecessors[nextWork].Clear(); // 重置已完成的前驱列表
                            completedPredecessors[nextWork].Add(doneWork); // 将当前节点作为新一轮的第一个完成前驱
                        }

                        // 检查节点是否可以启动
                        if (inDegreeMap[nextWork] == 0)
                        {
                            var hasToken = initialIndeg[nextWork] == 0 || (trueTokens.TryGetValue(nextWork, out var t2) && t2 > 0);
                            if (hasToken)
                            {
                                // 如果要再次入队，需要清除旧的令牌记录，以便下次循环判断
                                if (executionCounts[nextWork] > 0)
                                {
                                    trueTokens.Remove(nextWork);
                                }
                                ready.Enqueue(nextWork);
                            }
                        }
                        else if (nextWork is WorkCycle)
                        {
                            // 对于 WorkCycle，只要有任意一个前驱完成且条件通过，就绪
                            var hasToken = trueTokens.TryGetValue(nextWork, out var t2) && t2 > 0;
                            if (hasToken)
                            {
                                if (executionCounts[nextWork] > 0)
                                {
                                    trueTokens.Remove(nextWork);
                                }
                                ready.Enqueue(nextWork);
                            }
                        }
                    }
                }
            }
        }
        catch (OperationCanceledException)
        {
            WorkState = WorkStates.Stopped;
            // 停止/取消时统一清空激活态
            ClearAllTransitionsActive();
            return OperateResult.Success("流程已停止");
        }

        WorkState = WorkStates.Completed;
        // 正常完成兜底清理
        ClearAllTransitionsActive();
        return OperateResult.Success();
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

// 连接维护相关
public partial class WorkFlowEngine
{
    private bool CanCreateConnection() => CanCreateConnection(PendingConnection.Source, PendingConnection.Target);

    private static bool CanCreateConnection(ConnectorViewModel source, ConnectorViewModel target)
    {
        if (source == null || target == null)
        {
            return false;
        }

        // 不能连接到自己
        if (source == target)
        {
            return false;
        }

        // 连接点类型必须相同
        if (!source.IsSameTypeWith(target))
        {
            return false;
        }

        // 不能连接同一工作下的连接器
        if (source.ParentId == target.ParentId)
        {
            return false;
        }

        // 输入输出类型必须不同
        if (source.IoType == target.IoType)
        {
            return false;
        }

        // 输入连接点只能与一个输出连接点连接
        var input = source.IoType == IoTypes.Input ? source : target;
        if (input.IsConnected)
        {
            return false;
        }

        // 值类型连接，需保证参数类型一致
        if (source is ValueInputOutput vo && target is ValueInputOutput vi)
        {
            if (vo.ParaType != vi.ParaType)
            {
                return false;
            }
        }

        return true;
    }

    private bool CanStartConnection(ConnectorViewModel model)
    {
        if (IsWorkRunning)
        {
            LogServices.LogError("工作流运行中，无法创建连接！");
            return false;
        }

        if (IsWorkPaused)
        {
            LogServices.LogError("工作流暂停中，无法创建连接！");
            return false;
        }

        if (model == null)
        {
            LogServices.LogError("连接点为空，无法创建连接！");
            return false;
        }

        // 输入连接点只能与一个输出连接点连接
        if (model.IoType == IoTypes.Input && model.IsConnected)
        {
            LogServices.LogError("当前输入连接点已连接，输入连接点只能与一个输出连接点连接，无法创建连接！");
            return false;
        }

        return true;
    }

    private void CreateConnection()
    {
        CreateConnection(PendingConnection.Source, PendingConnection.Target);
    }

    internal void CreateConnection(ConnectorViewModel connector1, ConnectorViewModel connector2)
    {
        if (connector2 == null || connector1 == null)
        {
            return;
        }

        ConnectorViewModel source = connector1.IoType == IoTypes.Input ? connector2 : connector1;
        ConnectorViewModel target = connector1.IoType == IoTypes.Input ? connector1 : connector2;

        PendingConnection.IsVisible = false;

        DisconnectConnector(target);

        if (source is ValueInputOutput output && target is ValueInputOutput input)
        {
            output.OnParaTypeChanged += OnParaTypeChanged;
            input.OnParaTypeChanged += OnParaTypeChanged;
            Connections.Add(new ValueTransition(output, input));
            return;
        }

        if (source is FlowInputOutput fOutput && target is FlowInputOutput fInput)
        {
            Connections.Add(new FlowTransition(fOutput, fInput));
        }
    }

    private void OnParaTypeChanged(object sender, ValueInputOutput e)
    {
        if (e == null)
        {
            return;
        }
        if (e.IoType == IoTypes.Input)
        {
            e.IsConnected = false;
        }
        e.OnParaTypeChanged -= OnParaTypeChanged;
        DisconnectConnector(e);
    }

    private void StartConnection(ConnectorViewModel model)
    {
        PendingConnection.IsVisible = true;
    }

    private void DisconnectConnector(ConnectorViewModel connector)
    {
        var connections = Connections.Where(c => c.Source == connector || c.Target == connector).ToList();
        connections.ForEach(c => Connections.Remove(c));
    }

    private void RemoveConnectionsForConnector(ConnectorViewModel connector)
    {
        var connectionsToRemove = Connections.Where(con => con.Source == connector || con.Target == connector).ToList();
        connectionsToRemove.ForEach(con => Connections.Remove(con));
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
}


// 选中设置相关
public partial class WorkFlowEngine
{
    private WorkBase selectedWork;
    public WorkBase SelectedWork
    {
        get => selectedWork;
        set
        {
            if (selectedWork == value)
            {
                return;
            }
            selectedWork = value;
            OnSelectedWorkChanged();
        }
    }

    private void OnSelectedWorkChanged()
    {
        if (selectedWork == null)
        {
            return;
        }

        switch (selectedWork)
        {
            case WorkCondition workCondition:
                WorkSettingView = new WorkConditionSettingsView(workCondition);
                break;

            case WorkCycle workCycle:
                WorkSettingView = new WorkCycleSettingsView(workCycle);
                break;

            case WorkGroupInput workGroupInput:
                WorkSettingView = new WorkGroupInputSettingView(workGroupInput);
                break;

            case WorkGroupOutput workGroupOutput:
                WorkSettingView = new WorkGroupOutputSettingView(workGroupOutput);
                break;

            case WorkGroup group:
                WorkSettingView = new WorkGroupSettingView(group);
                break;

            case WorkDelay workDelay:
                WorkSettingView = new WorkDelaySettingsView(workDelay);
                break;

            case SingleAxisMotion axisMotion:
                WorkSettingView = new SingleAxisMotionSettingView(axisMotion);
                break;

            default:
                break;
        }
    }
}


// 工作点界面布局操作相关
public partial class WorkFlowEngine
{
    private bool CanDeleteSelection()
    {
        if (IsWorkRunning)
        {
            LogServices.LogWarning("工作流运行中，无法删除连接！");
            return false;
        }

        if (IsWorkPaused)
        {
            LogServices.LogWarning("工作流暂停中，无法删除连接！");
            return false;
        }

        return SelectedTools != null && SelectedTools.Count > 0;
    }

    private bool CanOperateTools(string _)
    {
        if (IsWorkRunning)
        {
            LogServices.LogWarning("工作流运行中，无法编辑工作流！");
            return false;
        }

        if (IsWorkPaused)
        {
            LogServices.LogWarning("工作流暂停中，无法编辑工作流！");
            return false;
        }
        return SelectedTools != null && SelectedTools.Count > 1;
    }

    private void DeleteSelection()
    {
        var selected = SelectedTools.ToList();
        foreach (var tool in selected)
        {
            if (tool is WorkRoot)
            {
                NoticeBoxService.ShowInfos("程序入口不可删除！");
                continue;
            }
            if (tool is WorkGroupInput)
            {
                NoticeBoxService.ShowInfos("工作组输入模块不可删除！");
                continue;
            }
            if (tool is WorkGroupOutput)
            {
                NoticeBoxService.ShowInfos("工作组输出模块不可删除！");
                continue;
            }
            Children.Remove(tool);
        }
    }

    private void ToolsAlign(string obj)
    {
        if (SelectedTools.Count < 2)
        {
            return;
        }

        switch (obj)
        {
            case "左对齐":
                LeftAlign();
                break;
            case "右对齐":
                RightAlign();
                break;

            case "水平分布":
                DistributeHorizontal();
                break;

            case "上对齐":
                TopAlign();
                break;

            case "下对齐":
                BottomAlign();
                break;

            case "垂直分布":
                DistributeVerizontal();
                break;

            case "组合":
                GroupWorks();
                break;

            case "取消组合":
                UngroupWorks();
                break;

            default:
                break;
        }
    }

    private void LeftAlign()
    {
        double leftMin = SelectedTools.Min(x => x.Location.X);
        foreach (WorkBase tool in SelectedTools)
        {
            tool.Location = new Point(leftMin, tool.Location.Y);
        }
    }

    private void RightAlign()
    {
        double rightMax = SelectedTools.Max(x => x.Location.X);
        foreach (WorkBase tool in SelectedTools)
        {
            tool.Location = new Point(rightMax, tool.Location.Y);
        }
    }

    private double DistributeHorizontal()
    {
        double maxX = SelectedTools.Max(x => x.Location.X);
        double minX = SelectedTools.Min(x => x.Location.X);
        var orderedTools = SelectedTools.OrderBy(x => x.Location.X).ToList();
        double spacing = (maxX - minX) / (SelectedTools.Count - 1);
        double currentX = minX;
        foreach (WorkBase work in orderedTools)
        {
            work.Location = new Point(currentX, work.Location.Y);
            currentX += spacing;
        }

        return spacing;
    }

    private void TopAlign()
    {
        double topMin = SelectedTools.Min(x => x.Location.Y);
        foreach (WorkBase tool in SelectedTools)
        {
            tool.Location = new Point(tool.Location.X, topMin);
        }
    }

    private void BottomAlign()
    {
        double bottomMax = SelectedTools.Max(x => x.Location.Y);
        foreach (WorkBase tool in SelectedTools)
        {
            tool.Location = new Point(tool.Location.X, bottomMax);
        }
    }

    private void DistributeVerizontal()
    {
        double maxY = SelectedTools.Max(x => x.Location.Y);
        double minY = SelectedTools.Min(x => x.Location.Y);
        var orderedToolsY = SelectedTools.OrderBy(x => x.Location.Y).ToList();
        double spacing = (maxY - minY) / (orderedToolsY.Count - 1);
        double currentY = minY;
        foreach (WorkBase work in orderedToolsY)
        {
            work.Location = new Point(work.Location.X, currentY);
            currentY += spacing;
        }
    }

    private void GroupWorks()
    {
        var selected = SelectedTools.ToList();
        if (selected.Count == 0)
        {
            return;
        }

        Rect bounding = selected.GetBoundingBox(50);
        var toolGroup = new WorkGroup
        {
            Location = bounding.Location,
            DesiredSize = new Size(bounding.Width, bounding.Height)
        };
        AddWork(toolGroup);
    }

    private void UngroupWorks()
    {
        WorkBase group = SelectedTools.FirstOrDefault(x => x is WorkGroup);
        if (group != null)
        {
            Children.Remove(group);
        }
    }
}