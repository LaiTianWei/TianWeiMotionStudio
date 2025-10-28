using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.Interfaces;


public interface IWork
{
    Task<OperateResult> StartRunAsync();
    Task<OperateResult> PauseRunAsync();

    Task<OperateResult> ResumeRunAsync();
    Task<OperateResult> StopRunAsync();
}
