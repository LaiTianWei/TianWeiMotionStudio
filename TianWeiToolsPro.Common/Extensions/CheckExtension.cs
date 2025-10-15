using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Data.HashFunction;
using System.Data.HashFunction.CRC;


namespace TianWeiToolsPro.Common.Extensions;

public static class CheckExtension
{
    // -------- InRange 泛型化 --------

    /// <summary>判断 value 是否在 [min, max]（包含端点），适用于实现 IComparable 的同类型比较。</summary>
    public static bool InRange<T>(this T value, T min, T max) where T : IComparable<T>
    {
        if (min.CompareTo(max) > 0)
        {
            return false;
        }

        return value.CompareTo(min) >= 0 && value.CompareTo(max) <= 0;
    }

    /// <summary>判断数值 value 是否在 [min, max]（包含端点），以 double 作为边界。适配常见数值类型。</summary>
    public static bool InRange<T>(this T value, double min, double max)
        where T : struct, IConvertible
    {
        if (min > max)
        {
            return false;
        }
        // 与原实现一致，基于 double 比较
        double v = value.ToDouble(CultureInfo.InvariantCulture);
        return v >= min && v <= max;
    }

    // 为兼容旧调用（以 double 边界为参数），保留但内部转调泛型版本
    [Obsolete("请改用 InRange<T>(T value, T min, T max) 或 InRange<T>(T value, double min, double max)。")]
    public static bool InRange(this double value, double min, double max) => InRange<double>(value, min, max);

    [Obsolete("请改用 InRange<T>(T value, T min, T max) 或 InRange<T>(T value, double min, double max)。")]
    public static bool InRange(this float value, double min, double max) => InRange<float>(value, min, max);

    [Obsolete("请改用 InRange<T>(T value, T min, T max) 或 InRange<T>(T value, double min, double max)。")]
    public static bool InRange(this ushort value, double min, double max) => InRange<ushort>(value, min, max);

    [Obsolete("请改用 InRange<T>(T value, T min, T max) 或 InRange<T>(T value, double min, double max)。")]
    public static bool InRange(this short value, double min, double max) => InRange<short>(value, min, max);

    [Obsolete("请改用 InRange<T>(T value, T min, T max) 或 InRange<T>(T value, double min, double max)。")]
    public static bool InRange(this uint value, double min, double max) => InRange<uint>(value, min, max);

    [Obsolete("请改用 InRange<T>(T value, T min, T max) 或 InRange<T>(T value, double min, double max)。")]
    public static bool InRange(this int value, double min, double max) => InRange<int>(value, min, max);

    [Obsolete("请改用 InRange<T>(T value, T min, T max) 或 InRange<T>(T value, double min, double max)。")]
    public static bool InRange(this byte value, double min, double max) => InRange<byte>(value, min, max);

    /// <summary>判断两个数组是否元素相等（按顺序比较）。</summary>
    public static bool SequenceEqualTo<T>(this T[] arr1, T[] arr2)
    {
        // 计划（伪代码）:
        // - 若任一为 null => false
        // - 若引用相同 => true
        // - 若长度不同 => false
        // - 使用 EqualityComparer<T>.Default 循环逐元素比较，遇到不同立即返回 false
        // - 全部相同则返回 true
        if (arr1 == null || arr2 == null)
        {
            return false;
        }

        if (ReferenceEquals(arr1, arr2))
        {
            return true;
        }

        if (arr1.Length != arr2.Length)
        {
            return false;
        }

        var comparer = EqualityComparer<T>.Default;
        for (int i = 0; i < arr1.Length; i++)
        {
            if (!comparer.Equals(arr1[i], arr2[i]))
            {
                return false;
            }
        }
        return true;
    }

    /// <summary>判断字节数组是否相等（兼容旧名）。</summary>
    [Obsolete("请改用 SequenceEqualTo<T>(T[] arr1, T[] arr2)。")]
    public static bool Equals(this byte[] arr1, byte[] arr2) => SequenceEqualTo(arr1, arr2);


    /// <summary>判断数组是否全为某个元素值（空或 null 返回 false）。</summary>
    public static bool IsAll<T>(this T[] array, T value)
    {
        if (array == null || array.Length == 0)
        {
            return false;
        }

        var comparer = EqualityComparer<T>.Default;
        foreach (var x in array)
        {
            if (!comparer.Equals(x, value))
            {
                return false;
            }
        }
        return true;
    }

    /// <summary>判断字节数组是否全为某个字节（兼容旧签名）。</summary>
    public static bool IsAll(this byte[] bytes, byte b) => IsAll<byte>(bytes, b);

    /// <summary>复制数组片段，支持可选反转；非法入参返回 null。</summary>
    public static T[] Copy<T>(this T[] data, int index, int length, bool reverse = false)
    {
        // 参数检查,假如源数组为 null 或 空，或者 index、length 不合法，则返回 null
        if (data == null || data.Length < 1 || index < 0 || index >= data.Length || length < 0 || length > data.Length || index + length > data.Length)
        {
            return null;
        }

        var span = data.AsSpan(index, length);
        if (reverse)
        {
            // 反转的是副本，不改变原数组顺序
            T[] tmp = span.ToArray();
            Array.Reverse(tmp);
            return tmp;
        }
        return span.ToArray();
    }

    /// <summary>字节数组片段复制（兼容旧签名）。</summary>
    public static byte[] Copy(this byte[] data, int index, int length, bool Reverse = false)
        => Copy<byte>(data, index, length, Reverse);


    // -------- 校验/CRC（保留 byte[] 专用）--------
    public static byte GetCheckSum(this byte[] bytes)
    {
        if (bytes == null || bytes.Length == 0)
        {
            return 0;
        }
        byte sum = 0;
        foreach (byte b in bytes)
        {
            unchecked { sum += b; }
        }
        return (byte)~sum;
    }


    /// <summary> 获取字节数组的Crc8校验值</summary>
    public static byte GetCrc8(this byte[] data, int length)
    {
        if (data == null || data.Length == 0 || length > data.Length || length <= 0)
        {
            return 0;
        }
        byte[] bytes = new byte[length];
        Array.Copy(data, 0, bytes, 0, length);
        byte[] crc = GetCrc(bytes, 8, 0x00, 0x07, 0x00);
        return crc[0];
    }


    /// <summary> 获取字节数组的Crc8校验值</summary>
    public static byte GetCrc8(this byte[] data)
    {
        return GetCrc8(data, data.Length);
    }


    /// <summary> 获取字节数组的Crc16_Modbus校验值</summary>
    public static byte[] GetCrc16_Modbus(this byte[] data, int length)
    {
        if (data == null || data.Length == 0 || length > data.Length || length <= 0)
        {
            return new byte[2];
        }
        byte[] bytes = new byte[length];
        Array.Copy(data, 0, bytes, 0, length);
        byte[] crc16 = GetCrc(bytes, 16, 0xFFFF, 0x8005, 0x0000, true, true);
        return crc16;
    }


    /// <summary> 获取字节数组的Crc16_Modbus校验值</summary>
    public static byte[] GetCrc16_Modbus(this byte[] data)
    {
        return GetCrc16_Modbus(data, data.Length);
    }

    /// <summary> 获取字节数组的Crc16_Xmodem校验值</summary>
    public static byte[] GetCrc16_Xmodem(this byte[] data, int length)
    {
        if (data == null || data.Length == 0 || length > data.Length || length <= 0)
        {
            return new byte[2];
        }
        byte[] bytes = new byte[length];
        Array.Copy(data, 0, bytes, 0, length);
        byte[] crc16 = GetCrc(bytes, 16, 0x0000, 0x1021, 0x0000);
        return crc16;
    }

    /// <summary> 获取字节数组的Crc16_Xmodem校验值</summary>
    public static byte[] GetCrc16_Xmodem(this byte[] data)
    {
        return GetCrc16_Xmodem(data, data.Length);
    }

    /// <summary> 获取字节数组的CRC32校验值</summary>
    public static byte[] GetCrc32(this byte[] data, int length)
    {
        if (data == null || data.Length == 0 || length > data.Length || length <= 0)
        {
            return new byte[4];
        }
        byte[] bytes = new byte[length];
        Array.Copy(data, 0, bytes, 0, length);
        byte[] crc32 = GetCrc(bytes, 32, 0xFFFFFFFF, 0x04C11DB7, 0xFFFFFFFF, true, true);
        return crc32;
    }

    /// <summary> 获取字节数组的CRC32校验值</summary>
    public static byte[] GetCrc32(this byte[] data)
    {
        return GetCrc32(data, data.Length);
    }

    public static byte[] GetCrc(byte[] data, byte bitCount, ulong initValue, ulong polynomial, ulong xorOut, bool isReflectIn = false, bool isReflectOut = false)
    {
        CRCConfig config = new()
        {
            HashSizeInBits = bitCount,
            InitialValue = initValue,
            Polynomial = polynomial,
            XOrOut = xorOut,
            ReflectIn = isReflectIn,
            ReflectOut = isReflectOut,
        };
        ICRC crc = CRCFactory.Instance.Create(config);
        IHashValue hashValue = crc.ComputeHash(data);
        return hashValue.Hash;
    }
}
