using PropertyChanged;
using System.Windows.Controls;

namespace iPEBGMotionStudio.Views;

[AddINotifyPropertyChangedInterface]
public partial class WorkGroupSettingView : UserControl
{
    public WorkGroup ViewModel { get; set; }

    public WorkGroupSettingView()
    {
        InitializeComponent();
        DataContext = this;
    }

    public WorkGroupSettingView(WorkGroup viewModel)
    {
        InitializeComponent();
        DataContext = this;
        ViewModel = viewModel;
    }

}
