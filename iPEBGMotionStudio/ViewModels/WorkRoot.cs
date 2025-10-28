using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.ViewModels;

public class WorkRoot : WorkBase
{

    public override string WorkName { get; set; } = "程序入口";


    public override WorkTypes ToolType => WorkTypes.WorkRoot;

    public override WorkSettingsBase Settings { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    public WorkRoot()
    {
        ConnectorViewModel defaultOutput = new(null, ParaTypes.None, Id);
        Outputs.Add(defaultOutput);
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
