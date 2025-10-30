using iPEBGMotionStudio.Services;
using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.ViewModels;

public class WorkGroupInput : WorkBase
{
    public override string WorkName { get; set; }

    public override WorkTypes ToolType => WorkTypes.WorkEngineOutput;

    public override WorkSettingsBase Settings { get; set; }

    #region 命令申明

    public DelegateCommand AddInputCommand { get; private set; }
    public DelegateCommand RemoveInputCommand { get; private set; }


    #endregion

    #region 构造初始化


    public WorkGroupInput()
    {

    }


    protected override void InitCommands()
    {
        AddInputCommand = new DelegateCommand(AddInput);
        RemoveInputCommand = new DelegateCommand(RemoveInput);
    }

    #endregion

    #region 方法实现

    private void AddInput()
    {
        if (ValueOutputs.Count>15)
        {
            LogServices.LogWarning("输入参数不能超过16个");
            return;
        }
        var output = new ValueOutput($"输入{ValueOutputs.Count + 1}", ParaTypes.Double, Id);
        ValueOutputs.Add(output);
    }


    private void RemoveInput()
    {
        if (ValueOutputs.Count < 1)
        {
            LogServices.LogWarning("没有可删除的输入参数！");
            return;
        }
        ValueOutputs.RemoveAt(ValueOutputs.Count - 1);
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
