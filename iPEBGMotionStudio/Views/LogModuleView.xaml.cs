using iPEBGMotionStudio.Controls;
using iPEBGMotionStudio.Models;
using iPEBGMotionStudio.Services;
using Nodify.Shared;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Data;
using System.Windows.Threading;

namespace iPEBGMotionStudio.Views;


public partial class LogModuleView : UserControlBase
{

    #region 字段

    private readonly object logLock = new();
    private readonly List<LogModel> logCahe = [];
    private readonly DispatcherTimer logUpdateTimer;


    #endregion

    #region 属性

    public ObservableRangeCollection<LogModel> Logs { get; } = [];

    private bool isShowInfos = true;
    public bool IsShowInfos
    {
        get => isShowInfos;
        set
        {
            if (isShowInfos != value)
            {
                isShowInfos = value;
                RefreshLogs();
            }
        }
    }

    private bool isShowDebugInfos = true;
    public bool IsShowDebugInfos
    {
        get => isShowDebugInfos;
        set
        {
            if (isShowDebugInfos != value)
            {
                isShowDebugInfos = value;
                RefreshLogs();
            }
        }
    }

    private bool isShowWarnningInfos = true;
    public bool IsShowWarnningInfos
    {
        get => isShowWarnningInfos;
        set
        {
            if (isShowWarnningInfos != value)
            {
                isShowWarnningInfos = value;
                RefreshLogs();
            }
        }
    }

    private bool isShowErrorInfos = true;
    public bool IsShowErrorInfos
    {
        get => isShowErrorInfos;
        set
        {
            if (isShowErrorInfos != value)
            {
                isShowErrorInfos = value;
                RefreshLogs();
            }
        }
    }

    private bool isShowExceptionInfos = true;
    public bool IsShowExceptionInfos
    {
        get => isShowExceptionInfos;
        set
        {
            if (isShowExceptionInfos != value)
            {
                isShowExceptionInfos = value;
                RefreshLogs();
            }
        }
    }


    #endregion

    #region 命令


    public DelegateCommand ClearLogsCommand { get; private set; }

    #endregion

    #region 初始化

    public LogModuleView()
    {
        InitializeComponent();
        Init();
        DataContext = this;

        logUpdateTimer = new DispatcherTimer(DispatcherPriority.Background, Dispatcher)
        {
            Interval = TimeSpan.FromMilliseconds(200)
        };
        logUpdateTimer.Tick += OnUpdateTimerTick;
        logUpdateTimer.Start();
    }


    protected override void InitProperties()
    {
        BindingOperations.EnableCollectionSynchronization(Logs, logLock);
    }

    protected override void InitCommands()
    {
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
        lock (logLock)
        {
            logCahe.Add(log);
        }
    }

    private void OnUpdateTimerTick(object sender, EventArgs e)
    {
        List<LogModel> newLogs;
        lock (logLock)
        {
            if (logCahe.Count == 0)
                return;

            newLogs = [.. logCahe];
            logCahe.Clear();
            var logsToAdd = newLogs.Where(ShouldDisplayLog).ToList();
            if (logsToAdd.Count > 0)
            {
                Logs.AddRange(logsToAdd);
            }

            if (Logs.Count > 4096)
            {
                Logs.RemoveRange(Logs.Take(1024));
            }
        }
    }

    #endregion

    #region 方法

    private void ClearLogs()
    {
        lock (logLock)
        {
            logCahe.Clear();
            Logs.Clear();
        }
    }

    private void RefreshLogs()
    {
        // 停止定时器以防止在刷新时发生冲突
        logUpdateTimer.Stop();

        // 立即处理所有挂起的日志
        OnUpdateTimerTick(null, EventArgs.Empty);

        lock (logLock)
        {
            var allLogs = Logs.Concat(logCahe).ToList();
            Logs.Clear();
            logCahe.Clear();

            var filteredLogs = allLogs.Where(ShouldDisplayLog).ToList();
            Logs.AddRange(filteredLogs);
            
            // 将未显示的日志放回缓存
            var unshownLogs = allLogs.Except(filteredLogs);
            logCahe.AddRange(unshownLogs);
        }

        logUpdateTimer.Start();
    }

    private bool ShouldDisplayLog(LogModel log)
    {
        return log.LogType switch
        {
            LogTypes.Infos => IsShowInfos,
            LogTypes.Debug => IsShowDebugInfos,
            LogTypes.Warning => IsShowWarnningInfos,
            LogTypes.Error => IsShowErrorInfos,
            LogTypes.Exception => IsShowExceptionInfos,
            _ => true,
        };
    }


    #endregion

}
