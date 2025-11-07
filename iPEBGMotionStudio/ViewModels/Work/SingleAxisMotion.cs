using iPEBGMotionStudio.Services;
using System.Diagnostics;
using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.ViewModels;

public class SingleAxisMotion : WorkBase
{
    public override string WorkName { get; set; } = "单轴运动";

    public override WorkSettingsBase Settings { get; set; } = new SingleAxisMotionSettings();
    public SingleAxisMotionSettings AxisSetting => Settings as SingleAxisMotionSettings;

    public override WorkTypes WorkType => WorkTypes.SingleAxisMotion;

    private readonly static Random random = new();

    public FlowInput Input { get; set; }

    public FlowOutput Output { get; set; }

    public SingleAxisMotion()
    {
        Input = new FlowInput(Id);
        Output = new FlowOutput(Id);
    }

    protected override async Task<OperateResult> DoStartRunAsync()
    {
        WorkState = WorkStates.Running;

        try
        {
            // 目标与速度（若未配置则给出合理默认）
            double targetPosition = AxisSetting.TargetPosition != 0 ? AxisSetting.TargetPosition : 300.0;
            double startPosition = 0.0;
            double distance = Math.Abs(targetPosition - startPosition);

            double speed = AxisSetting.MaxSpeed > 0
                ? AxisSetting.MaxSpeed
                : random.Next(100, 300) / 10.0; // 默认 10~30 单位/秒

            // 总时长与自适应分片
            var totalMs = distance <= 0 || speed <= 0 ? 0 : (int)Math.Round(distance / speed * 1000.0);
            var total = TimeSpan.FromMilliseconds(Math.Max(0, totalMs));
            var sliceMs = (int)Math.Clamp(totalMs / 20.0, 10, 200);
            var slice = TimeSpan.FromMilliseconds(sliceMs <= 0 ? 50 : sliceMs);

            // 计时器：sw 控制进度；logSw 控制日志频率
            var sw = Stopwatch.StartNew();
            var logSw = Stopwatch.StartNew();

            double currentPosition = startPosition;

            while (sw.Elapsed < total)
            {
                // 暂停处理：在等待前停止计时，恢复后继续
                var waitTask = pauseGate.WaitAsync(cts.Token);
                if (!waitTask.IsCompleted)
                {
                    sw.Stop();
                    try
                    {
                        await waitTask;
                    }
                    catch (OperationCanceledException)
                    {
                        // 取消：直接抛出，外层统一处理
                        throw;
                    }

                    if (!cts.IsCancellationRequested)
                    {
                        sw.Start();
                    }

                    continue;
                }

                // 取消优先
                cts.Token.ThrowIfCancellationRequested();

                // 本片计划时长
                var remaining = total - sw.Elapsed;
                if (remaining <= TimeSpan.Zero)
                {
                    break;
                }
                var next = remaining < slice ? remaining : slice;

                // 进度估算：按已用时间计算当前位置
                var elapsedSec = sw.Elapsed.TotalSeconds;
                currentPosition = startPosition + Math.Min(distance, speed * elapsedSec);
                if (logSw.Elapsed >= TimeSpan.FromSeconds(1))
                {
                    logSw.Restart();
                    if (IsPrintLog)
                    {
                        LogServices.LogNormal($"{WorkName}进行中, 速度={speed:f2}，目标位置={targetPosition:f2}, 当前位置：{currentPosition:f2}");
                    }
                }

                // 分片延时，支持取消
                await Task.Delay(next, cts.Token);
            }

            // 结束：对齐到目标位置并记录
            currentPosition = targetPosition;
            string msg = $"{WorkName}运动完成! 目标位置={targetPosition:f2}, 当前位置：{currentPosition:f2}";
            if (IsPrintLog)
            {
                LogServices.LogNormal(msg);
            }
            WorkState = WorkStates.Completed;
            return OperateResult.Success(msg);
        }
        catch (OperationCanceledException)
        {
            WorkState = WorkStates.Stopped;
            return OperateResult.Success($"{WorkName}已取消");
        }
    }

    public override async Task<OperateResult> PauseRunAsync()
    {
        if (WorkState == WorkStates.Running)
        {
            pauseGate.Reset();
            WorkState = WorkStates.Paused;
        }

        var operateResult = OperateResult.Success($"{WorkName}已暂停");
        var result = await Task.FromResult(operateResult);
        return result;
    }

    public override async Task<OperateResult> ResumeRunAsync()
    {
        if (WorkState == WorkStates.Paused)
        {
            pauseGate.Set();
            WorkState = WorkStates.Running;
        }

        var operateResult = OperateResult.Success($"{WorkName}已恢复");
        var result = await Task.FromResult(operateResult);
        return result;
    }

    public override async Task<OperateResult> StopRunAsync()
    {
        // 触发取消（幂等）
        if (!cts.IsCancellationRequested)
        {
            await cts.CancelAsync();
        }

        // 若处于暂停，先唤醒以尽快响应取消
        pauseGate.Set();
        WorkState = WorkStates.Stopped;

        var operateResult = OperateResult.Success($"{WorkName}已停止");
        var result = await Task.FromResult(operateResult);
        return result;
    }
}
