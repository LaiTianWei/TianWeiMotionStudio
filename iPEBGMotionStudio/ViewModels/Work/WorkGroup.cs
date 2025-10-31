using TianWeiToolsPro.Common.Extensions;
using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.ViewModels;

public class WorkGroup : WorkBase
{
    #region 字段

    private WorkGroupInput InnerInput { get; } = new WorkGroupInput
    {
        WorkName = "输入参数",
        Location = new Point(100, 150),
    };


    private WorkGroupOutput InnerOutput { get; } = new WorkGroupOutput
    {
        WorkName = "输出参数",
        Location = new Point(400, 150),
    };

    #endregion

    #region 属性

    public override WorkSettingsBase Settings { get; set; }

    public override string WorkName { get; set; } = "工作组";

    public bool IsParallel { get; set; }

    public Size DesiredSize { get; set; }

    public override WorkTypes ToolType => WorkTypes.WorkGroup;

    public WorkFlowEngine InnerEngine { get; set; } = new WorkFlowEngine();

    #endregion

    #region 构造初始化

    public WorkGroup()
    {

    }

    protected override void InitProperties()
    {

        InnerEngine.Children.Add(InnerInput);

        #region 输入关联

        InnerInput.ValueOutputs.ForEach(x =>
        {
            ValueInput input = new(x.ParaName, x.ParaType, Id);
            x.ParaTypeObservers.Add(input);
            input.Observers.Add(x);
            ValueInputs.Add(input);

        });

        InnerInput.ValueOutputs.WhenAdded(x =>
        {
            ValueInput input = new(x.ParaName, x.ParaType, Id);
            x.ParaTypeObservers.Add(input);
            input.Observers.Add(x);
            ValueInputs.Add(input);
        });

        InnerInput.ValueOutputs.WhenRemoved(x =>
        {
            var toRemove = ValueInputs.FirstOrDefault(i => i.ParaName == x.ParaName);
            if (toRemove != null)
            {
                x.ParaTypeObservers.Remove(toRemove);
                toRemove.Observers.Remove(x);
                ValueInputs.Remove(toRemove);
            }
        });

        #endregion

        #region 输出关联

        InnerEngine.Children.Add(InnerOutput);

        InnerOutput.ValueInputs.ForEach(x =>
        {
            ValueOutput output = new(x.ParaName, x.ParaType, Id);
            x.ParaTypeObservers.Add(output);
            x.Observers.Add(output);
            ValueOutputs.Add(output);
        });


        InnerOutput.ValueInputs.WhenAdded(x =>
        {
            ValueOutput output = new(x.ParaName, x.ParaType, Id);
            x.ParaTypeObservers.Add(output);
            x.Observers.Add(output);
            ValueOutputs.Add(output);
        });


        InnerOutput.ValueInputs.WhenRemoved(x =>
        {
            var toRemove = ValueOutputs.FirstOrDefault(o => o.ParaName == x.ParaName);
            if (toRemove != null)
            {
                x.ParaTypeObservers.Remove(toRemove);
                x.Observers.Remove(toRemove);
                ValueOutputs.Remove(toRemove);
            }
        });

        #endregion


        FlowInputs.Add(new FlowInput(Id));
        FlowOutputs.Add(new FlowOutput(Id));


        for (int i = 1; i < 4; i++)
        {
            ValueInput firstInput = new($"输入{i}", ParaTypes.Double, InnerInput.Id);
            InnerInput.ValueOutputs.Add(firstInput);//默认添加一个输出参数

            ValueOutput firstOutput = new($"输出{i}", ParaTypes.Double, InnerOutput.Id);
            InnerOutput.ValueInputs.Add(firstOutput);//默认添加一个输入参数
        }
      
    }

    #endregion

    #region 方法实现

    protected override async Task<OperateResult> DoStartRunAsync()
    {
        OperateResult result;
        WorkState = WorkStates.Running;
        if (IsParallel)
        {
            result = await InnerEngine.ParallelStartAsync();
        }
        else
        {
            result = await InnerEngine.StartRunAsync();
        }
        WorkState = WorkStates.Completed;
        return result;
    }


    public override async Task<OperateResult> PauseRunAsync()
    {
        var result = await InnerEngine.PauseRunAsync();
        if (result.IsSuccess)
        {
            WorkState = WorkStates.Paused;
        }
        return result;
    }


    public override async Task<OperateResult> ResumeRunAsync()
    {
        var result = await InnerEngine.ResumeRunAsync();
        if (result.IsSuccess)
        {
            WorkState = WorkStates.Running;
        }
        return result;
    }

    public override async Task<OperateResult> StopRunAsync()
    {
        var result = await InnerEngine.StopRunAsync();
        if (result.IsSuccess)
        {
            WorkState = WorkStates.Stopped;
        }
        return result;
    }

    #endregion

}
