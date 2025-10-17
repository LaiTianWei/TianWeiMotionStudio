namespace iPEBGMotionStudio.Models;

public class LogModel
{

    public LogTypes LogType { get; }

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
