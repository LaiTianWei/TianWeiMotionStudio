using PropertyChanged;
using System.Windows.Controls;

namespace iPEBGMotionStudio.Views;

[AddINotifyPropertyChangedInterface]
public partial class SingleAxisMotionSettingView : UserControl
{
    public SingleAxisMotion ViewModel { get; set; }

    public SingleAxisMotionSettingView()
    {
        InitializeComponent();
        DataContext = this;
    }

    public SingleAxisMotionSettingView(SingleAxisMotion viewModel)
    {
        InitializeComponent();
        DataContext = this;
        ViewModel = viewModel;
    }

}
