using PropertyChanged;

namespace iPEBGMotionStudio.ViewModels;

[AddINotifyPropertyChangedInterface]
public class SingleAxisMotionSettings : WorkSettingsBase
{
    public int CardNumber { get; set; } = 0;

    public int AxisNumber { get; set; } = 0;

    public double MaxSpeed { get; set; } = 20.0;

    public double Acceleration { get; set; } = 10.0;

    public double Deceleration { get; set; } = 10.0;

    public double TargetPosition { get; set; } = 300.0;

}
