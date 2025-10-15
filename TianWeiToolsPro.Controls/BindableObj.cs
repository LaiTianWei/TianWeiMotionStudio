using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TianWeiToolsPro.Controls;

public class BindableObj : INotifyPropertyChanged
{
    #region INotifyPropertyChanged接口实现

    public event PropertyChangedEventHandler PropertyChanged;

    protected virtual void RaisePropertyChanged([CallerMemberName] string propertyName = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    protected virtual bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(storage, value))
        {
            return false;
        }
        else
        {
            storage = value;
            RaisePropertyChanged(propertyName);
            return true;
        }
    }

    protected virtual bool SetProperty<T>(ref T storage, T value, Action onChanged, [CallerMemberName] string propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(storage, value))
        {
            return false;
        }
        else
        {
            storage = value;
            RaisePropertyChanged(propertyName);
            onChanged?.Invoke();
            return true;
        }
    }

    #endregion
}
