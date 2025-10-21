using iPEBGMotionStudio.Controls;
using Nodify;
using System.Windows.Input;


namespace iPEBGMotionStudio.Views;

/// <summary>
/// Page1.xaml 的交互逻辑
/// </summary>
public partial class FlowEditView : UserControlBase
{
    public FlowEditView()
    {
        InitializeComponent();
        Init();
        DataContext = this;
    }
}



public partial class FlowEditView
{

    #region 字段

    #endregion

    #region 属性


    public WorkFlowEngine EditingEngine { get; set; } = new WorkFlowEngine();


    #endregion

    #region 命令

    #endregion

    #region 初始化

    protected override void Init()
    {
        InitFields();
        InitProperties();
        InitCommands();
        InitEvents();
    }

    protected override void InitFields()
    {

    }

    protected override void InitProperties()
    {
        EditingEngine.Children.Add(new WorkRoot());
    }


    #endregion

    #region  事件


    private void OnDropNode(object sender, DragEventArgs e)
    {
        if (e.Source is not NodifyEditor editor)
        {
            return;
        }

        if (editor.DataContext is not WorkFlowEngine editingEngine)
        {
            return;
        }

        if (e.Data.GetData(typeof(WorkInfos)) is not WorkInfos toolInfo)
        {
            return;
        }

        WorkBase work = WorkFactory.CreateWork(toolInfo);
        if (work == null)
        {
            return;
        }
        work.Location = editor.GetLocationInsideEditor(e);
        editingEngine.AddWork(work);
        e.Handled = true;
    }


    private void OnNodeDrag(object sender, MouseEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed)
        {
            return;
        }

        if (sender is not FrameworkElement frameworkElement)
        {
            return;
        }

        if (frameworkElement.DataContext is not WorkInfos toolInfo)
        {
            return;
        }

        var data = new DataObject(typeof(WorkInfos), toolInfo);
        DragDrop.DoDragDrop(this, data, DragDropEffects.Copy);
    }

    #endregion

    #region 方法




    #endregion

}
