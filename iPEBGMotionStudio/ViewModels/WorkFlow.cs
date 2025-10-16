using iPEBGMotionStudio.ViewModels;
using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.Models;

public class WorkFlow
{

    public NodifyObservableCollection<WorkBase> Jobs { get; set; } = [];

    public WorkFlow()
    {

    }

    public void Clear()
    {
        Jobs.Clear();
    }

    public void AddJob(WorkBase job)
    {
        Jobs.Add(job);
    }

    public void RemoveJob(WorkBase job)
    {
        Jobs.Remove(job);
    }

    public async Task<OperateResult> StartRunAsync()
    {
        OperateResult result = OperateResult.Success();
        if (!Jobs.Any())
        {
            result.Message = "没有可运行的工作";
            return result;
        }

        foreach (WorkBase job in Jobs)
        {
            var tempResult = await job.StartAsync();
            if (!tempResult.IsSuccess)
            {
                result.Message = job.ToolType switch
                {
                    WorkTypes.SubWork => $"子工作:{job.JobName}运行失败，原因：{tempResult.Message}",
                    WorkTypes.WorkGroup => $"工作组:{job.JobName}运行失败，原因：{tempResult.Message}",
                    _ => $"子工作:{job.JobName}运行失败，原因：{tempResult.Message}",
                };
                return result;
            }
        }
        return result;
    }

}
