using iPEBGMotionStudio.Controls;
using iPEBGMotionStudio.Services;
using Nodify;
using Nodify.Shared;
using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.Windows.Data;
using System.Windows.Input;
using TianWeiToolsPro.Service;
using DelegateCommand = TianWeiToolsPro.Common.Commands.DelegateCommand;


namespace iPEBGMotionStudio.Views;


public partial class WorkFlowEditView : UserControlBase
{
    #region 字段

    private readonly ConcurrentDictionary<LogTypes, (ObservableCollection<LogModel> Collection, object Lock)> logsRegistry = new();

    public event Action<WorkFlowEditView, WorkFlowEngine> OnOpenInnerCalculator;

    #endregion

    #region 属性

    public ObservableCollection<LogModel> NormalLogs { get; } = [];

    public ObservableCollection<LogModel> DebugLogs { get; } = [];

    public ObservableCollection<LogModel> WarnningLogs { get; } = [];

    public ObservableCollection<LogModel> ErrorLogs { get; } = [];

    public ObservableCollection<LogModel> ExceptionLogs { get; } = [];


    public Guid Id { get; } = Guid.NewGuid();

    public string EditorName { get; set; }

    public WorkFlowEditView EditorParent { get; set; }

    public WorkFlowEngine WorkFlowEngine { get; set; }


    #endregion

    #region 命令

    public DelegateCommand RunWorkCommand { get; private set; }

    public DelegateCommand PauseWorkCommand { get; private set; }

    public DelegateCommand ResumeWorkCommand { get; private set; }

    public DelegateCommand StopWorkCommand { get; private set; }


    public DelegateCommand ClearLogsCommand { get; private set; }

    public TianWeiToolsPro.Common.Commands.DelegateCommand<WorkFlowEngine> OpenCalculatorCommand { get; private set; }

    public int LogSelectedIndex { get; set; }

    #endregion

    #region 初始化

    public WorkFlowEditView()
    {
        InitializeComponent();
        Init();
        DataContext = this;
    }

    protected override void InitProperties()
    {
        WorkFlowEngine = new WorkFlowEngine();
        WorkFlowEngine.AddWork(new WorkRoot());
        logsRegistry[LogTypes.Infos] = (NormalLogs, new object());
        logsRegistry[LogTypes.Debug] = (DebugLogs, new object());
        logsRegistry[LogTypes.Warnning] = (WarnningLogs, new object());
        logsRegistry[LogTypes.Error] = (ErrorLogs, new object());
        logsRegistry[LogTypes.Exception] = (ExceptionLogs, new object());
        foreach (var (collection, locker) in logsRegistry.Values)
        {
            BindingOperations.EnableCollectionSynchronization(collection, locker);
        }
    }

    protected override void InitCommands()
    {
        RunWorkCommand = new DelegateCommand(RunWork, CanRunWork)
          .ObservesProperty(() => WorkFlowEngine.IsWorkRunning);

        PauseWorkCommand = new DelegateCommand(PauseWork, CanPauseWork)
            .ObservesProperty(() => WorkFlowEngine.IsWorkRunning)
            .ObservesProperty(() => WorkFlowEngine.IsWorkPaused);

        ResumeWorkCommand = new DelegateCommand(ResumeWork, CanResumeWork)
            .ObservesProperty(() => WorkFlowEngine.IsWorkPaused);

        StopWorkCommand = new DelegateCommand(StopWork, CanStopWork)
            .ObservesProperty(() => WorkFlowEngine.IsWorkRunning);

        ClearLogsCommand = new DelegateCommand(ClearLogs);

        OpenCalculatorCommand = new TianWeiToolsPro.Common.Commands.DelegateCommand<WorkFlowEngine>(calculator => OnOpenInnerCalculator?.Invoke(this, calculator));
    }

    protected override void InitEvents()
    {
        LogServices.SubLogs(OnLogArrived);
    }

    #endregion

    #region  事件


    private void OnLogArrived(LogModel log)
    {
        if (logsRegistry.TryGetValue(log.LogType, out var registryEntry))
        {
            PushInfoToUI(registryEntry.Collection, registryEntry.Lock, log);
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
                // 为了避免UI冻结，一次性移除多个元素比逐个移除更高效
                for (int i = 0; i < 1024; i++)
                {
                    logs.RemoveAt(0);
                }
            }
        }
    }

    private void OnDropNode(object sender, DragEventArgs e)
    {
        if (e.Source is not NodifyEditor editor)
        {
            return;
        }

        if (editor.DataContext is not WorkFlowEngine editingEngine)
        {
            return;
        }

        if (e.Data.GetData(typeof(WorkInfos)) is not WorkInfos toolInfo)
        {
            return;
        }

        WorkBase work = WorkFactory.CreateWork(toolInfo);
        if (work == null)
        {
            return;
        }
        work.Location = editor.GetLocationInsideEditor(e);
        editingEngine.AddWork(work);
        e.Handled = true;
    }

    private void OnNodeDrag(object sender, MouseEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed)
        {
            return;
        }

        if (sender is not FrameworkElement frameworkElement)
        {
            return;
        }

        if (frameworkElement.DataContext is not WorkInfos toolInfo)
        {
            return;
        }

        var data = new DataObject(typeof(WorkInfos), toolInfo);
        DragDrop.DoDragDrop(this, data, DragDropEffects.Copy);
    }

    #endregion

    #region 方法

    #region 工作运行控制

    private bool CanRunWork()
    {
        return !WorkFlowEngine.IsWorkRunning;
    }


    private async void RunWork()
    {
        var result = await WorkFlowEngine.StartRunAsync();
        if (!result.IsSuccess)
        {
            NoticeBoxService.ShowError(result.Message);
        }
        LogServices.LogNormal($"工作流运行完成,{result.Message}");
    }


    private bool CanPauseWork()
    {
        return WorkFlowEngine.IsWorkRunning && !WorkFlowEngine.IsWorkPaused;
    }

    private async void PauseWork()
    {
        var result = await WorkFlowEngine.PauseRunAsync();
        if (!result.IsSuccess)
        {
            NoticeBoxService.ShowError(result.Message);
        }
        LogServices.LogNormal($"工作流运行已经暂停,{result.Message}");
    }



    private bool CanResumeWork()
    {
        return WorkFlowEngine.IsWorkRunning && WorkFlowEngine.IsWorkPaused;
    }

    private async void ResumeWork()
    {
        var result = await WorkFlowEngine.ResumeRunAsync();
        if (!result.IsSuccess)
        {
            NoticeBoxService.ShowError(result.Message);
        }
        LogServices.LogNormal($"工作流已恢复运行,{result.Message}");
    }



    private bool CanStopWork()
    {
        return WorkFlowEngine.IsWorkRunning;
    }

    private async void StopWork()
    {
        var result = await WorkFlowEngine.StopRunAsync();
        if (!result.IsSuccess)
        {
            NoticeBoxService.ShowError(result.Message);
        }
        LogServices.LogNormal($"工作流已停止运行,{result.Message}");
    }

    #endregion


    private void ClearLogs()
    {
        // 将索引转换为 LogTypes 枚举
        if (Enum.IsDefined(typeof(LogTypes), LogSelectedIndex))
        {
            var logType = (LogTypes)LogSelectedIndex;
            if (logsRegistry.TryGetValue(logType, out var registryEntry))
            {
                lock (registryEntry.Lock)
                {
                    registryEntry.Collection.Clear();
                }
            }
        }
    }

    #endregion
}

