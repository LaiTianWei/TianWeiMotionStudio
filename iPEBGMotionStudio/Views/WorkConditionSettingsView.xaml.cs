using PropertyChanged;
using System.Windows.Controls;

namespace iPEBGMotionStudio.Views;

[AddINotifyPropertyChangedInterface]
public partial class WorkConditionSettingsView : UserControl
{
    public WorkCondition ViewModel { get; set; }

    public Conditions[] ConditionsArray { get; } = (Conditions[])System.Enum.GetValues(typeof(Conditions));

    public WorkConditionSettingsView()
    {
        InitializeComponent();
        DataContext = this;
    }

    public WorkConditionSettingsView(WorkCondition viewModel)
    {
        InitializeComponent();
        DataContext = this;
        ViewModel = viewModel;
    }

}
