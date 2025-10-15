using PropertyChanged;

namespace TianWeiToolsPro.Common.Mvvm;

[AddINotifyPropertyChangedInterface]
public class ViewModelBase
{

    protected virtual void Init()
    {
        InitFields();
        InitPropeties();
        InitCommands();
        InitEvents();
    }

    protected virtual void InitFields() { }

    protected virtual void InitPropeties() { }

    protected virtual void InitCommands() { }

    protected virtual void InitEvents() { }

}
