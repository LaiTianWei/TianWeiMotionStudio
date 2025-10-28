using iPEBGMotionStudio.Services;
using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.ViewModels;

public class WorkGroupOutput : WorkBase
{
    public override string WorkName { get; set; }

    public override WorkTypes ToolType => WorkTypes.WorkEngineOutput;

    public override WorkSettingsBase Settings { get; set; }


    #region 命令申明

    public DelegateCommand AddOutputCommand { get; private set; }

    public DelegateCommand RemoveOutputCommand { get; private set; }



    #endregion

    #region 构造初始化


    public WorkGroupOutput()
    {

    }


    protected override void InitCommands()
    {
        AddOutputCommand = new DelegateCommand(AddOutput);
        RemoveOutputCommand = new DelegateCommand(RemoveOutput);
    }

    #endregion

    #region 方法实现

    private void AddOutput()
    {
        if (Inputs.Count > 15)
        {
            LogServices.LogWarning("最多只能添加16个输出参数！");
            return;
        }
        var output = new ConnectorViewModel($"输出{Inputs.Count + 1}", ParaTypes.Double, Id, true);
        Inputs.Add(output);
    }


    private void RemoveOutput()
    {
        if (Inputs.Count < 1)
        {
            LogServices.LogWarning("没有可删除的输出参数！");
            return;
        }
        Inputs.RemoveAt(Inputs.Count - 1);
    }


    protected override Task<OperateResult> DoStartRunAsync()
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
