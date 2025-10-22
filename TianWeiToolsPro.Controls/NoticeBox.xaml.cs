using PropertyChanged;
using System.Windows.Threading;
using TianWeiToolsPro.Common.Commands;
using TianWeiToolsPro.Common.Mvvm;

namespace TianWeiToolsPro.Controls;

public enum InfoType
{
    Info,
    Warning,
    Error
}

[AddINotifyPropertyChangedInterface]
public partial class NoticeBox : System.Windows.Controls.UserControl
{
    private static NoticeBoxContainer boxContainer;

    #region 属性

    public string Message { get; set; }


    public string Title { get; set; }


    public InfoType InfoType { get; set; }

    #endregion 属性

    #region 命令

    public DelegateCommand CloseCommand { get; set; }

    #endregion 命令

    #region 构造

    public NoticeBox()
    {
        InitializeComponent();
        InitFields();
        InitCommands();
        DataContext = this;
    }

    public NoticeBox(InfoType type, string title, string msg, double duration = 3) : this()
    {
        InfoType = type;
        Title = title;
        Message = msg;
        Task.Run(() =>
        {
            DateTime time = DateTime.Now;
            while (true)
            {
                if (IsMouseOver)
                {
                    time = DateTime.Now;
                }
                if (DateTime.Now - time > TimeSpan.FromSeconds(duration))
                {
                    CloseAsync();
                    return;
                }
                Thread.Sleep(50);
            }
        });
    }

    private static void InitFields()
    {
    }

    private void InitCommands()
    {
        CloseCommand = new DelegateCommand(CloseAsync);
    }

    #endregion 构造

    #region 方法

    private async void CloseAsync()
    {
        await Dispatcher.BeginInvoke(new Action(() => boxContainer?.RemoveBox(this)));
    }

    public static async void ShowAsync(InfoType type, string title, string msg, double duration = 3)
    {
        await Application.Current.Dispatcher.BeginInvoke(new Action(() =>
         {
             if (boxContainer == null)
             {
                 boxContainer = new NoticeBoxContainer();
                 boxContainer.Closed += (i, j) => boxContainer = null;
             }

             boxContainer.Show();
             NoticeBox box = new(type, title, msg, duration);
             boxContainer.AddBox(box);
         }));
    }

    #endregion 方法
}
