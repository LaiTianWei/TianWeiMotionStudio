using System.Windows.Input;
using TianWeiToolsPro.Common.Extensions;
using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.ViewModels;


public class WorkGroupInput : WorkBase
{
    public override string WorkName { get; set; }

    public override WorkTypes ToolType => WorkTypes.WorkEngineOutput;


    #region 命令申明

    public DelegateCommand AddInputCommand { get; private set; }
    public DelegateCommand<Guid?> RemoveInputCommand { get; private set; }



    #endregion

    #region 构造初始化


    public WorkGroupInput()
    {

    }


    protected override void InitCommands()
    {
        AddInputCommand = new DelegateCommand(AddInput, CanAddInput);
        RemoveInputCommand = new DelegateCommand<Guid?>(RemoveInput, CanRemoveInput);
    }

    #endregion

    #region 方法实现

    private void AddInput()
    {
        var output = new ConnectorViewModel($"In {Outputs.Count + 1}", Id, false);
        Outputs.Add(output);
    }

    private bool CanAddInput()
    {
        return Outputs.Count < 16;
    }

    private void RemoveInput(Guid? id)
    {
        Outputs.RemoveAt(Outputs.Count - 1);
    }

    private bool CanRemoveInput(Guid? id)
    {
        return Outputs.Count > 0;
    }


    public override Task<OperateResult> StartRunAsync()
    {
        return Task.FromResult(OperateResult.Success());
    }


    public override Task<OperateResult> PauseRunAsync()
    {
        return Task.FromResult(OperateResult.Success());
    }

    public override Task<OperateResult> ResumeRunAsync()
    {
        return Task.FromResult(OperateResult.Success());
    }

    public override Task<OperateResult> StopRunAsync()
    {
        return Task.FromResult(OperateResult.Success());
    }

    #endregion

}


public class WorkGroupOutput : WorkBase
{
    public override string WorkName { get; set; }

    public override WorkTypes ToolType => WorkTypes.WorkEngineOutput;


    #region 命令申明

    public DelegateCommand AddOutputCommand { get; private set; }

    public DelegateCommand<Guid?> RemoveOutputCommand { get; private set; }



    #endregion

    #region 构造初始化


    public WorkGroupOutput()
    {

    }


    protected override void InitCommands()
    {
        AddOutputCommand = new DelegateCommand(AddOutput, CanAddOutput);
        RemoveOutputCommand = new DelegateCommand<Guid?>(RemoveOutput, CanRemoveOutput);
    }

    #endregion

    #region 方法实现

    private void AddOutput()
    {
        var output = new ConnectorViewModel($"Out {Inputs.Count + 1}", Id, true);
        Inputs.Add(output);
    }

    private bool CanAddOutput()
    {
        return Inputs.Count < 16;
    }

    private void RemoveOutput(Guid? id)
    {
        Inputs.RemoveAt(Inputs.Count - 1);
    }

    private bool CanRemoveOutput(Guid? id)
    {
        return Inputs.Count > 0;
    }


    public override Task<OperateResult> StartRunAsync()
    {
        return Task.FromResult(OperateResult.Success());
    }


    public override Task<OperateResult> PauseRunAsync()
    {
        return Task.FromResult(OperateResult.Success());
    }

    public override Task<OperateResult> ResumeRunAsync()
    {
        return Task.FromResult(OperateResult.Success());
    }

    public override Task<OperateResult> StopRunAsync()
    {
        return Task.FromResult(OperateResult.Success());
    }

    #endregion

}

public class WorkGroup : WorkBase
{
    private WorkGroupInput InnerInput { get; } = new WorkGroupInput
    {
        WorkName = "输入参数",
        Location = new Point(300, 300),
    };


    private WorkGroupOutput InnerOutput { get; } = new WorkGroupOutput
    {
        WorkName = "输出参数",
        Location = new Point(500, 300),
    };


    public override string WorkName { get; set; } = "工作组";

    private Size prevSize;

    /// <summary>子工作是否并行的</summary>
    public bool IsParallel { get; set; }

    public Size DesiredSize { get; set; }


    private bool isExpanded = true;
    public bool IsExpanded
    {
        get => isExpanded;
        set
        {
            if (isExpanded == value)
            {
                return;
            }
            isExpanded = value;
            if (isExpanded)
            {
                if (prevSize.IsZero())
                {
                    prevSize = new Size(double.NaN, double.NaN);
                }
                DesiredSize = prevSize;
            }
            else
            {
                prevSize = DesiredSize;
                DesiredSize = new Size(double.NaN, double.NaN);
            }
        }
    }


    public override WorkTypes ToolType => WorkTypes.WorkGroup;

    public WorkFlowEngine InnerEngine { get; set; } = new WorkFlowEngine();


    public WorkGroup()
    {

    }

    protected override void InitProperties()
    {

        InnerEngine.Children.Add(InnerInput);
        InnerEngine.Children.Add(InnerOutput);

        InnerOutput.Inputs.ForEach(x =>
        {
            Type type = x.GetType();
            var instancse = Activator.CreateInstance(type);
            if (instancse is ConnectorViewModelBase output)
            {
                output.ParentId = x.ParentId;
                output.ParaName = x.ParaName;
                output.IsInput = false;
                Outputs.Add(output);
            }
        });


        InnerOutput.Inputs.WhenAdded(x =>
        {
            Type type = x.GetType();
            var instancse = Activator.CreateInstance(type);
            if (instancse is ConnectorViewModelBase output)
            {
                output.ParentId = x.ParentId;
                output.ParaName = x.ParaName;
                output.IsInput = false;
                Outputs.Add(output);
            }
        });

        InnerOutput.Inputs.WhenRemoved(x =>
        {
            Outputs.RemoveOne(o => o.ParaName == x.ParaName);
        });


        InnerInput.Outputs.ForEach(x =>
        {
            Type type = x.GetType();
            var instancse = Activator.CreateInstance(type);
            if (instancse is ConnectorViewModelBase input)
            {
                input.ParentId = x.ParentId;
                input.ParaName = x.ParaName;
                input.IsInput = true;
                Inputs.Add(input);
            }
        });

        InnerInput.Outputs.WhenAdded(x =>
        {
            Type type = x.GetType();
            var instancse = Activator.CreateInstance(type);
            if (instancse is ConnectorViewModelBase input)
            {
                input.ParentId = x.ParentId;
                input.ParaName = x.ParaName;
                input.IsInput = true;
                Inputs.Add(input);
            }
        });

        InnerInput.Outputs.WhenRemoved(x =>
        {
            Inputs.RemoveOne(i => i.ParaName == x.ParaName);
        });

        ConnectorViewModelBase firstOutput = new ConnectorViewModel($"Out 1", Id, false);
        InnerOutput.Inputs.Add(firstOutput);//默认添加一个输入参数
    }


    public override async Task<OperateResult> StartRunAsync()
    {
        OperateResult result;
        if (IsParallel)
        {
            result = await InnerEngine.ParallelStartAsync();
        }
        else
        {
            result = await InnerEngine.StartRunAsync();
        }
        return result;
    }



    public override async Task<OperateResult> PauseRunAsync()
    {
        var result = await InnerEngine.PauseRunAsync();
        return result;
    }


    public override async Task<OperateResult> ResumeRunAsync()
    {
        var result = await InnerEngine.ResumeRunAsync();
        return result;
    }

    public override async Task<OperateResult> StopRunAsync()
    {
        var result = await InnerEngine.StopRunAsync();
        return result;
    }


}
