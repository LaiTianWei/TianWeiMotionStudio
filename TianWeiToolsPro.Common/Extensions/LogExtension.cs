using Serilog;

namespace TianWeiToolsPro.Common.Extensions;


public static class LogExtension
{
    static LogExtension()
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Verbose()
            .WriteTo.File($"{Directory.GetCurrentDirectory()}\\Logs\\Log.txt",
            fileSizeLimitBytes: 1024 * 1024,
            outputTemplate: "【{Timestamp:yyyy-MM-dd HH:mm:ss}】【{Level:u3}】【{Message:lj}】{NewLine}{Exception}{NewLine}",
            rollingInterval: RollingInterval.Day)
            .CreateLogger();
    }


    public static void LogInfo(this string msg)
    {
        Log.Information(msg);
    }

    public static void LogDebug(this string msg)
    {
        Log.Debug(msg);
    }

    public static void LogWarning(this string msg)
    {
        Log.Warning(msg);
    }

    public static void LogError(this string msg)
    {
        Log.Error(msg);
    }

    public static void LogError(this Exception ex, string msg = null)
    {
        if (string.IsNullOrEmpty(msg))
        {
            Log.Error(ex, ex.Message);
        }
        else
        {
            Log.Error(ex, msg);
        }
    }

    /// <summary>将异常打印到LOG文件 </summary>
    public static void LogException(this Exception ex, string msg = null)
    {
        if (string.IsNullOrEmpty(msg))
        {
            Log.Fatal(ex, ex.Message);
        }
        else
        {
            Log.Fatal(ex, msg);
        }
    }

    /// <summary>将异常打印到LOG文件 </summary>
    public static void LogFatal(this Exception ex, string msg = null)
    {
        if (string.IsNullOrEmpty(msg))
        {
            Log.Fatal(ex, ex.Message);
        }
        else
        {
            Log.Fatal(ex, msg);
        }
    }
}
