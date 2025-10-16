using iPEBGMotionStudio.Controls;
using iPEBGMotionStudio.Service;
using iPEBGMotionStudio.ViewModels;
using Nodify;
using System.Windows.Input;
using System.Windows.Media.Imaging;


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

    public EditorViewModel FlowEditor { get; set; } = new EditorViewModel();


    public WriteableBitmap ProcessedImage { get; set; }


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



    #endregion

    #region  事件


    private void OnDropNode(object sender, DragEventArgs e)
    {
        if (e.Source is NodifyEditor editor && editor.DataContext is WorkFlowEditingEngine editingEngine
            && e.Data.GetData(typeof(WorkInfos)) is WorkInfos toolInfo)
        {
            WorkBase tool = WorkFactory.CreateWork(toolInfo);
            if (tool == null)
            {
                return;
            }
            tool.Location = editor.GetLocationInsideEditor(e);
            editingEngine.AddTool(tool);
            e.Handled = true;
        }
    }


    private void OnNodeDrag(object sender, MouseEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
        {
            if (((FrameworkElement)sender).DataContext is WorkInfos toolInfo)
            {
                var data = new DataObject(typeof(WorkInfos), toolInfo);
                DragDrop.DoDragDrop(this, data, DragDropEffects.Copy);
            }
        }
    }

    #endregion

    #region 方法




    #endregion

}
