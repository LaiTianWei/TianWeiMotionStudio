using iPEBGMotionStudio.Controls;
using iPEBGMotionStudio.Services;
using System.Windows.Data;
using System.Windows.Threading;

namespace iPEBGMotionStudio.Views;


public partial class LogModuleView : UserControlBase
{

    #region 字段

    private readonly object logLock = new();
    private readonly List<LogModel> logCahe = [];


    #endregion

    #region 属性

    public ObservableRangeCollection<LogModel> Logs { get; set; } = [];

    public LogTypes DisplayLogTypes { get; set; } = LogTypes.Infos|LogTypes.Debug|LogTypes.Warnning|LogTypes.Error|LogTypes.Exception;

    public bool IsShowInfos
    {
        get => DisplayLogTypes.HasFlag(LogTypes.Infos);
        set
        {
            if (value)
            {
                DisplayLogTypes |= LogTypes.Infos;
            }
            else
            {
                DisplayLogTypes &= ~LogTypes.Infos;
            }
            RefreshLogs();
        }
    }

    public bool IsShowDebugInfos
    {
        get => DisplayLogTypes.HasFlag(LogTypes.Debug);
        set
        {
            if (value)
            {
                DisplayLogTypes |= LogTypes.Debug;
            }
            else
            {
                DisplayLogTypes &= ~LogTypes.Debug;
            }

            RefreshLogs();
        }
    }

    public bool IsShowWarnningInfos
    {
        get => DisplayLogTypes.HasFlag(LogTypes.Warnning);
        set
        {
            if (value)
            {
                DisplayLogTypes |= LogTypes.Warnning;
            }
            else
            {
                DisplayLogTypes &= ~LogTypes.Warnning;
            }

            RefreshLogs();
        }
    }

    public bool IsShowErrorInfos
    {
        get => DisplayLogTypes.HasFlag(LogTypes.Error);
        set
        {
            if (value)
            {
                DisplayLogTypes |= LogTypes.Error;
            }
            else
            {
                DisplayLogTypes &= ~LogTypes.Error;
            }

            RefreshLogs();
        }
    }

    public bool IsShowExceptionInfos
    {
        get => DisplayLogTypes.HasFlag(LogTypes.Exception);
        set
        {
            if (value)
            {
                DisplayLogTypes |= LogTypes.Exception;
            }
            else
            {
                DisplayLogTypes &= ~LogTypes.Exception;
            }
            RefreshLogs();
        }
    }


    #endregion

    #region 命令


    public DelegateCommand ClearLogsCommand { get; private set; }

    public LogModuleView()
    {
        InitializeComponent();
        Init();
        DataContext = this;
        //StartLogTest();
    }

    private static void StartLogTest()
    {
        // VSTHRD110: 持有任务引用以观察结果（如需）
        Task logTestTask = Task.Run(async () =>
        {
            while (true)
            {
                LogServices.LogNormal("这是一个信息测试日志");
                LogServices.LogException("这是一个异常测试日志");
                LogServices.LogError("这是一个错误测试日志");
                LogServices.LogWarning("这是一个警告测试日志");
                LogServices.LogDebug("这是一个调试测试日志");
                await Task.Delay(5).ConfigureAwait(false); // 非阻塞等待，更省资源
            }
        });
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
            if (logCahe.Count > 8096)
            {
                logCahe.RemoveRange(0, 2024);
            }
            if (ShouldDisplayLog(log))
            {
                Logs.Add(log);
            }
            if (Logs.Count > 4096)
            {
                Logs.RemoveRange(0, 1024);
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
        lock (logLock)
        {
            Logs.Clear();
            var filteredLogs = logCahe.Where(ShouldDisplayLog).ToList();
            if (filteredLogs.Count > 0)
            {
                Logs.AddRange(filteredLogs);
            }
        }
    }


    private bool ShouldDisplayLog(LogModel log)
    {
        return DisplayLogTypes.HasFlag(log.LogType);
    }
    private static Task StartLogTestAsync()
    {
        // 返回一个“常驻”的后台任务；调用方可选择是否等待
        return Task.Run(async () =>
        {
            while (true)
            {
                LogServices.LogNormal("这是一个信息测试日志");
                LogServices.LogException("这是一个异常测试日志");
                LogServices.LogError("这是一个错误测试日志");
                LogServices.LogWarning("这是一个警告测试日志");
                LogServices.LogDebug("这是一个调试测试日志");
                await Task.Delay(5).ConfigureAwait(false);
            }
        });
    }

    #endregion

}
