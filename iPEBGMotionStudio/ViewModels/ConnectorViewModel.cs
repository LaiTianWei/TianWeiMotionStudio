using PropertyChanged;
using TianWeiToolsPro.Common.Extensions;

namespace iPEBGMotionStudio.ViewModels;



[AddINotifyPropertyChangedInterface]
public class ConnectorViewModel
{
    public Guid Id { get; set; }

    public Guid SourceId { get; set; }

    public Guid ParentId { get; set; }

    public string ParaName { get; set; }

    public static ParaTypes[] ParaTypeArray { get; } = (ParaTypes[])Enum.GetValues(typeof(ParaTypes));

    public ParaTypes ParaType { get; set; }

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


    public ConnectorViewModel()
    {
        
    }

    public ConnectorViewModel(string name, ParaTypes type, Guid parent, bool isIput = false)
    {
        ParaName = name;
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
                Value = new List<double>();
                break;
            case ParaTypes.Point:
                Value = new Point2d();
                break;
            case ParaTypes.PointList:
                Value = new Point2dList();
                break;
            case ParaTypes.Point3d:
                Value = new Point3d();
                break;
            case ParaTypes.Point3dList:
                Value = new Point3dList();
                break;
            case ParaTypes.String:
                Value = string.Empty;
                break;
            case ParaTypes.StringList:
                Value = new List<string>();
                break;
            default:
                break;
        }
    }

}
