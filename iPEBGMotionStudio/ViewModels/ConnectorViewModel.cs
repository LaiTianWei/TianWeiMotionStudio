using iPEBGMotionStudio.Services;
using PropertyChanged;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace iPEBGMotionStudio.ViewModels;

public class ConnectorViewModel
{

    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SourceId { get; set; }
    public Guid ParentId { get; set; }


    public static ParaTypes[] ParaTypesSource { get; set; } = (ParaTypes[])Enum.GetValues(typeof(ParaTypes));


    public bool IsInput { get; set; }
    public bool IsConnected { get; set; }
    public Point Anchor { get; set; }


    public NodifyObservableCollection<ConnectorViewModel> Observers { get; } = [];

    public string ParaName { get; set; }

    private ParaTypes paraType = ParaTypes.None;
    public ParaTypes ParaType
    {
        get => paraType;
        set
        {
            if (paraType == value)
            {
                return;
            }
            foreach (var observer in Observers.Where(observer => observer.paraType == paraType))
            {
                // 类型不兼容时，断开连接
                Observers.Remove(observer);
            }
            paraType = value;
            SetDefaultValue();
        }
    }


    private object innerValue;

    public object Value
    {
        get => innerValue;
        set
        {
            try
            {
                var convedValue = ConvertToParaType(value, ParaType);
                if (convedValue == null || convedValue.Equals(innerValue))
                {
                    return;
                }
                innerValue = convedValue;
                foreach (var observer in Observers.Where(observer => observer.paraType == paraType))
                {
                    // 将新值传播给所有类型兼容的观察者
                    observer.Value = innerValue;
                }
            }
            catch (Exception)
            {
                LogServices.LogException("参数值转换失败，请检测参数值的格式是否正确！");
            }
        }
    }



    public ConnectorViewModel()
    {
        Observers.WhenAdded(connector =>
        {
            if (connector.paraType == paraType)
            {
                connector.Value = Value;
            }
        });
    }


    /// <summary> 构造一个新的 ConnectorViewModel。 </summary>
    public ConnectorViewModel(string name, ParaTypes paraType, Guid parent, bool isInput = false) : this()
    {
        ParaName = name;
        ParaType = paraType;
        ParentId = parent;
        IsInput = isInput;
        SetDefaultValue();
    }

    /// <summary> 将值重置为其类型的默认值。 </summary>
    private void SetDefaultValue()
    {
        switch (paraType)
        {
            case ParaTypes.Bool:
                Value = false;
                break;
            case ParaTypes.BoolList:
                Value = new List<bool>();
                break;
            case ParaTypes.Byte:
                Value = (byte)0;
                break;
            case ParaTypes.ByteList:
                Value = new List<byte>();
                break;              
            case ParaTypes.Short:
                Value = (short)0;
                break;
            case ParaTypes.ShortList:
                Value = new List<short>();
                break;
            case ParaTypes.Int:
                Value = 0;
                break;
            case ParaTypes.IntList:
                Value = new List<int>();
                break;
            case ParaTypes.Float:
                Value = 0f;
                break;
            case ParaTypes.FloatList:
                Value = new List<float>();
                break;
            case ParaTypes.Double:
                Value = 0.0;
                break;
            case ParaTypes.DoubleList:
                Value = new List<double>();
                break;
            case ParaTypes.String:
                 Value = string.Empty;
                break;
            case ParaTypes.StringList:
                Value = new List<string>();
                break;
            case ParaTypes.Point:
                Value = new Point2d();
                break;
            case ParaTypes.PointList:
                Value = new List<Point2d>();
                break;
            case ParaTypes.Point3d:
                Value = new Point3d();
                break;
            case ParaTypes.Point3dList:
                innerValue = new Point3dList();
                break;
            default:
                innerValue = null;
                break;
        }
    }

    private static object ConvertToParaType(object value, ParaTypes target)
    {
        // 先处理列表类型
        return target switch
        {
            ParaTypes.BoolList => ToList<bool>(value),
            ParaTypes.ByteList => ToList<byte>(value),
            ParaTypes.ShortList => ToList<short>(value),
            ParaTypes.IntList => ToList<int>(value),
            ParaTypes.FloatList => ToList<float>(value),
            ParaTypes.DoubleList => ToList<double>(value),
            ParaTypes.StringList => ToList<string>(value),

            // 标量基础类型
            ParaTypes.Bool => Convert.ToBoolean(value),
            ParaTypes.Byte => Convert.ToByte(value),
            ParaTypes.Short => Convert.ToInt16(value),
            ParaTypes.Int => Convert.ToInt32(value),
            ParaTypes.Float => Convert.ToSingle(value),
            ParaTypes.Double => Convert.ToDouble(value),
            ParaTypes.String => value?.ToString() ?? string.Empty,

            // 自定义结构/列表：仅在类型匹配时接受，避免不明确的解析
            ParaTypes.Point => value is Point2d p2 ? p2 : ThrowIncompatible(value, target),
            ParaTypes.PointList => value is Point2dList p2l ? p2l : ThrowIncompatible(value, target),
            ParaTypes.Point3d => value is Point3d p3 ? p3 : ThrowIncompatible(value, target),
            ParaTypes.Point3dList => value is Point3dList p3l ? p3l : ThrowIncompatible(value, target),

            // 未知类型：直接返回
            _ => value
        };
    }

    private static List<T> ToList<T>(object value)
    {
        if (value is List<T> list) return list;

        if (value is IEnumerable enumerable && value is not string)
        {
            var result = new List<T>();
            foreach (var item in enumerable)
            {
                if (item is T ok)
                {
                    result.Add(ok);
                }
                else
                {
                    // 尝试数值/字符串到目标类型转换
                    var converted = (T)Convert.ChangeType(item, typeof(T));
                    result.Add(converted);
                }
            }
            return result;
        }

        // 单值场景：当绑定传入单个值时，包装为单元素列表
        if (value is T single)
        {
            return [single];
        }

        var singleConverted = (T)Convert.ChangeType(value, typeof(T));
        return [singleConverted];
    }

    private static object ThrowIncompatible(object value, ParaTypes target)
        => throw new InvalidCastException($"无法将类型 {value?.GetType().FullName ?? "null"} 转换为目标参数类型 {target}。");
}
