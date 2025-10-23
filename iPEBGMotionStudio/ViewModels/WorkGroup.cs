using System.Windows.Media.Animation;
using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.ViewModels;

public class WorkGroup : WorkBase
{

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
        for (int i = 0; i < 3; i++)
        {
            Inputs.Add(new ConnectorViewModel($"输入{i + 1}", ParaTypes.None, Id, true));
            Outputs.Add(new ConnectorViewModel($"输出{i + 1}", ParaTypes.None, Id));
        }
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
