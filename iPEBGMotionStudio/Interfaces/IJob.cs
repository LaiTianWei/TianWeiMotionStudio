using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.Interfaces;


public interface IJob
{
    Task<OperateResult> StartAsync();
    Task<OperateResult> PauseAsync();

    Task<OperateResult> ResumeAsync();
    Task<OperateResult> StopAsync();
}
