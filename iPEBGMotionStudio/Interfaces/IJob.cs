using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.Interfaces;


public interface IJob
{
    public Task<OperateResult> StartAsync();
    public Task<OperateResult> PauseAsync();
    public Task<OperateResult> StopAsync();
}
