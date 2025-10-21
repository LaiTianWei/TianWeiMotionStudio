using iPEBGMotionStudio.Services;
using iPEBGMotionStudio.Views;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using TianWeiToolsPro.Common.Models;
using TianWeiToolsPro.Service;

namespace iPEBGMotionStudio.ViewModels;



public class WorkFlowEngine : WorkBase
{

    private readonly object normalLogslocker = new();

    private readonly object debugLogslocker = new();

    private readonly object warnningLogslocker = new();

    private readonly object errorLogslocker = new();

    private readonly object exceptionLogslocker = new();



    #region 属性

    public ObservableCollection<LogModel> NormalLogs { get; set; } = [];

    public ObservableCollection<LogModel> DebugLogs { get; set; } = [];

    public ObservableCollection<LogModel> WarnningLogs { get; set; } = [];

    public ObservableCollection<LogModel> ErrorLogs { get; set; } = [];

    public ObservableCollection<LogModel> ExceptionLogs { get; set; } = [];


    public NodifyObservableCollection<WorkInfos> AvailableTools { get; } = [];


    public NodifyObservableCollection<WorkBase> SelectedTools { get; set; } = [];

    public NodifyObservableCollection<Connection> Connections { get; } = [];

    public PendingConnection PendingConnection { get; set; } = new PendingConnection();

    public Page ShowingToolSettingView { get; set; }

    public WriteableBitmap PreViewImage { get; set; }

    public bool IsWorkRunning { get; set; }

    public bool IsWorkPaused { get; set; }

    public object WorkSettingView { get; private set; }

    #endregion

    #region 命令申明

    public DelegateCommand<Connector> StartConnectionCommand { get; private set; }
    public DelegateCommand CreateConnectionCommand { get; private set; }
    public DelegateCommand<Connector> DisconnectConnectorCommand { get; private set; }

    public DelegateCommand DeleteSelectionCommand { get; private set; }
    public DelegateCommand GroupSelectionCommand { get; private set; }

    public DelegateCommand UnGroupSelectionCommand { get; private set; }


    public DelegateCommand ClearLogsCommand { get; private set; }

    public DelegateCommand RunWorkCommand { get; private set; }

    public DelegateCommand PauseWorkCommand { get; private set; }

    public DelegateCommand ResumeWorkCommand { get; private set; }

    public DelegateCommand StopWorkCommand { get; private set; }


    public DelegateCommand<string> ToolsAlignCommand { get; private set; }

    public DelegateCommand ShowToolSettingViewCommand { get; private set; }

    public int TabSelectedIndex { get; set; }

    public override string WorkName { get; set; } = "工作流引擎";

    public override WorkTypes ToolType => throw new NotImplementedException();

    #endregion

    #region 构造初始化


    public WorkFlowEngine()
    {
        InitFields();
        InitProperties();
        InitCommands();
        InitEvents();
    }



    protected override void InitFields()
    {

    }


    protected override void InitProperties()
    {
        BindingOperations.EnableCollectionSynchronization(NormalLogs, normalLogslocker);
        BindingOperations.EnableCollectionSynchronization(DebugLogs, debugLogslocker);
        BindingOperations.EnableCollectionSynchronization(WarnningLogs, warnningLogslocker);
        BindingOperations.EnableCollectionSynchronization(ErrorLogs, errorLogslocker);
        BindingOperations.EnableCollectionSynchronization(ExceptionLogs, exceptionLogslocker);
    }

    protected override void InitCommands()
    {
        StartConnectionCommand = new DelegateCommand<Connector>(StartConnection, CanStartConnection);
        CreateConnectionCommand = new DelegateCommand(CreateConnection, CanCreateConnection);

        DisconnectConnectorCommand = new DelegateCommand<Connector>(DisconnectConnector);

        DeleteSelectionCommand = new DelegateCommand(DeleteSelection, CanDeleteSelection);
        GroupSelectionCommand = new DelegateCommand(GroupSelectedTools, CanDeleteSelection);

        ToolsAlignCommand = new DelegateCommand<string>(ToolsAlign, CanOperateTools)
            .ObservesProperty(() => SelectedTools);

        RunWorkCommand = new DelegateCommand(RunWork, CanRunWork)
            .ObservesProperty(() => IsWorkRunning);

        PauseWorkCommand = new DelegateCommand(PauseWork, CanPauseWork)
            .ObservesProperty(() => IsWorkRunning)
            .ObservesProperty(() => IsWorkPaused);

        ResumeWorkCommand = new DelegateCommand(ResumeWork, CanResumeWork)
            .ObservesProperty(() => IsWorkPaused);

        StopWorkCommand = new DelegateCommand(StopWork, CanStopWork)
            .ObservesProperty(() => IsWorkRunning);

        ClearLogsCommand = new DelegateCommand(ClearLogs);

    }



    private void InitEvents()
    {

        SelectedTools.WhenAdded((e) =>
        {
            if (e is WorkGroup group)
            {
                WorkSettingView = new WorkGroupSettingView()
                {
                    WorkGroup = group,
                };
            }
            RaisePropertyChanged(nameof(SelectedTools));
        });

        SelectedTools.WhenRemoved((e) =>
        {
            WorkSettingView = null;
            RaisePropertyChanged(nameof(SelectedTools));
        });

        SelectedTools.WhenCleared((e) =>
        {
            WorkSettingView = null;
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
            //所有连接中,以这个连接的输出点为输出点的连接数量
            int outCount = Connections.Count(con => con.Output == c.Output);
            //假如以这个连接的输出点为输出点的连接数量为0,则应该设置该输出连接点为未连接状态
            if (outCount == 0)
            {
                c.Output.IsConnected = false;
            }
            c.Input.IsConnected = false;
            c.Output.Observers.Remove(c.Input);
        });

        Children.WhenAdded(x =>
        {
            x.Inputs.WhenRemoved(RemoveConnection);

            void RemoveConnection(Connector i)
            {
                var c = Connections.Where(con => con.Input == i || con.Output == i).ToList();
                c.ForEach(con => Connections.Remove(con));
            }
        });

        Children.WhenRemoved(x =>
        {
            foreach (Connector input in x.Inputs)
            {
                DisconnectConnector(input);
            }
            foreach (Connector output in x.Outputs)
            {
                DisconnectConnector(output);
            }
        });

        LogServices.SubLogs(OnLogArrived);
    }

    private void OnLogArrived(LogModel log)
    {
        switch (log.LogType)
        {
            case LogTypes.Normal:
                PushInfoToUI(NormalLogs, normalLogslocker, log);
                break;
            case LogTypes.Debug:
                PushInfoToUI(DebugLogs, debugLogslocker, log);
                break;
            case LogTypes.Warning:
                PushInfoToUI(WarnningLogs, warnningLogslocker, log);
                break;
            case LogTypes.Error:
                PushInfoToUI(ErrorLogs, errorLogslocker, log);
                break;
            case LogTypes.Exception:
                PushInfoToUI(ExceptionLogs, exceptionLogslocker, log);
                break;

            default:
                break;
        }
    }

    /// <summary>将日志信息推送到UI</summary>
    private void PushInfoToUI(ObservableCollection<LogModel> logs, object locker, LogModel log)
    {
        lock (locker)
        {
            logs.Add(log);
            if (logs.Count > 4096)
            {
                logs.Clear();
            }
        }
    }

    #endregion

    #region 方法实现

    #region 工作流设计


    private void CreateConnection()
    {
        CreateConnection(PendingConnection.Source, PendingConnection.Target);
    }

    private bool CanCreateConnection()
    {
        return CanCreateConnection(PendingConnection.Source, PendingConnection.Target);
    }

    private void StartConnection(Connector model)
    {
        PendingConnection.IsVisible = true;
    }

    private bool CanStartConnection(Connector model)
    {
        return (!IsWorkRunning && !IsWorkPaused) && model != null && !(model.IsConnected && model.IsInput);
    }

    private void DisconnectConnector(Connector connector)
    {
        var connections = Connections.Where(c => c.Input == connector || c.Output == connector).ToList();
        connections.ForEach(c => Connections.Remove(c));
    }


    private void DeleteSelection()
    {
        var selected = SelectedTools.ToList();
        selected.ForEach(o =>
        {
            if (o is WorkRoot workRoot)
            {
                NoticeBoxService.ShowInfos("程序入口不可删除！");
                return;
            }
            Children.Remove(o);
        });
    }

    private bool CanDeleteSelection()
    {
        return (!IsWorkRunning && !IsWorkPaused) && SelectedTools != null && SelectedTools.Count > 0;
    }

    private void GroupSelectedTools()
    {
        var selected = SelectedTools.ToList();
        Rect bounding = selected.GetBoundingBox(50);
        var toolGroup = new WorkGroup
        {
            Location = bounding.Location,
            DesiredSize = new Size(bounding.Width, bounding.Height)
        };
        AddWork(toolGroup);
    }


    private void ToolsAlign(string obj)
    {
        if (!SelectedTools.Any())
        {
            return;
        }

        switch (obj)
        {
            case "左对齐":
                double leftMin = SelectedTools.Min(x => x.Location.X);
                foreach (WorkBase tool in SelectedTools)
                {
                    tool.Location = new Point(leftMin, tool.Location.Y);
                }
                break;
            case "右对齐":
                double leftMax = SelectedTools.Max(x => x.Location.X);
                foreach (WorkBase tool in SelectedTools)
                {
                    tool.Location = new Point(leftMax, tool.Location.Y);
                }
                break;
            case "上对齐":
                double topMin = SelectedTools.Min(x => x.Location.Y);
                foreach (WorkBase tool in SelectedTools)
                {
                    tool.Location = new Point(tool.Location.X, topMin);
                }
                break;
            case "下对齐":
                double topMax = SelectedTools.Max(x => x.Location.Y);
                foreach (WorkBase tool in SelectedTools)
                {
                    tool.Location = new Point(tool.Location.X, topMax);
                }
                break;
            case "组合":
                var selected = SelectedTools.ToList();
                Rect bounding = selected.GetBoundingBox(50);
                var toolGroup = new WorkGroup
                {
                    Location = bounding.Location,
                    DesiredSize = new Size(bounding.Width, bounding.Height)
                };
                AddWork(toolGroup);
                break;
            case "取消组合":
                WorkBase group = SelectedTools.FirstOrDefault(x => x is WorkGroup);
                if (group != null)
                {
                    Children.Remove(group);
                }
                break;
            default:
                break;
        }
    }

    private bool CanOperateTools(string obj)
    {
        return SelectedTools != null && SelectedTools.Count > 1;
    }

    internal bool CanCreateConnection(Connector source, Connector target)
    {
        if (target == null)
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
        return true;
    }

    internal void CreateConnection(Connector source, Connector target)
    {
        if (target == null)
        {
            //PendingConnection.IsVisible = true;
            //ToolsMenu.OpenAt(PendingConnection.TargetLocation);
            //ToolsMenu.Closed += OnOperationsMenuClosed;
            return;
        }

        Connector input = source.IsInput ? source : target;
        Connector output = target.IsInput ? source : target;

        PendingConnection.IsVisible = false;

        DisconnectConnector(input);

        Connections.Add(new Connection(input, output));
    }

    #endregion


    #region 工作运行控制

    private bool CanRunWork()
    {
        return !IsWorkRunning;
    }


    private async void RunWork()
    {
        IsWorkRunning = true;
        var result = await StartRunAsync();
        if (!result.IsSuccess)
        {
            NoticeBoxService.ShowError(result.Message);
        }

        LogServices.LogNormal($"工作流运行完成,{result.Message}");
        IsWorkRunning = false;

    }



    public override async Task<OperateResult> StartRunAsync()
    {
        OperateResult result = new();
        foreach (var work in Children)
        {
            var tempResult = await work.StartRunAsync();
            if (!tempResult.IsSuccess)
            {
                return tempResult;
            }
        }
        WorkState = WorkStates.Running;
        result.IsSuccess = true;
        return result;
    }


    public async Task<OperateResult> ParallelStartAsync()
    {
        OperateResult result = new();
        var tasks = Children.Select(x => x.StartRunAsync());
        var results = await Task.WhenAll(tasks);
        if (results.Any(r => r.IsSuccess == false))
        {
            WorkState = WorkStates.Error;
            var failures = results.Where(r => !r.IsSuccess);
            StringBuilder stringBuilder = new();
            foreach (var item in failures)
            {
                stringBuilder.AppendLine(item.Message);
            }
            result.Message = stringBuilder.ToString();
            return result;
        }
        WorkState = WorkStates.Running;
        result.IsSuccess = true;
        return result;
    }


    private bool CanPauseWork()
    {
        return IsWorkRunning && !IsWorkPaused;
    }

    private async void PauseWork()
    {
        var result = await PauseRunAsync();
        if (!result.IsSuccess)
        {
            NoticeBoxService.ShowError(result.Message);
        }
        LogServices.LogNormal($"工作流运行已经暂停,{result.Message}");
        IsWorkPaused = true;
    }

    public override async Task<OperateResult> PauseRunAsync()
    {
        OperateResult result = new();
        var tasks = Children.Select(x => x.PauseRunAsync());
        var results = await Task.WhenAll(tasks);
        if (results.Any(r => r.IsSuccess == false))
        {
            WorkState = WorkStates.Error;
            var failures = results.Where(r => !r.IsSuccess);
            StringBuilder stringBuilder = new();
            foreach (var item in failures)
            {
                stringBuilder.AppendLine(item.Message);
            }
            result.Message = stringBuilder.ToString();
            return result;
        }
        WorkState = WorkStates.Paused;
        result.IsSuccess = true;
        return result;
    }


    private bool CanResumeWork()
    {
        return IsWorkRunning && IsWorkPaused;
    }

    private async void ResumeWork()
    {
        var result = await ResumeRunAsync();
        if (!result.IsSuccess)
        {
            NoticeBoxService.ShowError(result.Message);
        }
        LogServices.LogNormal($"工作流已恢复运行,{result.Message}");
        IsWorkPaused = false;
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
        return result;
    }


    private bool CanStopWork()
    {
        return IsWorkRunning;
    }

    private async void StopWork()
    {
        var result = await StopRunAsync();
        if (!result.IsSuccess)
        {
            NoticeBoxService.ShowError(result.Message);
        }
        LogServices.LogNormal($"工作流运行已经暂停,{result.Message}");
        IsWorkRunning = false;
        if (IsWorkPaused)
        {
            IsWorkPaused = false;
        }
    }

    public override async Task<OperateResult> StopRunAsync()
    {
        OperateResult result = new();
        var tasks = Children.Select(x => x.StopRunAsync());
        var results = await Task.WhenAll(tasks);
        if (results.Any(r => r.IsSuccess == false))
        {
            WorkState = WorkStates.Error;
            var failures = results.Where(r => !r.IsSuccess);
            StringBuilder stringBuilder = new();
            foreach (var item in failures)
            {
                stringBuilder.AppendLine(item.Message);
            }
            result.Message = stringBuilder.ToString();
            return result;
        }
        WorkState = WorkStates.Stopped;
        result.IsSuccess = true;
        return result;
    }


    #endregion


    internal void ClearChildren()
    {
        Children.Clear();
    }

    internal void AddWork(WorkBase job)
    {
        Children.Add(job);
        job.IndexInParent = Children.IndexOf(job) + 1;
    }

    internal void RemoveWork(WorkBase job)
    {
        Children.Remove(job);
    }

    private void ClearLogs()
    {
        var ask = "是否清空--信息？";
        switch (TabSelectedIndex)
        {
            case 0:
                ask = ask.Replace("--", "输出");
                break;
            case 1:
                ask = ask.Replace("--", "调试");
                break;
            case 2:
                ask = ask.Replace("--", "警告");
                break;
            case 3:
                ask = ask.Replace("--", "错误");
                break;
            case 4:
                ask = ask.Replace("--", "异常");
                break;
            default:
                break;
        }

        if (MsgBoxService.ShowAsk(ask) == false)
        {
            return;
        }

        switch (TabSelectedIndex)
        {
            case 0:
                NormalLogs.Clear();
                break;
            case 1:
                DebugLogs.Clear();
                break;
            case 2:
                WarnningLogs.Clear();
                break;
            case 3:
                ErrorLogs.Clear();
                break;
            case 4:
                ExceptionLogs.Clear();
                break;
            default:
                break;
        }
    }




    #endregion
}