using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.Interfaces;


public interface IJob
{
    Task<OperateResult> StartRunAsync();
    Task<OperateResult> PauseRunAsync();

    Task<OperateResult> ResumeRunAsync();
    Task<OperateResult> StopRunAsync();
}
