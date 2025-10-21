using iPEBGMotionStudio.Controls;
using iPEBGMotionStudio.Services;
using Nodify;
using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.Windows.Data;
using System.Windows.Input;
using TianWeiToolsPro.Common.Models;
using TianWeiToolsPro.Service;


namespace iPEBGMotionStudio.Views;

/// <summary>
/// Page1.xaml 的交互逻辑
/// </summary>
public partial class FlowEditView : UserControlBase
{


    #region 字段

    private readonly ConcurrentDictionary<LogTypes, (ObservableCollection<LogModel> Collection, object Lock)> logsRegistry = new();

    #endregion

    #region 属性

    public ObservableCollection<LogModel> NormalLogs { get; } = [];

    public ObservableCollection<LogModel> DebugLogs { get; } = [];

    public ObservableCollection<LogModel> WarnningLogs { get; } = [];

    public ObservableCollection<LogModel> ErrorLogs { get; } = [];

    public ObservableCollection<LogModel> ExceptionLogs { get; } = [];

    public WorkFlowEngine EditingEngine { get; set; } = new WorkFlowEngine();

    public int TabSelectedIndex { get; set; }


    #endregion

    #region 命令

    public DelegateCommand RunWorkCommand { get; private set; }

    public DelegateCommand PauseWorkCommand { get; private set; }

    public DelegateCommand ResumeWorkCommand { get; private set; }

    public DelegateCommand StopWorkCommand { get; private set; }


    public DelegateCommand<string> ToolsAlignCommand { get; private set; }

    public DelegateCommand ClearLogsCommand { get; private set; }

    #endregion

    #region 初始化

    public FlowEditView()
    {
        InitializeComponent();
        Init();
        DataContext = this;
    }


    protected override void Init()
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
        EditingEngine.AddWork(new WorkRoot());

        logsRegistry[LogTypes.Normal] = (NormalLogs, new object());
        logsRegistry[LogTypes.Debug] = (DebugLogs, new object());
        logsRegistry[LogTypes.Warning] = (WarnningLogs, new object());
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
            .ObservesProperty(() => EditingEngine.IsWorkRunning);

        PauseWorkCommand = new DelegateCommand(PauseWork, CanPauseWork)
            .ObservesProperty(() => EditingEngine.IsWorkRunning)
            .ObservesProperty(() => EditingEngine.IsWorkPaused);

        ResumeWorkCommand = new DelegateCommand(ResumeWork, CanResumeWork)
            .ObservesProperty(() => EditingEngine.IsWorkPaused);

        StopWorkCommand = new DelegateCommand(StopWork, CanStopWork)
            .ObservesProperty(() => EditingEngine.IsWorkRunning);

        ClearLogsCommand = new DelegateCommand(ClearLogs);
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
        return !EditingEngine.IsWorkRunning;
    }


    private async void RunWork()
    {
        var result = await EditingEngine.StartRunAsync();
        if (!result.IsSuccess)
        {
            NoticeBoxService.ShowError(result.Message);
        }
        LogServices.LogNormal($"工作流运行完成,{result.Message}");
    }


    private bool CanPauseWork()
    {
        return EditingEngine.IsWorkRunning && !EditingEngine.IsWorkPaused;
    }

    private async void PauseWork()
    {
        var result = await EditingEngine.PauseRunAsync();
        if (!result.IsSuccess)
        {
            NoticeBoxService.ShowError(result.Message);
        }
        LogServices.LogNormal($"工作流运行已经暂停,{result.Message}");
    }



    private bool CanResumeWork()
    {
        return EditingEngine.IsWorkRunning && EditingEngine.IsWorkPaused;
    }

    private async void ResumeWork()
    {
        var result = await EditingEngine.ResumeRunAsync();
        if (!result.IsSuccess)
        {
            NoticeBoxService.ShowError(result.Message);
        }
        LogServices.LogNormal($"工作流已恢复运行,{result.Message}");
    }



    private bool CanStopWork()
    {
        return EditingEngine.IsWorkRunning;
    }

    private async void StopWork()
    {
        var result = await EditingEngine.StopRunAsync();
        if (!result.IsSuccess)
        {
            NoticeBoxService.ShowError(result.Message);
        }
        LogServices.LogNormal($"工作流已恢复运行,{result.Message}");
    }

    #endregion


    private void ClearLogs()
    {
        // 将索引转换为 LogTypes 枚举
        if (Enum.IsDefined(typeof(LogTypes), TabSelectedIndex))
        {
            var logType = (LogTypes)TabSelectedIndex;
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

