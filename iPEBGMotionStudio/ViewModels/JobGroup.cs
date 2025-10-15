using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.ViewModels;

public class JobGroup : JobBase, IJobGroup
{
    public Size GroupSize { get; set; }

    public override string Title => "工作组";

    public override ToolTypes ToolType => ToolTypes.GroupTool;

    public NodifyObservableCollection<JobBase> Children { get; set; } = [];


    public async override List<Task<OperateResult>> Pause()
    {
        List<Task<OperateResult>> tasks = [];
        foreach (var child in Children)
        {
            var task = child.Pause();
            tasks.Add(task);
        }
        var results = await Task.WhenAll(tasks);
        if (results.All(r => r.IsSuccess))
        {
            JobStatus = JobStatus.Paused;
        }
        var failures = results.Where(r => !r.IsSuccess).ToList();
        return failures;
    }

    public Task<OperateResult> PauseAll()
    {
        throw new NotImplementedException();
    }

    public override Task<OperateResult> Start()
    {
        throw new NotImplementedException();
    }

    public Task<OperateResult> StartAll()
    {
        throw new NotImplementedException();
    }

    public override Task<OperateResult> Stop()
    {
        throw new NotImplementedException();
    }

    public Task<OperateResult> StopAll()
    {
        throw new NotImplementedException();
    }
}
