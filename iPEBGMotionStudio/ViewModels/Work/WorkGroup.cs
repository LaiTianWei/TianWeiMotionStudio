using Microsoft.VisualStudio.TestPlatform.Utilities;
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

        InnerInput.Outputs.ForEach(x =>
        {
            ConnectorViewModel input = new(x.ParaName, x.ParaType, Id, true);
            x.ParaTypeObservers.Add(input);
            input.Observers.Add(x);
            Inputs.Add(input);

        });

        InnerInput.Outputs.WhenAdded(x =>
        {
            ConnectorViewModel input = new(x.ParaName, x.ParaType, Id, true);
            x.ParaTypeObservers.Add(input);
            input.Observers.Add(x);
            Inputs.Add(input);
        });

        InnerInput.Outputs.WhenRemoved(x =>
        {
            var toRemove = Inputs.FirstOrDefault(i => i.ParaName == x.ParaName);
            if (toRemove != null)
            {
                x.ParaTypeObservers.Remove(toRemove);
                toRemove.Observers.Remove(x);
                Inputs.Remove(toRemove);
            }
        });

        #endregion

        #region 输出关联

        InnerEngine.Children.Add(InnerOutput);

        InnerOutput.Inputs.ForEach(x =>
        {
            ConnectorViewModel output = new(x.ParaName, x.ParaType, Id, false);
            x.ParaTypeObservers.Add(output);
            x.Observers.Add(output);
            Outputs.Add(output);
        });


        InnerOutput.Inputs.WhenAdded(x =>
        {
            ConnectorViewModel output = new(x.ParaName, x.ParaType, Id, false);
            x.ParaTypeObservers.Add(output);
            x.Observers.Add(output);
            Outputs.Add(output);
        });


        InnerOutput.Inputs.WhenRemoved(x =>
        {
            var toRemove = Outputs.FirstOrDefault(o => o.ParaName == x.ParaName);
            if (toRemove != null)
            {
                x.ParaTypeObservers.Remove(toRemove);
                x.Observers.Remove(toRemove);
                Outputs.Remove(toRemove);
            }
        });

        #endregion


        ConnectorViewModel firstInput = new($"输入1", ParaTypes.Double, InnerInput.Id, false);
        InnerInput.Outputs.Add(firstInput);//默认添加一个输出参数

        ConnectorViewModel firstOutput = new($"输出1", ParaTypes.Double, InnerOutput.Id, true);
        InnerOutput.Inputs.Add(firstOutput);//默认添加一个输入参数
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
