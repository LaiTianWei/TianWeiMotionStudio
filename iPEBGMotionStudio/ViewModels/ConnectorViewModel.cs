using iPEBGMotionStudio.Services;
using PropertyChanged;

namespace iPEBGMotionStudio.ViewModels;


public class ConnectorViewModel : ConnectorViewModelBase
{
    private double innerValue;
    public double Value
    {
        get => innerValue;
        set
        {
            innerValue = value;
            // 将新值传播给所有类型兼容的观察者
            foreach (var observer in Observers)
            {
                if (observer is ConnectorViewModel typedObserver)
                {
                    typedObserver.Value = value;
                }
            }
        }
    }

    /// <summary>
    /// 实现基类的抽象属性，以 object 形式暴露值，用于数据绑定。
    /// </summary>
    public override object ValueAsObject
    {
        get => Value;
        set
        {
            try
            {
                // 尝试将传入的值转换为泛型类型 T。
                // 这可以正确处理值类型之间的转换，例如从 double 转换为 int。
                var convertedValue = (double)Convert.ChangeType(value, typeof(double));
                Value = convertedValue;
            }
            catch (Exception)
            {
                LogServices.LogException("参数值转换失败，请检测参数值的格式是否正确！");
            }
        }
    }

    public override ParaTypes ParaType => ParaTypes.Double;


    public ConnectorViewModel()
    {
        Observers.WhenAdded(cn =>
        {
            if (cn is ConnectorViewModel typedCn)
            {
                typedCn.Value = Value;
            }
        });
        Observers.WhenRemoved(cn => cn.SetDefaultValue());
    }

    /// <summary> 构造一个新的 ConnectorViewModel。 </summary>
    public ConnectorViewModel(string name, Guid parent, bool isInput = false)
    {
        ParaName = name;
        ParentId = parent;
        IsInput = isInput;
        Observers.WhenAdded(cn =>
        {
            if (cn is ConnectorViewModel typedCn)
            {
                typedCn.Value = Value;
            }
        });
        Observers.WhenRemoved(cn => cn.SetDefaultValue());
    }

    /// <summary> 将值重置为其类型的默认值。 </summary>
    public override void SetDefaultValue()
    {
        Value = default;
    }
}

public class ConnectorViewModel<T> : ConnectorViewModelBase
{
    private T innerValue;
    public T Value
    {
        get => innerValue;
        set
        {
            innerValue = value;
            // 将新值传播给所有类型兼容的观察者
            foreach (var observer in Observers)
            {
                if (observer is ConnectorViewModel<T> typedObserver)
                {
                    typedObserver.Value = value;
                }
            }
        }
    }

    /// <summary>
    /// 实现基类的抽象属性，以 object 形式暴露值，用于数据绑定。
    /// </summary>
    public override object ValueAsObject
    {
        get => Value;
        set
        {
            try
            {
                // 尝试将传入的值转换为泛型类型 T。
                // 这可以正确处理值类型之间的转换，例如从 double 转换为 int。
                var convertedValue = (T)Convert.ChangeType(value, typeof(T));
                Value = convertedValue;
            }
            catch (Exception)
            {
                LogServices.LogException("参数值转换失败，请检测参数值的格式是否正确！");
            }
        }
    }


    private readonly ParaTypes paraType;
    public override ParaTypes ParaType => paraType;


    public ConnectorViewModel()
    {
        SetDefaultValue();
        paraType = InferParaTypeFromValue(innerValue);
        Observers.WhenAdded(cn =>
        {
            if (cn is ConnectorViewModel<T> typedCn)
            {
                typedCn.Value = Value;
            }
        });
        Observers.WhenRemoved(cn => cn.SetDefaultValue());
    }

    /// <summary> 构造一个新的 ConnectorViewModel。 </summary>
    public ConnectorViewModel(string name, T initialValue, Guid parent, bool isInput = false)
    {
        ParaName = name;
        ParentId = parent;
        IsInput = isInput;
        innerValue = initialValue;
        paraType = InferParaTypeFromValue(initialValue);
        Observers.WhenAdded(cn =>
        {
            if (cn is ConnectorViewModel<T> typedCn)
            {
                typedCn.Value = Value;
            }
        });
        Observers.WhenRemoved(cn => cn.SetDefaultValue());
    }

    /// <summary> 将值重置为其类型的默认值。 </summary>
    public override void SetDefaultValue()
    {
        Value = default;
    }

    private static ParaTypes InferParaTypeFromValue(object value)
    {
        return value switch
        {
            bool => ParaTypes.Bool,
            List<bool> => ParaTypes.BoolList,
            byte => ParaTypes.Byte,
            List<byte> => ParaTypes.ByteList,
            short => ParaTypes.Short,
            List<short> => ParaTypes.ShortList,
            int => ParaTypes.Int,
            List<int> => ParaTypes.IntList,
            float => ParaTypes.Float,
            List<float> => ParaTypes.FloatList,
            double => ParaTypes.Double,
            List<double> => ParaTypes.DoubleList,
            string => ParaTypes.String,
            List<string> => ParaTypes.StringList,
            Point2d => ParaTypes.Point,
            Point2dList => ParaTypes.PointList,
            Point3d => ParaTypes.Point3d,
            Point3dList => ParaTypes.Point3dList,
            _ => ParaTypes.None
        };
    }
}
