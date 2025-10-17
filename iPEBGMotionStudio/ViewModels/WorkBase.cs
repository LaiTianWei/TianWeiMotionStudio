using iPEBGMotionStudio.Interfaces;
using iPEBGMotionStudio.Models.ToolSetting;
using PropertyChanged;
using System.Collections;
using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.ViewModels;


[AddINotifyPropertyChangedInterface]
public abstract class WorkBase : IJob
{

    #region 字段


    #endregion

    #region 属性

    public IList Parent { get; set; }

    public Guid Id { get; } = Guid.NewGuid();
    
    /// <summary>名称 </summary>
    public abstract string WorkName { get; }

    /// <summary>别名 </summary>
    public abstract string Alias { get; set; }

    /// <summary>描述 </summary>
    public abstract string Description { get; set; }

    public abstract WorkTypes ToolType { get; }


    public Point Location { get; set; }

    public bool IsSelected { get; set; }

    public int Index { get; set; }


    public WorkStatusTypes WorkStatus { get; set; } = WorkStatusTypes.Idle;

    public Connector Source { get; set; }

    public Connector Destination { get; set; }


    public Connectors Inputs { get; } = [];

    public Connectors Outputs { get; } = [];

    public ToolSetting ToolSetting { get; set; }

    public Point Position { get; set; }


    public bool IsNoInputOrOutput => !(Inputs.Any() && Outputs.Any());

    #endregion

    #region 命令

    public DelegateCommand ShowSettingViewCommand { get; set; }

    public DelegateCommand DeleteFromParentCommand { get; set; }


    #endregion

    #region 初始化


    public WorkBase()
    {
        InitFields();
        InitProperties();
        InitCommands();
    }


    public WorkBase(Guid id)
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



    public abstract Task<OperateResult> StartAsync();

    public abstract Task<OperateResult> PauseAsync();

    public abstract Task<OperateResult> ResumeAsync();

    public abstract Task<OperateResult> StopAsync();


    public virtual void ShowSettingView()
    {

    }


    public virtual void DeleteFromParent()
    {
        Parent?.Remove(this);
    }


    public WorkInfos GetInfos()
    {
        var toolInfo = new WorkInfos()
        {
            Title = WorkName,
            WorkType = ToolType,
        };

        foreach (Connector input in Inputs)
        {
            toolInfo.Input.Add(input.Name);
        }

        foreach (Connector output in Outputs)
        {
            toolInfo.Output.Add(output.Name);
        }

        return toolInfo;
    }


    #endregion
}
