using TianWeiToolsPro.Common.Commands;

namespace TianWeiToolsPro.Controls;


public partial class MessageBox : Window
{
    #region 字段

    private bool isClickYes;

    #endregion

    #region 属性

    public string MessageBoxTitle { get; set; }

    public string Message { get; set; }

    public string NoContent { get; set; } = "No";

    public string YesContent { get; set; } = "Yes";

    public Visibility IsShowNoButton { get; set; } = Visibility.Collapsed;

    #endregion

    #region 命令

    public DelegateCommand CloseCommand { get; private set; }

    public DelegateCommand ClickNoCommand { get; private set; }

    public DelegateCommand ClickYesCommand { get; private set; }

    #endregion

    #region 构造

    public MessageBox()
    {
        InitializeComponent();
        InitCommands();
        DataContext = this;
    }

    private void InitCommands()
    {
        CloseCommand = new DelegateCommand(Close);
        ClickNoCommand = new DelegateCommand(ClickNo);
        ClickYesCommand = new DelegateCommand(ClickYes);
    }

    #endregion

    #region 事件


    private void Control_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (e.ButtonState == System.Windows.Input.MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    #endregion

    #region 方法

    public void ShowInfo(string info, string title = "提示！", string yesContent = "好的")
    {
        YesContent = yesContent;
        Message = info;
        MessageBoxTitle = title;
        ShowDialog();
    }

    public void ShowWarn(string info, string title = "警告！", string yesContent = "好的")
    {
        YesContent = yesContent;
        Message = info;
        MessageBoxTitle = title;
        ShowDialog();
    }

    public void ShowError(string info, string title = "错误！！", string yes = "好的")
    {
        YesContent = yes;
        Message = info;
        MessageBoxTitle = title;
        ShowDialog();
    }

    public void ShowException(string msg, string title = "异常！！！", string yes = "好的")
    {
        YesContent = yes;
        Message = msg;
        MessageBoxTitle = title;
        ShowDialog();
    }

    public void ShowException(Exception exception, string title = "Exception", string yes = "好的")
    {
        YesContent = yes;
        Message = exception.Message;
        MessageBoxTitle = title;
        ShowDialog();
    }

    public bool ShowAsk(string info, string title = "请问？", string yes = "是", string no = "否")
    {
        YesContent = yes;
        NoContent = no;
        IsShowNoButton = Visibility.Visible;
        Message = info;
        MessageBoxTitle = title;
        ShowDialog();
        return isClickYes;
    }


    private void ClickYes()
    {
        isClickYes = true;
        Close();
    }

    private void ClickNo()
    {
        isClickYes = false;
        Close();
    }

    #endregion


}
