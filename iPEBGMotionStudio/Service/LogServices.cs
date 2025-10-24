using Serilog;
using Serilog.Core;
using Serilog.Filters;
using System.IO;
using System.Threading.Tasks.Dataflow;
using TianWeiToolsPro.Service;

namespace iPEBGMotionStudio.Services;


public static class LogServices
{
    private static int currrentDay = DateTime.Now.Day;

    private const long FileSizeLimit = 1024 * 1024 * 32;

    private static readonly string logRootPath = Path.Combine(Environment.CurrentDirectory, "Logs");

    private static readonly string split = new('=', 100);

    private static readonly string serilogOutputTemplate = split +
        "{NewLine}【{Timestamp:yyyy-MM-dd HH:mm:ss.fff}】:" +
        "{NewLine}{Message}" +
        "{NewLine}{NewLine}";


    private static Logger logger;


    private static readonly DataflowBlockOptions logBufferBlockOptions = new()
    {
        BoundedCapacity = 512,
    };

    public static BufferBlock<LogModel> LogBufferBlock { private set; get; } = new(logBufferBlockOptions);


    private static string LogFilePath(LogTypes logType)
    {
        return $@"{logRootPath}\{logType}\{DateTime.Now:yyyyMMdd}\log.txt";
    }


    static LogServices()
    {
        InitLogger();
    }


    private static void InitLogger()
    {
        logger = new LoggerConfiguration()
            .MinimumLevel.Verbose()
            .WriteTo.Logger(lg => lg.Filter.ByIncludingOnly(Matching.WithProperty<LogTypes>("position", p => p == LogTypes.Infos))
                .WriteTo.File(
                LogFilePath(LogTypes.Infos),
                outputTemplate: serilogOutputTemplate,
                fileSizeLimitBytes: FileSizeLimit,
                rollOnFileSizeLimit: true))

            .WriteTo.Logger(lg => lg.Filter.ByIncludingOnly(Matching.WithProperty<LogTypes>("position", p => p == LogTypes.Debug))
                .WriteTo.File(
                LogFilePath(LogTypes.Debug),
                outputTemplate: serilogOutputTemplate,
                fileSizeLimitBytes: FileSizeLimit,
                rollOnFileSizeLimit: true))

            .WriteTo.Logger(lg => lg.Filter.ByIncludingOnly(Matching.WithProperty<LogTypes>("position", p => p == LogTypes.Warnning))
                .WriteTo.File(
                LogFilePath(LogTypes.Warnning),
                outputTemplate: serilogOutputTemplate,
                fileSizeLimitBytes: FileSizeLimit,
                rollOnFileSizeLimit: true))

            .WriteTo.Logger(lg => lg.Filter.ByIncludingOnly(Matching.WithProperty<LogTypes>("position", p => p == LogTypes.Error))
                .WriteTo.File(
                LogFilePath(LogTypes.Error),
                outputTemplate: serilogOutputTemplate,
                fileSizeLimitBytes: FileSizeLimit,
                rollOnFileSizeLimit: true))

            .WriteTo.Logger(lg => lg.Filter.ByIncludingOnly(Matching.WithProperty<LogTypes>("position", p => p == LogTypes.Exception))
                .WriteTo.File(
                LogFilePath(LogTypes.Exception),
                outputTemplate: serilogOutputTemplate,
                fileSizeLimitBytes: FileSizeLimit,
                rollOnFileSizeLimit: true))
            .CreateLogger();
    }


    private static bool IsNewDay()
    {
        if (DateTime.Now.Day == currrentDay)
        {
            return false;
        }
        currrentDay = DateTime.Now.Day;
        return true;
    }


    public static void SubLogs(Action<LogModel> action)
    {
        ArgumentNullException.ThrowIfNull(action);

        ExecutionDataflowBlockOptions options = new()
        {
            BoundedCapacity = 512,
            MaxDegreeOfParallelism = Environment.ProcessorCount,
        };
        ActionBlock<LogModel> actionBlock = new(action, options);
        LogBufferBlock.LinkTo(actionBlock, new DataflowLinkOptions { PropagateCompletion = true });
    }


    private static void Log(string infos, LogTypes logType)
    {
        if (IsNewDay())
        {
            InitLogger();
        }
        logger.Information("{position}-->" + infos, logType);
        LogBufferBlock.Post(new LogModel(logType, DateTime.Now, infos));
    }


    public static void LogNormal(string infos)
    {
        Log(infos, LogTypes.Infos);
    }


    public static void LogDebug(string infos)
    {
        Log(infos, LogTypes.Debug);
    }


    public static void LogWarning(string infos)
    {
        Log(infos, LogTypes.Warnning);
    }


    public static void LogError(string infos, bool isShowNoticeBox = false)
    {
        Log(infos, LogTypes.Error);
        if (isShowNoticeBox)
        {
            NoticeBoxService.ShowInfos(infos);
        }
    }


    public static void LogException(string infos, bool isShowNoticeBox = false)
    {
        Log(infos, LogTypes.Exception);
        if (isShowNoticeBox)
        {
            NoticeBoxService.ShowInfos(infos);
        }
    }


    public static void LogException(Exception ex, bool isShowNoticeBox = false)
    {
        Log(ex.ToString(), LogTypes.Exception);
        if (isShowNoticeBox)
        {
            NoticeBoxService.ShowInfos(ex.ToString());
        }
    }

}