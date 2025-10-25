using PropertyChanged;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace iPEBGMotionStudio.ViewModels;

[AddINotifyPropertyChangedInterface]
public class ValueViewModel
{
    private object innerValue;
    public object Value
    {
        get => innerValue;
        set
        {
            innerValue = value;
            ParaType = InferParaTypeFromValue(value);
        }
    }

    /// <summary>
    /// 根据当前值的类型自动推断的参数类型。
    /// </summary>
    public ParaTypes ParaType { get; private set; }

    public ValueViewModel(object initialValue)
    {
        Value = initialValue;
    }

    // 隐式转换运算符
    public static implicit operator ValueViewModel(bool value) => new(value);
    public static implicit operator ValueViewModel(List<bool> value) => new(value);
    public static implicit operator ValueViewModel(byte value) => new(value);
    public static implicit operator ValueViewModel(List<byte> value) => new(value);
    public static implicit operator ValueViewModel(short value) => new(value);
    public static implicit operator ValueViewModel(List<short> value) => new(value);
    public static implicit operator ValueViewModel(int value) => new(value);
    public static implicit operator ValueViewModel(List<int> value) => new(value);
    public static implicit operator ValueViewModel(float value) => new(value);
    public static implicit operator ValueViewModel(List<float> value) => new(value);
    public static implicit operator ValueViewModel(double value) => new(value);
    public static implicit operator ValueViewModel(List<double> value) => new(value);
    public static implicit operator ValueViewModel(string value) => new(value);
    public static implicit operator ValueViewModel(List<string> value) => new(value);
    public static implicit operator ValueViewModel(Point2d value) => new(value);
    public static implicit operator ValueViewModel(Point2dList value) => new(value);
    public static implicit operator ValueViewModel(Point3d value) => new(value);
    public static implicit operator ValueViewModel(Point3dList value) => new(value);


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