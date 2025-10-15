using TianWeiToolsPro.Common.Extensions;
using TianWeiToolsPro.Controls;

namespace TianWeiToolsPro.Service;

public class NoticeBoxService
{
    public static void ShowInfos(string title, string msg, double time = 3.0)
    {
        NoticeBox.ShowAsync(InfoType.Info, title, msg, time);
    }

    public static void ShowInfos(string msg, double time = 3.0)
    {
        NoticeBox.ShowAsync(InfoType.Info, "提示！", msg, time);
    }

    public static void ShowWarning(string msg, double time = 3.0)
    {
        NoticeBox.ShowAsync(InfoType.Warning, "警告！", msg, time);
    }

    public static void ShowError(string msg, double time = 3.0)
    {
        msg.LogError();
        NoticeBox.ShowAsync(InfoType.Error, "错误！", msg, time);
    }

    public static void ShowException(Exception ex, double time = 3.0)
    {
        ex.LogFatal();
        NoticeBox.ShowAsync(InfoType.Error, "异常！", ex.Message, time);
    }

}
