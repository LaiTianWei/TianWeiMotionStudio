using Microsoft.Win32;
using PropertyChanged;
using System.Windows.Controls;

namespace iPEBGMotionStudio.Controls;


[AddINotifyPropertyChangedInterface]
public class UserControlBase : UserControl
{
    protected virtual void Init()
    {
        InitFields();
        InitProperties();
        InitCommands();
        InitEvents();
    }



    protected virtual void InitFields()
    {

    }

    protected virtual void InitProperties()
    {

    }

    protected virtual void InitCommands()
    {

    }

    protected virtual void InitEvents()
    {

    }

}
