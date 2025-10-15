using iPEBGMotionStudio.Models;
using PropertyChanged;
using System.Windows;

namespace iPEBGMotionStudio.ViewModels;



[AddINotifyPropertyChangedInterface]
public class ConnectorViewModel
{
    public Guid Id { get; set; }

    public Guid SourceId { get; set; }

    public Guid ParentId { get; set; }

    public string Name { get; set; }

    public ParaTypes ParaType { get; }

    private object outputValue;
    public object Value
    {
        get => outputValue;
        set
        {
            outputValue = value;
            Observers.ForEach(o => o.Value = outputValue);
        }
    }

    public bool IsInput { get; set; }

    public bool IsConnected { get; set; }


    public Point Anchor { get; set; }


    public NodifyObservableCollection<ConnectorViewModel> Observers { get; } = [];


    public ConnectorViewModel(string name, ParaTypes type, Guid parent, bool isIput = false)
    {
        Name = name;
        ParaType = type;
        ParentId = parent;
        IsInput = isIput;
        SetDefautlValue();
        Observers.WhenAdded((cn) => cn.Value = Value);
        Observers.WhenRemoved((cn) => cn?.SetDefautlValue());
    }

    public void SetDefautlValue()
    {
        switch (ParaType)
        {
            case ParaTypes.Number:
                Value = 0.0;
                break;
            case ParaTypes.NumberList:
                Value = new DoubleList();
                break;
            case ParaTypes.RC:
                Value = new Point2D();
                break;
            case ParaTypes.RCList:
                Value = new Point2DList();
                break;
            case ParaTypes.RCA:
                Value = new Point3D();
                break;
            case ParaTypes.RCAList:
                Value = new Point2DAList();
                break;
            case ParaTypes.String:
                Value = null;
                break;
            case ParaTypes.StringList:
                Value = new StringList();
                break;
            case ParaTypes.Image:
                Value = new KeyMat();
                break;
            default:
                break;
        }
    }

}
