using PropertyChanged;

namespace iPEBGMotionStudio.ViewModels;

public class ConnectorViewModels : NodifyObservableCollection<ConnectorViewModel>
{
    [SuppressPropertyChangedWarnings]
    public object this[string name]
    {
        get => this.FirstOrDefault(item => item.Name == name)?.Value;
        set
        {
            ConnectorViewModel para = this.FirstOrDefault(item => item.Name == name);
            if (para != null)
            {
                para.Value = value;
            }
        }
    }
}