using Microsoft.VisualStudio.TestPlatform.Utilities;
using TianWeiToolsPro.Common.Extensions;
using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.ViewModels;

public class WorkGroup : WorkBase
{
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
        #region 输入关联

        InnerInput.Outputs.ForEach(x =>
        {
            Type type = x.GetType();
            var instancse = Activator.CreateInstance(type);
            if (instancse is ConnectorViewModelBase input)
            {
                input.ParentId = Id;
                input.ParaName = x.ParaName;
                input.IsInput = true;
                input.Observers.Add(x);
                Inputs.Add(input);
            }
        });

        InnerInput.Outputs.WhenAdded(x =>
        {
            Type type = x.GetType();
            var instancse = Activator.CreateInstance(type);
            if (instancse is ConnectorViewModelBase input)
            {
                input.ParentId = Id;
                input.ParaName = x.ParaName;
                input.IsInput = true;
                input.Observers.Add(x);
                Inputs.Add(input);
            }
        });

        InnerInput.Outputs.WhenRemoved(x =>
        {
            var toRemove = Inputs.FirstOrDefault(i => i.ParaName == x.ParaName);
            if (toRemove != null)
            {
                toRemove.Observers.Remove(x);
                Inputs.Remove(toRemove);
            }
        });

        #endregion

        #region 输出关联

        InnerEngine.Children.Add(InnerOutput);

        InnerOutput.Inputs.ForEach(x =>
        {
            Type type = x.GetType();
            var instancse = Activator.CreateInstance(type);
            if (instancse is ConnectorViewModelBase output)
            {
                x.Observers.Add(output);
                output.ParentId = Id;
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
                x.Observers.Add(output);
                output.ParentId = Id;
                output.ParaName = x.ParaName;
                output.IsInput = false;
                Outputs.Add(output);
            }
        });


        InnerOutput.Inputs.WhenRemoved(x =>
        {
            var toRemove = Outputs.FirstOrDefault(o => o.ParaName == x.ParaName);
            if (toRemove != null)
            {
                x.Observers.Remove(toRemove);
                Outputs.Remove(toRemove);
            }
        });

        #endregion


        ConnectorViewModel firstInput = new($"输入01", InnerInput.Id, false);
        InnerInput.Outputs.Add(firstInput);//默认添加一个输出参数

        ConnectorViewModel firstOutput = new($"输出01", InnerOutput.Id, true);
        InnerOutput.Inputs.Add(firstOutput);//默认添加一个输入参数
    }


    protected override async Task<OperateResult> DoStartRunAsync()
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
