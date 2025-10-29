using PropertyChanged;
using System.Windows.Controls;

namespace iPEBGMotionStudio.Views;

[AddINotifyPropertyChangedInterface]
public partial class WorkGroupInputSettingView : UserControl
{
    public WorkGroupInput ViewModel { get; set; }

    public WorkGroupInputSettingView()
    {
        InitializeComponent();
        DataContext = this;
    }

    public WorkGroupInputSettingView(WorkGroupInput viewModel)
    {
        InitializeComponent();
        ViewModel = viewModel;
        DataContext = this;
    }

}
