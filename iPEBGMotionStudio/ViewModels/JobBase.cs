using iPEBGMotionStudio.Models.ToolSetting;
using PropertyChanged;
using System.Collections;
using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.ViewModels;


public interface ISingleJob
{
    public Task<OperateResult> Start();
    public Task<OperateResult> Pause();
    public Task<OperateResult> Stop();
}

public interface IJobGroup
{
    NodifyObservableCollection<JobBase> Children { get; set; }

    public List<Task<OperateResult>> StartAll();
    public List<Task<OperateResult>> PauseAll();
    public List<Task<OperateResult>> StopAll();
}


[AddINotifyPropertyChangedInterface]
public abstract class JobBase : ISingleJob
{

    #region 字段


    #endregion

    #region 属性

    public IList Parent { get; set; }

    public Guid Id { get; } = Guid.NewGuid();

    public abstract string Title { get; }

    public abstract ToolTypes ToolType { get; }


    public Point Location { get; set; }

    public bool IsSelected { get; set; }

    public int Index { get; set; }


    public JobStatus JobStatus { get; set; } = JobStatus.Idle;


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


    public JobBase()
    {
        InitFields();
        InitProperties();
        InitCommands();
    }


    public JobBase(Guid id)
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



    public abstract Task<OperateResult> Start();

    public abstract Task<OperateResult> Pause();

    public abstract Task<OperateResult> Stop();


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
