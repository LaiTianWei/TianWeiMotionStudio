using iPEBGMotionStudio.Services;
using iPEBGMotionStudio.Views;
using System.Windows.Controls;
using TianWeiToolsPro.Common.Models;
using TianWeiToolsPro.Service;

namespace iPEBGMotionStudio.ViewModels;



public class WorkFlowEngine : WorkBase
{

    #region 属性

    public override string WorkName { get; set; } = "工作流引擎";

    public override WorkTypes ToolType => WorkTypes.WorkEngine;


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


    public NodifyObservableCollection<WorkBase> SelectedTools { get; set; } = [];

    public NodifyObservableCollection<Connection> Connections { get; } = [];


    public PendingConnection PendingConnection { get; set; } = new PendingConnection();

    public bool IsWorkRunning { get; private set; }

    public bool IsWorkPaused { get; private set; }

    public UserControl WorkSettingView { get; private set; }

    public override WorkSettingsBase Settings { get; set; }

    #endregion

    #region 命令申明

    public DelegateCommand<ConnectorViewModel> StartConnectionCommand { get; private set; }

    public DelegateCommand CreateConnectionCommand { get; private set; }

    public DelegateCommand<ConnectorViewModel> DisconnectConnectorCommand { get; private set; }

    public DelegateCommand DeleteSelectionCommand { get; private set; }

    public DelegateCommand<string> ToolsAlignCommand { get; private set; }



    #endregion

    #region 构造初始化


    public WorkFlowEngine()
    {

    }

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
        SelectedTools.WhenAdded(e =>
        {
            RaisePropertyChanged(nameof(SelectedTools));
        });

        SelectedTools.WhenRemoved(e =>
        {
            RaisePropertyChanged(nameof(SelectedTools));
        });

        SelectedTools.WhenCleared(e =>
        {
            RaisePropertyChanged(nameof(SelectedTools));
        });

        Connections.WhenAdded(c =>
        {
            c.Input.IsConnected = true;
            c.Output.IsConnected = true;
            c.Output.Observers.Add(c.Input);
        });

        Connections.WhenRemoved(c =>
        {
            if (!Connections.Any(con => con.Output == c.Output))
            {
                c.Output.IsConnected = false;
            }
            c.Input.IsConnected = false;
            c.Output.Observers.Remove(c.Input);
        });

        Children.WhenAdded(child =>
        {
            child.Inputs.WhenRemoved(RemoveConnectionsForConnector);
            child.Outputs.WhenRemoved(RemoveConnectionsForConnector);
        });

        Children.WhenRemoved(child =>
        {
            var connectors = child.Inputs.Concat(child.Outputs).ToList();
            var connectionsToRemove = Connections.Where(c => connectors.Contains(c.Input) || connectors.Contains(c.Output)).ToList();
            connectionsToRemove.ForEach(c => Connections.Remove(c));
        });
    }

    private void RemoveConnectionsForConnector(ConnectorViewModel connector)
    {
        var connectionsToRemove = Connections.Where(con => con.Input == connector || con.Output == connector).ToList();
        connectionsToRemove.ForEach(con => Connections.Remove(con));
    }



    #endregion

    #region 方法实现


    #region 工作流设计


    private bool CanCreateConnection()
    {
        return CanCreateConnection(PendingConnection.Source, PendingConnection.Target);
    }

    private static bool CanCreateConnection(ConnectorViewModel source, ConnectorViewModel target)
    {
        if (source == null || target == null)
        {
            return false;
        }

        if (source == target)
        {
            return false;
        }

        if (source.ParentId == target.ParentId)
        {
            return false;
        }

        if (source.ParaType != target.ParaType)
        {
            return false;
        }

        if (source.IsInput == target.IsInput)
        {
            return false;
        }

        var input = source.IsInput ? source : target;
        if (input.IsConnected)
        {
            return false;
        }

        return true;
    }

    private bool CanStartConnection(ConnectorViewModel model)
    {
        if (IsWorkRunning)
        {
            LogServices.LogWarning("工作流运行中，无法创建连接！");
            return false;
        }

        if (IsWorkPaused)
        {
            LogServices.LogWarning("工作流暂停中，无法创建连接！");
            return false;
        }

        return model != null && !(model.IsConnected && model.IsInput);
    }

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

    private bool CanOperateTools(string obj)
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


    private void CreateConnection()
    {
        CreateConnection(PendingConnection.Source, PendingConnection.Target);
    }


    internal void CreateConnection(ConnectorViewModel source, ConnectorViewModel target)
    {
        if (target == null || source == null)
        {
            return;
        }

        ConnectorViewModel input = source.IsInput ? source : target;
        ConnectorViewModel output = target.IsInput ? source : target;

        PendingConnection.IsVisible = false;

        DisconnectConnector(input);

        input.OnParaTypeChanged += Output_OnParaTypeChanged;
        output.OnParaTypeChanged += Output_OnParaTypeChanged;
        Connections.Add(new Connection(input, output));
    }


    private void Output_OnParaTypeChanged(object sender, ConnectorViewModel e)
    {
        if (e == null)
        {
            return;
        }
        if (e.IsInput)
        {
            e.IsConnected = false;
        }
        e.OnParaTypeChanged -= Output_OnParaTypeChanged;
        DisconnectConnector(e);
    }


    private void StartConnection(ConnectorViewModel model)
    {
        PendingConnection.IsVisible = true;
    }

    private void DisconnectConnector(ConnectorViewModel connector)
    {
        var connections = Connections.Where(c => c.Input == connector || c.Output == connector).ToList();
        connections.ForEach(c => Connections.Remove(c));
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


    #endregion


    #region 工作运行控制


    protected override async Task<OperateResult> DoStartRunAsync()
    {
        IsWorkRunning = true;
        OperateResult result = new();
        foreach (var work in Children)
        {
            var tempResult = await work.StartRunAsync();
            if (!tempResult.IsSuccess)
            {
                return tempResult;
            }
        }
        IsWorkRunning = false;
        WorkState = WorkStates.Completed;
        result.IsSuccess = true;
        return result;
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
        var tasks = Children.Select(x => x.PauseRunAsync());
        var result = await ProcessTasksAsync(tasks, WorkStates.Paused);
        IsWorkPaused = true;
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
        WorkState = WorkStates.Running;
        result.IsSuccess = true;
        IsWorkPaused = false;
        return result;
    }


    public override async Task<OperateResult> StopRunAsync()
    {
        var tasks = Children.Select(x => x.StopRunAsync());
        var result = await ProcessTasksAsync(tasks, WorkStates.Stopped);
        IsWorkRunning = false;
        if (IsWorkPaused)
        {
            IsWorkPaused = false;
        }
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

        WorkState = successState;
        return new OperateResult { IsSuccess = true };
    }

    #endregion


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