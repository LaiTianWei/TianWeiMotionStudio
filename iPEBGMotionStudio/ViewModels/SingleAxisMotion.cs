using iPEBGMotionStudio.Services;
using PropertyChanged;
using System.Diagnostics;
using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.ViewModels;

[AddINotifyPropertyChangedInterface]
public class AxisSettings
{
    public int CardNumber { get; set; } = 0;

    public int AxisNumber { get; set; } = 0;

    public double MaxSpeed { get; set; } = 20.0;

    public double Acceleration { get; set; } = 10.0;

    public double Deceleration { get; set; } = 10.0;

    public double TargetPosition { get; set; } = 300.0;

}



public class SingleAxisMotion : WorkBase
{
    public override string WorkName { get; set; } = "单轴运动";

    public AxisSettings AxisSetting { get; set; } = new AxisSettings();

    public override WorkTypes ToolType => WorkTypes.SingleAxisMotion;

    private readonly static Random random = new();


    public SingleAxisMotion()
    {
        Inputs.Add(new ConnectorViewModel<object>(null, null, Id, true));
        Outputs.Add(new ConnectorViewModel<object>(null, null, Id));
    }

    protected override async Task<OperateResult> DoStartRunAsync()
    {
        var result = await Task.Run(() =>
        {
            WorkState = WorkStates.Running;
            //模拟运动
            OperateResult result = new();
            Stopwatch stopwatch = Stopwatch.StartNew();
            double targetPosition = 300.0;
            double currentPosition = 0; //假设运动距离为100单位
            double speed = random.Next(100, 300) / 10.0; //假设速度为10单位/秒
            while (true)
            {
                if (CancellationToken.IsCancellationRequested)
                {
                    result.Message = "单轴运动已经取消";
                    result.IsSuccess = true;
                    return result;
                }
                if (stopwatch.Elapsed.TotalSeconds >= 1)
                {
                    stopwatch.Restart();
                    currentPosition += speed;
                    LogServices.LogNormal($"{WorkName}进行中,速度={speed:f2}，目标位置{targetPosition:f2},当前位置：{currentPosition:f2}");
                }
                if (currentPosition >= targetPosition)
                {
                    break;
                }
                PauseEvent.WaitOne();
                Thread.Sleep(1);
            }
            string msg = $"{WorkName}运动完成!目标位置{targetPosition:f2},当前位置：{currentPosition:f2}";
            LogServices.LogNormal(msg);
            result.IsSuccess = true;
            result.Message = msg;
            return result;
        });
        return result;
    }

    public override async Task<OperateResult> PauseRunAsync()
    {
        await Task.Delay(50);
        PauseEvent.Reset();
        WorkState = WorkStates.Paused;
        return OperateResult.Success("单轴运动已暂停");
    }

    public override async Task<OperateResult> ResumeRunAsync()
    {
        await Task.Delay(50);
        PauseEvent.Set();
        WorkState = WorkStates.Running;
        return OperateResult.Success("单轴运动已恢复");
    }

    public override async Task<OperateResult> StopRunAsync()
    {
        await Task.Delay(50);
        CancellationToken.Cancel();
        WorkState = WorkStates.Stopped;
        return OperateResult.Success("单轴运动已停止");
    }
}
