using DewellMasterControl.Services;
using System.Diagnostics;
using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.ViewModels;


public class SingleAxisMotion : WorkBase
{
    public override string WorkName => "单轴运动";

    public override WorkTypes ToolType => WorkTypes.SingleAxisMotion;

    public override string Alias { get; set; }
    public override string Description { get; set; }

    private readonly CancellationTokenSource cts = new();
    private readonly ManualResetEvent pauseEvent = new(true);

    public override async Task<OperateResult> StartAsync()
    {
        var result = await Task.Run(() =>
        {
            WorkStatus = WorkStatusTypes.Running;
            //模拟运动
            OperateResult result = new();
            Stopwatch stopwatch = Stopwatch.StartNew();
            double targetPosition = 300.0;
            double currentPosition = 0; //假设运动距离为100单位
            double speed = 10.0; //假设速度为10单位/秒
            while (true)
            {
                if (cts.IsCancellationRequested)
                {
                    result.Message = "单轴运动已经取消";
                    return result;
                }
                if (stopwatch.Elapsed.TotalSeconds >= 1)
                {
                    stopwatch.Restart();
                    currentPosition += speed;
                    LogServices.LogNormal($"单轴运动进行中,目标位置{targetPosition},当前位置：{currentPosition}");
                }
                if (currentPosition >= targetPosition)
                {
                    break;
                }
                pauseEvent.WaitOne();
                Thread.Sleep(1);
            }
            result.IsSuccess = true;
            result.Message = "单轴运动完成";
            return result;
        });
        return result;
    }

    public override async Task<OperateResult> PauseAsync()
    {
        await Task.Delay(50);
        pauseEvent.Reset();
        WorkStatus = WorkStatusTypes.Paused;
        return OperateResult.Success("单轴运动已暂停");
    }

    public override async Task<OperateResult> ResumeAsync()
    {
        await Task.Delay(50);
        pauseEvent.Set();
        WorkStatus = WorkStatusTypes.Running;
        return OperateResult.Success("单轴运动已恢复");
    }


    public override async Task<OperateResult> StopAsync()
    {
        await Task.Delay(50);
        cts.Cancel();
        WorkStatus = WorkStatusTypes.Stopped;
        return OperateResult.Success("单轴运动已停止");
    }
}
