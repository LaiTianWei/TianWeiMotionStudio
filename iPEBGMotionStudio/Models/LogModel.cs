namespace iPEBGMotionStudio.Models;

public readonly struct LogModel(LogTypes type, DateTime time, string info)
{

    public LogTypes LogType { get; } = type;

    public string Info { get; } = $"【{time:yyyy-MM-dd HH:mm:ss.fff}】: {info}";
}
