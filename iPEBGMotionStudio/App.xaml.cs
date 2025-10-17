global using iPEBGMotionStudio.Models;
global using iPEBGMotionStudio.Collections;
global using iPEBGMotionStudio.ViewModels;
global using iPEBGMotionStudio.Extensions;
global using iPEBGMotionStudio.Service;
global using System;
global using System.Collections.Generic;
global using System.Linq;
global using System.Threading.Tasks;
global using System.Windows;
global using TianWeiToolsPro.Common.Commands;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Threading;
using TianWeiToolsPro.Common.Extensions;
using TianWeiToolsPro.Service;

namespace iPEBGMotionStudio;



public partial class App : Application
{
    // ShowWindow 参数  激活并显示窗口。
    // 如果窗口最小化、最大化或排列，系统会将其还原到其原始大小和位置。
    // 还原最小化窗口时，应用程序应指定此标志。
    public const int WindowRestore = 9;

    const string EnvironmentPath = "Path";


    [DllImport("user32.dll ")]
    //设置窗体置顶
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    /// <summary>
    /// 设置指定窗口的显示状态。
    /// </summary>
    /// <param name="hWnd">窗口的句柄</param>
    /// <param name="nCmdShow">控制窗口的显示方式，详情请查微软官网</param>
    /// <returns></returns>
    [DllImport("User32.dll")]
    public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);


    public static MainWindow MainView { get; private set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);


        //UI线程未捕获异常处理事件
        DispatcherUnhandledException += new DispatcherUnhandledExceptionEventHandler(App_DispatcherUnhandledException);

        //非UI线程未捕获异常处理事件
        AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);

        //Task线程内未捕获异常处理事件
        TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;


        // 单实例运行程序
        SingleInstaceRun();

    }


    /// <summary> 程序单实例运行，如果发现已经运动一个实例，则激活已经启动的实例，退出当前实例 </summary>
    private static void SingleInstaceRun()
    {
        //单例模式
        var name = Process.GetCurrentProcess().ProcessName;
        var process = Process.GetProcessesByName(name);
        if (process == null || process.Length <= 1)
        {
            MainView = new MainWindow();
            MainView.Show();
            return;
        }

        foreach (var item in process)
        {
            IntPtr handle = item.MainWindowHandle;
            if (handle != IntPtr.Zero)
            {
                SetForegroundWindow(handle);
                ShowWindow(handle, WindowRestore);
                break;
            }
        }
        Current.Shutdown();
    }


    private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        try
        {
            e.Handled = true;
            MsgBoxService.ShowException(e.Exception);
        }
        catch (Exception ex)
        {
            //此时程序出现严重异常，将强制结束退出
            MsgBoxService.ShowException(ex);
            Environment.Exit(0);
        }
    }

    private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.IsTerminating)
        {
            MsgBoxService.ShowException("程序发生异常，请注意,程序将强制结束！");
            e.ExceptionObject.ToString().LogError();
            Environment.Exit(0);
        }
        if (e.ExceptionObject is Exception exception)
        {
            MsgBoxService.ShowException(exception);
            Environment.Exit(0);
        }
        else
        {
            MsgBoxService.ShowException(e.ExceptionObject.ToString());
            e.ExceptionObject.ToString().LogError();
            Environment.Exit(0);
        }
    }

    private void TaskScheduler_UnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
    {
        MsgBoxService.ShowException(e.Exception);
        //设置该异常已察觉（这样处理后就不会引起程序崩溃）
        e.SetObserved();
    }
}
