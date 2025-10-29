using PropertyChanged;
using System.Windows.Controls;

namespace iPEBGMotionStudio.Views;

[AddINotifyPropertyChangedInterface]
public partial class WorkGroupOutputSettingView : UserControl
{
    public WorkGroupOutput ViewModel { get; set; }

    public WorkGroupOutputSettingView()
    {
        InitializeComponent();
        DataContext = this;
    }

    public WorkGroupOutputSettingView(WorkGroupOutput viewModel)
    {
        InitializeComponent();
        DataContext = this;
        ViewModel = viewModel;
    }

}
