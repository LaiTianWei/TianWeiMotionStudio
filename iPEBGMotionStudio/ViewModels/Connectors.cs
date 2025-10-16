using PropertyChanged;

namespace iPEBGMotionStudio.ViewModels;

public class Connectors : NodifyObservableCollection<Connector>
{
    [SuppressPropertyChangedWarnings]
    public object this[string name]
    {
        get => this.FirstOrDefault(item => item.Name == name)?.Value;
        set
        {
            Connector para = this.FirstOrDefault(item => item.Name == name);
            if (para != null)
            {
                para.Value = value;
            }
        }
    }
}