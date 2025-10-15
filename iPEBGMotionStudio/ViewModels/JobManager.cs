using iPEBGMotionStudio.ViewModels;
using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.Models;

public class JobManager
{

    public NodifyObservableCollection<JobBase> Jobs { get; set; } = [];

    public JobManager()
    {

    }

    public void Clear()
    {
        Jobs.Clear();
    }

    public void AddJob(JobBase job)
    {
        Jobs.Add(job);
    }

    public void RemoveJob(JobBase job)
    {
        Jobs.Remove(job);
    }

}
