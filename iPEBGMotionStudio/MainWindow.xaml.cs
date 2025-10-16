using iPEBGMotionStudio.Views;
using PropertyChanged;
using System.ComponentModel;
using TianWeiToolsPro.Controls;
using TianWeiToolsPro.Service;
using TianWeiVisionCSharp.Views;

namespace iPEBGMotionStudio;

[AddINotifyPropertyChangedInterface]
public partial class MainWindow : FilletWindow
{

    #region 字段

    private const string BaseTitle = "iPEBG Motion Studio";

    private readonly HomeView homeView = new();

    #endregion

    #region 属性

    public string CopyRight => $"? {DateTime.Now.Year} GuangDong TianWeiNet Technology Co.,Ltd. All Rights Reserved. Version：V1.0.4";


    public object MainContent { get; set; }

    public string MainWindowTitle { get; set; }

    public int TabSelectedIndex { get; set; }

    #endregion

    #region 命令

    public DelegateCommand<string> NavigateCommand { get; set; }

    public DelegateCommand<string> MainViewActionExcuteCommand { get; set; }


    #endregion

    #region 构造初始化

    public MainWindow()
    {
        InitializeComponent();
        Init();
        DataContext = this;
    }



    protected override void Init()
    {
        InitFields();
        InitCommands();
        InitProperties();
    }

    protected override void InitFields()
    {
        //初始化操作界面
        InitViews();
    }


    private void InitViews()
    {

    }


    protected override void InitCommands()
    {
        NavigateCommand = new DelegateCommand<string>(Navigate);
    }



    protected override void InitProperties()
    {
        NavigateToHome();
    }


    protected override void OnClosing(CancelEventArgs e)
    {
        base.OnClosing(e);
        if (MsgBoxService.ShowAsk("是否退出程序？") == false)
        {
            e.Cancel = true;
            return;
        }
        Application.Current.Shutdown();
        Environment.Exit(0);
    }

    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);
        Application.Current.Shutdown();
        Environment.Exit(0);
    }



    #endregion

    #region 方法实现


    private void NavigateToHome()
    {
        Navigate("主控界面");
    }

    private void Navigate(string obj)
    {

        if (!string.IsNullOrEmpty(obj))
        {
            MainWindowTitle = $"{BaseTitle} - {obj}";
        }
        switch (obj)
        {

            case "流程设计":
                TabSelectedIndex = 0;
                break;

            case "工具调试":
                TabSelectedIndex = 1;
                break;

            case "绘图测试":
                TabSelectedIndex = 2;
                break;

            case "设备控制":
                TabSelectedIndex = 3;
                break;

            case "主控界面":
                MainContent = homeView;
                break;

            default:
                break;
        }


    }


    #endregion

}