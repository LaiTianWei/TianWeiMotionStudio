using PropertyChanged;

namespace iPEBGMotionStudio.ViewModels;

public class Connectors : NodifyObservableCollection<ConnectorViewModel>
{
    [SuppressPropertyChangedWarnings]
    public object this[string name]
    {
        get => this.FirstOrDefault(item => item.ParaName == name)?.Value;
        set
        {
            ConnectorViewModel para = this.FirstOrDefault(item => item.ParaName == name);
            if (para != null)
            {
                para.Value = value;
            }
        }
    }
}