using PropertyChanged;
using System.Windows.Controls;

namespace iPEBGMotionStudio.Views;

[AddINotifyPropertyChangedInterface]
public partial class WorkDelaySettingsView : UserControl
{
    public WorkDelay ViewModel { get; set; }

    public WorkDelaySettingsView()
    {
        InitializeComponent();
        DataContext = this;
    }

    public WorkDelaySettingsView(WorkDelay viewModel)
    {
        InitializeComponent();
        DataContext = this;
        ViewModel = viewModel;
    }

}
