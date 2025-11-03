using TianWeiToolsPro.Common.Models;

namespace iPEBGMotionStudio.ViewModels;

/// <summary>
/// Ãıº˛≈–∂œ≈‰÷√
/// </summary>
public class WorkConditionSettings : WorkSettingsBase
{
    public Conditions Condition { get; set; } = Conditions.Equal;
}


public class WorkCycleSettings : WorkSettingsBase
{
    public Conditions Condition { get; set; } = Conditions.Equal;

    public bool IsUseMaxCycle { get; set; } = false;

    public int MaxCycleCount { get; set; } = 10;

}

