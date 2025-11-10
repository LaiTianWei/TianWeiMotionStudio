using iPEBGMotionStudio.Services;
using System.Diagnostics;
using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.ViewModels;

public class WorkDelay : WorkBase
{
    public override string WorkName { get; set; } = "延时工作";

    public override WorkSettingsBase Settings { get; set; } = new WorkDelaySettings();

    public WorkDelaySettings DelaySettings => Settings as WorkDelaySettings;


    public override WorkTypes WorkType => WorkTypes.WorkDelay;



    public WorkDelay()
    {
        FlowInputs.Add(new FlowInput(Id));
        FlowOutputs.Add(new FlowOutput(Id));
        IsPrintLog = false;
    }

    protected override async Task<OperateResult> DoStartRunAsync()
    {
        WorkState = WorkStates.Running;

        try
        {
            var totalMs = Math.Max(0, DelaySettings.DelayMilliseconds);
            var total = TimeSpan.FromMilliseconds(totalMs);

            // 自适应粒度：目标分成 ~10 片，限定 10ms~100ms
            var sliceMs = (int)Math.Clamp(totalMs / 10.0, 500, 1000);
            var slice = TimeSpan.FromMilliseconds(sliceMs);

            var stopwatch = Stopwatch.StartNew();
            while (true)
            {
                // 若处于暂停，则在等待前停止计时；恢复后继续计时（取消则直接抛出）
                var waitTask = pauseGate.WaitAsync(cts.Token);
                if (!waitTask.IsCompleted)
                {
                    stopwatch.Stop();
                    try
                    {
                        await waitTask;
                    }
                    catch (OperationCanceledException)
                    {
                        // 取消：不要重启秒表，交由外层处理
                        throw;
                    }

                    if (!cts.IsCancellationRequested)
                    {
                        stopwatch.Start();
                    }
                    continue; // 重新计算剩余时间
                }

                // 取消优先
                cts.Token.ThrowIfCancellationRequested();

                var remaining = total - stopwatch.Elapsed;
                var next = remaining < slice ? remaining : slice;
                if (next <= TimeSpan.Zero)
                {
                    break;
                }

                if (IsPrintLog)
                {
                    // 定期日志
                    LogServices.LogNormal($"{WorkName}进行中，目标延时={totalMs}ms, 剩余延时：{remaining.TotalMilliseconds:f2}ms");

                }

                // 分片延时，支持取消
                await Task.Delay(next, cts.Token);

                if (stopwatch.Elapsed > total)
                {
                    break;
                }
            }

            WorkState = WorkStates.Completed;
            return OperateResult.Success($"{WorkName}已经完成");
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

        // 不在此处重建 CTS，统一交由 WorkBase.StartRunAsync 负责
        var operateResult = OperateResult.Success($"{WorkName}已停止");
        var result = await Task.FromResult(operateResult);
        return result;
    }
}
