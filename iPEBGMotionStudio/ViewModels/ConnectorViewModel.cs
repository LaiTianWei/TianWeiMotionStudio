using iPEBGMotionStudio.Services;
using PropertyChanged;
using System.Collections;

namespace iPEBGMotionStudio.ViewModels;

[AddINotifyPropertyChangedInterface]
public class ConnectorViewModel
{
    private static readonly Dictionary<ParaTypes, Type> dataTypeMap = new()
    {
        { ParaTypes.Bool, typeof(bool) },
        { ParaTypes.Byte, typeof(byte) },
        { ParaTypes.Short, typeof(short) },
        { ParaTypes.Int, typeof(int) },
        { ParaTypes.Float, typeof(float) },
        { ParaTypes.Double, typeof(double) },
        { ParaTypes.String, typeof(string) },
        { ParaTypes.Point2d, typeof(Point2d) },
        { ParaTypes.Point3d, typeof(Point3d) },
        { ParaTypes.BoolList, typeof(ListEx<bool>) },
        { ParaTypes.ByteList, typeof(ListEx<byte>) },
        { ParaTypes.ShortList, typeof(ListEx<short>) },
        { ParaTypes.IntList, typeof(ListEx<int>) },
        { ParaTypes.FloatList, typeof(ListEx<float>) },
        { ParaTypes.DoubleList, typeof(ListEx<double>) },
        { ParaTypes.StringList, typeof(ListEx<string>) },
        { ParaTypes.Point2dList, typeof(ListEx<Point2d>) },
        { ParaTypes.Point3dList, typeof(ListEx<Point3d>) },
    };

    public event EventHandler<ConnectorViewModel> OnParaTypeChanged;

    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SourceId { get; set; }
    public Guid ParentId { get; set; }

    public bool IsInput { get; set; }
    public bool IsConnected { get; set; }
    public Point Anchor { get; set; }

    public NodifyObservableCollection<ConnectorViewModel> Observers { get; } = [];

    public List<ConnectorViewModel> ParaTypeObservers { get; } = [];

    public string ParaName { get; set; }

    public static ParaTypes[] ParaTypesSource => (ParaTypes[])Enum.GetValues(typeof(ParaTypes));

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
            // 类型变更时，清空所有观察者，避免类型不匹配
            paraType = value;
            SetDefaultValue();
            foreach (var observer in ParaTypeObservers)
            {
                observer.ParaType = paraType;
            }
            OnParaTypeChanged?.Invoke(null, this);
        }
    }

    private object paraValue;

    public object ParaValue
    {
        get => paraValue;
        set
        {
            try
            {
                var convedValue = ConvertToParaType(value, ParaType);
                if (convedValue == null || convedValue.Equals(paraValue))
                {
                    return;
                }
                paraValue = convedValue;
                foreach (var observer in Observers.Where(observer => observer.paraType == paraType))
                {
                    // 将新值传播给所有类型兼容的观察者
                    observer.ParaValue = paraValue;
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
                connector.ParaValue = ParaValue;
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

    /// <summary> 将值重置为其类型的默认值（由 dataTypeMap 驱动）。 </summary>
    private void SetDefaultValue()
    {
        ParaValue = CreateDefaultFor(paraType, 3);
    }


    private static bool IsListExType(Type t)
    {
        return t.IsGenericType && t.GetGenericTypeDefinition() == typeof(ListEx<>);
    }


    private static object CreateDefaultFor(ParaTypes kind, int initCapacity)
    {
        // None 或未映射：返回 null
        if (!dataTypeMap.TryGetValue(kind, out var targetType))
        {
            return null;
        }

        // string => 非 null 默认
        if (targetType == typeof(string))
        {
            return string.Empty;
        }

        // ListEx<T>：Point/Point3d 列表保持空表，其它列表按容量初始化
        if (IsListExType(targetType))
        {
            var instance = Activator.CreateInstance(targetType, initCapacity);
            return instance;
        }

        // 值类型（bool/数值/结构体）=> default(T)
        if (targetType.IsValueType)
        {
            var instance = Activator.CreateInstance(targetType);
            return instance;
        }

        // 其它引用类型（当前只有 string 被支持）=> null
        return null;
    }


    private static object ConvertToParaType(object value, ParaTypes target)
    {
        // 未映射类型：直接返回
        if (!dataTypeMap.TryGetValue(target, out var targetType))
        {
            return value;
        }

        // ListEx<T>
        if (IsListExType(targetType))
        {
            var elemType = targetType.GetGenericArguments()[0];
            return InvokeToListGeneric(elemType, value);
        }

        // string
        if (targetType == typeof(string))
        {
            return value?.ToString() ?? string.Empty;
        }

        // 自定义结构体：仅接受类型匹配
        if (targetType == typeof(Point2d) || targetType == typeof(Point3d))
        {
            return targetType.IsInstanceOfType(value)
                ? value
                : ThrowIncompatible(value, target);
        }

        // 其他标量（bool/byte/short/int/float/double）
        return Convert.ChangeType(value, targetType);
    }


    // 反射入口：调用泛型 ToList<T>(object)
    private static object InvokeToListGeneric(Type elementType, object value)
    {
        var method = typeof(ConnectorViewModel).GetMethod(
            nameof(ToListGeneric),
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        var generic = method!.MakeGenericMethod(elementType);
        return generic.Invoke(null, [value])!;
    }


    // 仅供反射调用的桥接方法
    private static ListEx<T> ToListGeneric<T>(object value)
    {
        if (value is ListEx<T> list)
        {
            return list;
        }

        if (value is IEnumerable enumerable && value is not string)
        {
            var result = new ListEx<T>();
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
    {
        throw new InvalidCastException($"无法将类型 {value?.GetType().FullName ?? "null"} 转换为目标参数类型 {target}。");
    }
}
