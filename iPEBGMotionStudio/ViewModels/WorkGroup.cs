using System.Text;
using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.ViewModels;

public class WorkGroup : WorkBase
{
    /// <summary>子工作是否并行的</summary>
    public bool IsParallel { get; set; }

    public Size GroupSize { get; set; }

    public override string WorkName => "工作组";

    public override string Alias { get; set; }
    public override string Description { get; set; }

    public override WorkTypes ToolType => WorkTypes.WorkGroup;

    public NodifyObservableCollection<WorkBase> Children { get; set; } = [];

    public override async Task<OperateResult> StartAsync()
    {
        OperateResult result = IsParallel ? await ParallelStartAsync() : await SerialStartAsync();
        return result;
    }


    private async Task<OperateResult> ParallelStartAsync()
    {
        OperateResult result = new();
        var tasks = Children.Select(x => x.StartAsync());
        var results = await Task.WhenAll(tasks);
        if (results.Any(r => r.IsSuccess == false))
        {
            WorkStatus = WorkStatusTypes.Error;
            var failures = results.Where(r => !r.IsSuccess);
            StringBuilder stringBuilder = new();
            foreach (var item in failures)
            {
                stringBuilder.AppendLine(item.Message);
            }
            result.Message = stringBuilder.ToString();
            return result;
        }
        WorkStatus = WorkStatusTypes.Running;
        result.IsSuccess = true;
        return result;
    }

    private async Task<OperateResult> SerialStartAsync()
    {
        OperateResult result = new();
        foreach (var work in Children)
        {
            var tempResult = await work.StartAsync();
            if (!tempResult.IsSuccess)
            {
                return tempResult;
            }
        }
        WorkStatus = WorkStatusTypes.Running;
        result.IsSuccess = true;
        return result;
    }


    public override async Task<OperateResult> PauseAsync()
    {
        OperateResult result = new();
        var tasks = Children.Select(x => x.PauseAsync());
        var results = await Task.WhenAll(tasks);
        if (results.Any(r => r.IsSuccess == false))
        {
            WorkStatus = WorkStatusTypes.Error;
            var failures = results.Where(r => !r.IsSuccess);
            StringBuilder stringBuilder = new();
            foreach (var item in failures)
            {
                stringBuilder.AppendLine(item.Message);
            }
            result.Message = stringBuilder.ToString();
            return result;
        }
        WorkStatus = WorkStatusTypes.Paused;
        result.IsSuccess = true;
        return result;
    }


    public override async Task<OperateResult> ResumeAsync()
    {
        OperateResult result = new();
        foreach (var work in Children)
        {
            var tempResult = await work.ResumeAsync();
            if (!tempResult.IsSuccess)
            {
                return tempResult;
            }
        }
        WorkStatus = WorkStatusTypes.Running;
        result.IsSuccess = true;
        return result;
    }

    public override async Task<OperateResult> StopAsync()
    {
        OperateResult result = new();
        var tasks = Children.Select(x => x.StartAsync());
        var results = await Task.WhenAll(tasks);
        if (results.Any(r => r.IsSuccess == false))
        {
            WorkStatus = WorkStatusTypes.Error;
            var failures = results.Where(r => !r.IsSuccess);
            StringBuilder stringBuilder = new();
            foreach (var item in failures)
            {
                stringBuilder.AppendLine(item.Message);
            }
            result.Message = stringBuilder.ToString();
            return result;
        }
        WorkStatus = WorkStatusTypes.Paused;
        result.IsSuccess = true;
        return result;
    }


}
