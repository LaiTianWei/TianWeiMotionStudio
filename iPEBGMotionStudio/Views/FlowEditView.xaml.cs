using iPEBGMotionStudio.Controls;
using Nodify;
using System.Windows.Input;


namespace iPEBGMotionStudio.Views;


public partial class FlowEditView : UserControlBase
{


    #region 初始化

    public FlowEditView()
    {
        InitializeComponent();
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
}

