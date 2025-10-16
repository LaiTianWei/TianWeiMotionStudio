using iPEBGMotionStudio.ViewModels;
using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.Interfaces;

public interface IJobGroup
{
    NodifyObservableCollection<WorkBase> Children { get; set; }

    public Task<OperateResultList> StartAllAsync();
    public Task<OperateResultList> PauseAllAsync();
    public Task<OperateResultList> StopAllAsync();
}
