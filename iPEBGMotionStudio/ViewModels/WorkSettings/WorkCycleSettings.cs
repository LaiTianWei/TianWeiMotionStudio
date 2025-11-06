namespace iPEBGMotionStudio.ViewModels;

public class WorkCycleSettings : WorkSettingsBase
{
    public Conditions Condition { get; set; } = Conditions.Equal;

    public bool IsUseMaxCycle { get; set; } = true;

    public int MaxCycleCount { get; set; } = 3;

}

