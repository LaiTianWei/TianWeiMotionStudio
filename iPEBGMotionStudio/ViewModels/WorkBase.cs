using iPEBGMotionStudio.Interfaces;
using iPEBGMotionStudio.Models.ToolSetting;
using PropertyChanged;
using System.Collections;
using TianWeiToolsPro.Common.Models;
using TianWeiToolsPro.Common.Mvvm;

namespace iPEBGMotionStudio.ViewModels;


[AddINotifyPropertyChangedInterface]
public abstract class WorkBase : BindableBase, IJob
{

    #region 字段

    protected CancellationTokenSource CancellationToken = new();

    protected readonly ManualResetEvent PauseEvent = new(true);

    #endregion

    #region 属性

    public int IndexInParent { get; set; }

    public string IndexInParentString => $"{IndexInParent}.";

    public NodifyObservableCollection<WorkBase> Children { get; set; } = [];

    public IList Parent { get; set; }

    public Guid Id { get; } = Guid.NewGuid();

    /// <summary>名称 </summary>
    public abstract string WorkName { get; set; }

    /// <summary>描述 </summary>
    public string Description { get; set; }

    public abstract WorkTypes ToolType { get; }


    public Point Location { get; set; }


    public bool IsSelected { get; set; }

    public int Index { get; set; }


    public WorkStates WorkState { get; set; } = WorkStates.Idle;


    public Connectors Inputs { get; } = [];

    public Connectors Outputs { get; } = [];

    public WorkSettings ToolSetting { get; set; }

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
        Init();
    }


    public WorkBase(Guid id)
    {
        Id = id;
        Init();
    }


    protected virtual void Init()
    {
        InitFields();
        InitProperties();
        InitCommands();
        InitEvents();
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


    protected virtual void InitEvents()
    {

    }


    #endregion

    #region 方法



    // 1. 将公共方法变为非抽象，并包含通用逻辑
    public Task<OperateResult> StartRunAsync()
    {
        CancellationToken = new CancellationTokenSource();
        // 2. 调用新的抽象方法，让子类提供具体实现
        return DoStartRunAsync();
    }

    // 3. 子类必须实现这个方法
    protected abstract Task<OperateResult> DoStartRunAsync();

    public abstract Task<OperateResult> PauseRunAsync();

    public abstract Task<OperateResult> ResumeRunAsync();

    public abstract Task<OperateResult> StopRunAsync();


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

        foreach (ConnectorViewModelBase input in Inputs)
        {
            toolInfo.Input.Add(input.ParaName);
        }

        foreach (ConnectorViewModelBase output in Outputs)
        {
            toolInfo.Output.Add(output.ParaName);
        }

        return toolInfo;
    }


    #endregion
}
