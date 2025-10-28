using System.Diagnostics;
using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.ViewModels;

public class MultiAxisMotion : WorkBase
{
    public override string WorkName { get; set; } = "多轴运动";

    public override WorkTypes ToolType => WorkTypes.MultiAxisMotion;

    public override WorkSettingsBase Settings { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    private readonly CancellationTokenSource cts = new();

    private readonly ManualResetEvent pauseEvent = new(true);

    protected override async Task<OperateResult> DoStartRunAsync()
    {
        var result = await Task.Run(() =>
        {
            WorkState = WorkStates.Running;
            //模拟运动
            OperateResult result = new();
            Stopwatch stopwatch = Stopwatch.StartNew();
            while (true)
            {
                if (cts.IsCancellationRequested)
                {
                    break;
                }
                pauseEvent.WaitOne();
                Thread.Sleep(1);
            }
            result.IsSuccess = true;
            result.Message = "多轴运动完成";
            return result;
        });
        return result;
    }

    public override async Task<OperateResult> PauseRunAsync()
    {
        await Task.Delay(50);
        pauseEvent.Reset();
        WorkState=WorkStates.Paused;
        return OperateResult.Success("多轴运动已暂停");
    }

    public override async Task<OperateResult> ResumeRunAsync()
    {
        await Task.Delay(50);
        pauseEvent.Set();
        WorkState = WorkStates.Running;
        return OperateResult.Success("多轴运动已恢复");
    }


    public override async Task<OperateResult> StopRunAsync()
    {
        await Task.Delay(50);
        await cts.CancelAsync();
        WorkState = WorkStates.Stopped;
        return OperateResult.Success("单轴运动已停止");
    }
}
