namespace iPEBGMotionStudio.Models;

public class LogModel
{

    public LogTypes LogType { get; }

    public string LogTypeString => LogType switch
    {
        LogTypes.Infos => "消息",
        LogTypes.Warning => "警告",
        LogTypes.Error => "错误",
        LogTypes.Debug => "调试",
        LogTypes.Exception => "异常",
        _ => "未知",
    };

    public string Info { get; }

    public LogModel()
    {

    }

    public LogModel(LogTypes type, DateTime time, string info)
    {
        LogType = type;
        Info = $"【{time:yyyy-MM-dd HH:mm:ss.fff}】: {info}";
    }
}
