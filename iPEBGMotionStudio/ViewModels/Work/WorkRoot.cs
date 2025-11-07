using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.ViewModels;

public class WorkRoot : WorkBase
{

    public override string WorkName { get; set; } = "程序入口";


    public override WorkTypes WorkType => WorkTypes.WorkRoot;

    public override WorkSettingsBase Settings { get; set; }

    public WorkRoot()
    {
        FlowOutputs.Add(new FlowOutput(Id,Nodify.ConnectorPosition.Right));
    }

    protected override async Task<OperateResult> DoStartRunAsync()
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
