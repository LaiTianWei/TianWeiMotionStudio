using PropertyChanged;
using System.Windows.Controls;

namespace iPEBGMotionStudio.Views;

[AddINotifyPropertyChangedInterface]
public partial class WorkCycleSettingsView : UserControl
{
    public WorkCycle ViewModel { get; set; }

    public Conditions[] ConditionsArray { get; } = (Conditions[])System.Enum.GetValues(typeof(Conditions));

    public WorkCycleSettingsView()
    {
        InitializeComponent();
        DataContext = this;
    }

    public WorkCycleSettingsView(WorkCycle viewModel)
    {
        InitializeComponent();
        DataContext = this;
        ViewModel = viewModel;
    }

}
