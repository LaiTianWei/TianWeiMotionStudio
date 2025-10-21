using PropertyChanged;
using System.Windows.Controls;

namespace iPEBGMotionStudio.Views;

[AddINotifyPropertyChangedInterface]
public partial class WorkGroupSettingView : UserControl
{
    public WorkGroup WorkGroup { get; set; }

    public WorkGroupSettingView()
    {
        InitializeComponent();
        DataContext = this;
    }

}
