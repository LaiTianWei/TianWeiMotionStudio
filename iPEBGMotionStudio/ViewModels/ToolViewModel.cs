using iPEBGMotionStudio.Models.ToolSetting;
using PropertyChanged;
using System.Collections;

namespace iPEBGMotionStudio.ViewModels;


[AddINotifyPropertyChangedInterface]
public abstract class ToolViewModel
{

    #region 字段


    #endregion

    #region 属性

    public JobManagerViewModel JobManager { get; set; }

    public IList Parent { get; set; }

    public Guid Id { get; } = Guid.NewGuid();

    public abstract string Title { get; }

    public abstract ToolTypes ToolType { get; }


    public Point Location { get; set; }

    public bool IsSelected { get; set; }

    public int Index { get; set; }

    public bool IsWarnning { get; set; }

    public bool IsError { get; set; }

    //public ImageEditController ImageEditController { get; set; }

    //public ImageDisplayController InputController { get; set; } = new ImageDisplayController();

    //public ImageDisplayController OutputController { get; set; } = new ImageDisplayController();


    public ConnectorViewModels Inputs { get; } = [];

    public ConnectorViewModels Outputs { get; } = [];


    public ToolSetting ToolSetting { get; set; }

    public Point Position { get; set; }


    public bool IsNoInputOrOutput => !(Inputs.Any() && Outputs.Any());

    #endregion

    #region 命令

    public DelegateCommand ShowSettingViewCommand { get; set; }

    public DelegateCommand DeleteFromParentCommand { get; set; }


    #endregion

    #region 初始化


    public ToolViewModel()
    {
        InitFields();
        InitProperties();
        InitCommands();
    }


    public ToolViewModel(Guid id)
    {
        Id = id;
        InitFields();
        InitProperties();
        InitCommands();
    }


    protected virtual void InitFields()
    {

    }

    protected virtual void InitProperties()
    {

    }



    protected virtual void InitCommands()
    {
        ShowSettingViewCommand = new DelegateCommand(ShowSettingView);
        DeleteFromParentCommand = new DelegateCommand(DeleteFromParent);
    }




    #endregion

    #region 方法


    /// <summary> 运行工具</summary>
    public virtual bool Run()
    {
        ClearError();
        ClearWarnning();
        return true;
    }

    protected virtual void SetError()
    {
        IsError = true;
    }

    protected virtual void ClearError()
    {
        IsError = false;
    }


    protected virtual void SetWarnning()
    {
        IsWarnning = true;
    }

    protected virtual void ClearWarnning()
    {
        IsWarnning = false;
    }

    public virtual void ShowSettingView()
    {

    }


    public virtual void DeleteFromParent()
    {
        Parent?.Remove(this);
    }

    public ToolInfoViewModel GetToolInfo()
    {
        var toolInfo = new ToolInfoViewModel()
        {
            Title = Title,
            Type = ToolType,
        };

        foreach (ConnectorViewModel input in Inputs)
        {
            toolInfo.Input.Add(input.Name);
        }

        foreach (ConnectorViewModel output in Outputs)
        {
            toolInfo.Output.Add(output.Name);
        }

        return toolInfo;
    }

    #endregion
}
