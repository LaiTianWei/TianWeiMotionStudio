using iPEBGMotionStudio.Interfaces;
using Microsoft.VisualStudio.Threading;
using NanoidDotNet;
using PropertyChanged;
using System.Collections;
using TianWeiToolsPro.Common.Models;
using TianWeiToolsPro.Common.Mvvm;

namespace iPEBGMotionStudio.ViewModels;

[AddINotifyPropertyChangedInterface]
public abstract class WorkBase : BindableBase, IWork
{
    #region 字段

    protected CancellationTokenSource cts = new();

    // 异步暂停门闩：Set=运行，Reset=暂停
    protected readonly AsyncManualResetEvent pauseGate = new(initialState: true);

    #endregion

    #region 属性

    public abstract WorkSettingsBase Settings { get; set; }

    public int IndexInParent { get; set; }

    public string IndexInParentString => $"{IndexInParent}.";

    public NodifyObservableCollection<WorkBase> Children { get; set; } = [];

    public IList Parent { get; set; }

    public string Id { get; } = IdFactory.NewId();

    /// <summary>名称 </summary>
    public abstract string WorkName { get; set; }

    /// <summary>描述 </summary>
    public string Description { get; set; }

    public abstract WorkTypes ToolType { get; }

    public Point Location { get; set; }

    public WorkStates WorkState { get; set; } = WorkStates.Idle;

    public NodifyObservableCollection<ValueInputOutput> ValueInputs { get; set; } = [];

    public NodifyObservableCollection<ValueInputOutput> ValueOutputs { get; set; } = [];

    public NodifyObservableCollection<FlowInputOutput> FlowInputs { get; set; } = [];

    public NodifyObservableCollection<FlowInputOutput> FlowOutputs { get; set; } = [];

    public List<WorkBase> NextWorks { get; } = [];

    /// <summary>
    /// 存储当前工作节点选择的流程输出端口索引。
    /// 如果为 null，则表示没有指定特定输出，所有流程输出都有效。
    /// 在每次运行开始时应重置。
    /// </summary>
    public int? SelectedFlowOutputIndex { get; protected set; }

    public bool IsNoInputOrOutput => !(ValueInputs.Any() && ValueOutputs.Any());

    private bool isIoVerticalFlip = false;
    public bool IsIoVerticalFlip
    {
        get => isIoVerticalFlip;
        set
        {
            isIoVerticalFlip = value;
            if (isIoVerticalFlip)
            {
                foreach (var output in FlowOutputs)
                {
                    output.ConnectorPosition = Nodify.ConnectorPosition.Top;
                }
                foreach (var input in FlowInputs)
                {
                    input.ConnectorPosition = Nodify.ConnectorPosition.Bottom;
                }
            }
            else
            {
                foreach (var output in FlowOutputs)
                {
                    output.ConnectorPosition = Nodify.ConnectorPosition.Bottom;
                }
                foreach (var input in FlowInputs)
                {
                    input.ConnectorPosition = Nodify.ConnectorPosition.Top;
                }
            }

        }
    }

    #endregion

    #region 命令

    public DelegateCommand ShowSettingViewCommand { get; set; }

    public DelegateCommand DeleteFromParentCommand { get; set; }
    public Size DesiredSize { get; set; }

    #endregion

    #region 初始化

    public WorkBase()
    {
        Init();
    }

    public WorkBase(string id)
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

    protected virtual void InitEvents() { }

    #endregion

    #region 方法

    // 1. 将公共方法变为非抽象，并包含通用逻辑
    public Task<OperateResult> StartRunAsync()
    {
        cts?.Dispose();
        cts = new CancellationTokenSource();
        // 2. 调用新的抽象方法，让子类提供具体实现
        return DoStartRunAsync();
    }

    // 3. 子类必须实现这个方法
    protected abstract Task<OperateResult> DoStartRunAsync();

    public abstract Task<OperateResult> PauseRunAsync();

    public abstract Task<OperateResult> ResumeRunAsync();

    public abstract Task<OperateResult> StopRunAsync();

    public virtual void ShowSettingView() { }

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

        foreach (ValueInputOutput input in ValueInputs)
        {
            toolInfo.Input.Add(input.ParaName);
        }

        foreach (ValueInputOutput output in ValueOutputs)
        {
            toolInfo.Output.Add(output.ParaName);
        }

        return toolInfo;
    }

    #endregion
}
