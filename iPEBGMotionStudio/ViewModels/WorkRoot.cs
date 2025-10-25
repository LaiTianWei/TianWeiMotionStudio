using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.ViewModels;

public class WorkRoot : WorkBase
{

    public override string WorkName { get; set; } = "入口";


    public override WorkTypes ToolType => WorkTypes.WorkRoot;


    public WorkRoot()
    {
        ConnectorViewModelBase defaultOutput = new ConnectorViewModel<object>(null, null, Id);
        Outputs.Add(defaultOutput);
    }

    public override async Task<OperateResult> StartRunAsync()
    {
        var result = await Task.FromResult(OperateResult.Success());
        return result;
    }



    public override async Task<OperateResult> PauseRunAsync()
    {
        var result = await Task.FromResult(OperateResult.Success());
        return result;
    }



    public override async Task<OperateResult> ResumeRunAsync()
    {
        var result = await Task.FromResult(OperateResult.Success());
        return result;
    }



    public override async Task<OperateResult> StopRunAsync()
    {
        var result = await Task.FromResult(OperateResult.Success());
        return result;
    }


}
