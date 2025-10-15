using System.Windows;
using TianWeiToolsPro.Common.Extensions;
using MsgBox = TianWeiToolsPro.Controls.MessageBox;

namespace TianWeiToolsPro.Service;

public class MsgBoxService
{
    private static void DispatcherInvoke(Action action)
    {
        Application.Current.Dispatcher.Invoke(action);
    }

    private static T DispatcherInvoke<T>(Func<T> action)
    {
        return Application.Current.Dispatcher.Invoke(action);
    }


    public static void ShowInfos(string msg)
    {
        DispatcherInvoke(() => new MsgBox().ShowInfo(msg));
    }

    public static void ShowError(string msg)
    {
        DispatcherInvoke(() => new MsgBox().ShowError(msg));
    }

    public static void ShowException(string msg)
    {
        DispatcherInvoke(() => new MsgBox().ShowException(msg));
    }

    public static void ShowException(Exception ex)
    {
        ex.LogFatal();
        DispatcherInvoke(() => new MsgBox().ShowException(ex));
    }

    public static bool ShowAsk(string msg)
    {
        return DispatcherInvoke(() => new MsgBox().ShowAsk(msg));
    }
}
