using iPEBGMotionStudio.Controls;
using iPEBGMotionStudio.Services;
using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.Windows.Data;

namespace iPEBGMotionStudio.Views;


public partial class LogModuleView : UserControlBase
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

    public int LogSelectedIndex { get; set; }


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
    }


    protected override void InitProperties()
    {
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


    #endregion

    #region 方法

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
