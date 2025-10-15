using System.Collections;
using System.Globalization;
using System.Text;

namespace TianWeiToolsPro.Common.Extensions;

public static class ConvertExtension
{
    /// <summary>以blockSize个字节为单位进行操作，切换字节数据的大小端模式</summary>
    public static byte[] SwitchBytes(this byte[] data, int blockSize = 2)
    {
        if (data == null || blockSize < 2 || data.Length < blockSize || data.Length % blockSize != 0)
        {
            return data;
        }

        var result = new byte[data.Length];
        for (int i = 0; i < data.Length; i += blockSize)
        {
            // 逐块逆序拷贝，避免 Span 依赖
            for (int j = 0; j < blockSize; j++)
            {
                result[i + j] = data[i + (blockSize - 1 - j)];
            }
        }
        return result;
    }


    #region Hex to Bytes

    /// <summary>16进制字符串转成单字节（支持"0x"/"0X"、空白）</summary>
    public static byte HexToByte(this string str)
    {
        if (string.IsNullOrWhiteSpace(str))
        {
            return 0;
        }

        // 归一化：去空白、去0x前缀
        var s = str.Replace(" ", "")
                   .Replace("\r", "")
                   .Replace("\n", "")
                   .Replace("0x", "")
                   .Replace("0X", "");

        if (s.Length == 0 || s.Length > 2)
        {
            return 0;
        }

        return byte.TryParse(s, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var result)
            ? result
            : (byte)0;
    }

    /// <summary>字节转16进制字符串（大写）</summary>
    public static string ByteToHex(this byte data)
    {
        return data.ToString("X2", CultureInfo.InvariantCulture);
    }

    // 替换 HexToBytes 方法中的 Substring 为基于 Span 的实现
    public static byte[] HexToBytes(this string str, bool isReverse = false)
    {
        if (string.IsNullOrWhiteSpace(str))
        {
            return null;
        }

        var s = str.Replace(" ", "")
                   .Replace("\r", "")
                   .Replace("\n", "")
                   .Replace("0x", "")
                   .Replace("0X", "");

        if (s.Length == 0 || (s.Length % 2 != 0))
        {
            return null;
        }

        try
        {
            var bytes = new byte[s.Length / 2];
            var span = s.AsSpan();
            string temp;
            for (int i = 0; i < bytes.Length; i++)
            {
                // 修复：将 span.Slice(i * 2, 2) 转为 string
                temp = span.Slice(i * 2, 2).ToString();
                bytes[i] = byte.Parse(temp, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
            }

            if (isReverse)
            {
                Array.Reverse(bytes);
            }
            return bytes;
        }
        catch (Exception ex)
        {
            LogExtension.LogFatal(ex);
            return null;
        }
    }

    /// <summary>普通字符串转字节数组（默认UTF8）</summary>
    public static byte[] StrToBytes(this string str, Encoding encoding = null)
    {
        if (string.IsNullOrEmpty(str))
        {
            return null;
        }

        // 若业务场景确实需要去空白/换行，可保留；否则建议直接 GetBytes
        var s = str.Replace(" ", "").Replace("\r", "").Replace("\n", "");
        if (s.Length == 0)
        {
            return null;
        }

        try
        {
            return (encoding ?? Encoding.UTF8).GetBytes(s);
        }
        catch (Exception ex)
        {
            LogExtension.LogFatal(ex);
            return null;
        }
    }

    /// <summary>字节数组转16进制字符串</summary>
    public static string ToHex(this byte[] data, bool isWithSpace = false, string pre = null, bool isReverse = false)
    {
        if (data == null || data.Length < 1)
        {
            return null;
        }

        try
        {
            var sb = new StringBuilder(isWithSpace ? data.Length * 3 : data.Length * 2);
            if (isReverse)
            {
                for (int i = data.Length - 1; i >= 0; i--)
                {
                    if (isWithSpace && sb.Length > 0) sb.Append(' ');
                    sb.Append(data[i].ToString("X2", CultureInfo.InvariantCulture));
                }
            }
            else
            {
                for (int i = 0; i < data.Length; i++)
                {
                    if (isWithSpace && i > 0) sb.Append(' ');
                    sb.Append(data[i].ToString("X2", CultureInfo.InvariantCulture));
                }
            }

            return (pre ?? string.Empty) + sb.ToString();
        }
        catch (Exception ex)
        {
            LogExtension.LogFatal(ex);
            return null;
        }
    }

    /// <summary>字节数组转字符串（默认UTF8）</summary>
    public static string ToStr(this byte[] data, Encoding encoding = null)
    {
        if (data == null || data.Length < 1)
        {
            return null;
        }
        try
        {
            return (encoding ?? Encoding.UTF8).GetString(data);
        }
        catch (Exception ex)
        {
            LogExtension.LogFatal(ex);
            return null;
        }
    }

    #endregion

    #region Int to Bytes

    /// <summary>将int32转为 [低位在前, 高位在后] 的byte 4字节数组</summary>
    public static byte[] IntToBytes(this object value)
    {
        if (value == null || !int.TryParse(value.ToString(), out var temp))
        {
            return null;
        }
        return BitConverter.GetBytes(temp);
    }

    /// <summary>将int32转为 [低位在前, 高位在后] 的byte 4字节数组</summary>
    public static byte[] IntToBytes(this int value)
    {
        return BitConverter.GetBytes(value);
    }

    /// <summary>将 [低位在前, 高位在后] 的byte数组转化成int32整数</summary>
    public static int ToInt(this byte[] bytes)
    {
        if (bytes == null || bytes.Length < 4)
        {
            return 0;
        }
        return BitConverter.ToInt32(bytes, 0);
    }

    /// <summary>将 [低位在前, 高位在后] 的byte数组转化成int32整数</summary>
    public static int ToInt(this byte[] bytes, int index)
    {
        if (bytes == null || index < 0 || index + 4 > bytes.Length)
        {
            return 0;
        }
        return BitConverter.ToInt32(bytes, index);
    }

    #endregion

    #region Uint to Bytes

    /// <summary>将Uint32转为 [低位在前, 高位在后] 的byte 4字节数组</summary>
    public static byte[] UintToBytes(this object value)
    {
        if (value == null) return null;

        try
        {
            var temp = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
            return BitConverter.GetBytes(temp);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>将Uint32转为 [低位在前, 高位在后] 的byte 4字节数组</summary>
    public static byte[] UintToBytes(this uint value)
    {
        return BitConverter.GetBytes(value);
    }

    /// <summary>将 [低位在前, 高位在后] 的byte数组转化成Uint32整数</summary>
    public static uint ToUint(this byte[] bytes)
    {
        if (bytes == null || bytes.Length < 4)
        {
            return 0;
        }
        return BitConverter.ToUInt32(bytes, 0);
    }

    /// <summary>将 [低位在前, 高位在后] 的byte数组转化成Uint32整数</summary>
    public static uint ToUint(this byte[] bytes, int index)
    {
        if (bytes == null || index < 0 || index + 4 > bytes.Length)
        {
            return 0;
        }
        return BitConverter.ToUInt32(bytes, index);
    }

    #endregion

    #region Short to Bytes

    public static byte[] ShortToBytes(this object value)
    {
        if (value == null) return null;
        try
        {
            var temp = Convert.ToInt16(value, CultureInfo.InvariantCulture);
            return BitConverter.GetBytes(temp);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>将short转为 [低位在前, 高位在后] 的byte数组</summary>
    public static byte[] ShortToBytes(this short value)
    {
        return BitConverter.GetBytes(value);
    }

    /// <summary>将 [低位在前, 高位在后] 的byte数组转化成short整数</summary>
    public static short ToShort(this byte[] bytes)
    {
        if (bytes == null || bytes.Length < 2)
        {
            return 0;
        }
        return BitConverter.ToInt16(bytes, 0);
    }

    /// <summary>将 [低位在前, 高位在后] 的byte数组转化成short整数</summary>
    public static short ToShort(this byte[] bytes, int index)
    {
        if (bytes == null || index < 0 || index + 2 > bytes.Length)
        {
            return 0;
        }
        return BitConverter.ToInt16(bytes, index);
    }

    #endregion

    #region Ushort to Bytes

    public static byte[] UshortToBytes(this object value)
    {
        if (value == null) return null;
        try
        {
            var temp = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
            return BitConverter.GetBytes(temp);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>将ushort转为 [低位在前, 高位在后] 的byte数组</summary>
    public static byte[] UshortToBytes(this ushort value, bool isReverse = false)
    {
        var result = BitConverter.GetBytes(value);
        if (isReverse)
        {
            Array.Reverse(result);
        }
        return result;
    }

    /// <summary>将 [低位在前, 高位在后] 的byte数组转化成ushort整数</summary>
    public static ushort ToUshort(this byte[] bytes)
    {
        if (bytes == null || bytes.Length < 2)
        {
            return 0;
        }
        return BitConverter.ToUInt16(bytes, 0);
    }

    /// <summary>将 [低位在前, 高位在后] 的byte数组转化成ushort整数</summary>
    public static ushort ToUshort(this byte[] bytes, int index)
    {
        if (bytes == null || index < 0 || index + 2 > bytes.Length)
        {
            return 0;
        }
        return BitConverter.ToUInt16(bytes, index);
    }

    #endregion

    #region Float to Bytes

    public static byte[] FloatToBytes(this object value)
    {
        if (value == null) return null;
        try
        {
            var temp = Convert.ToSingle(value, CultureInfo.InvariantCulture);
            return BitConverter.GetBytes(temp);
        }
        catch
        {
            return null;
        }
    }

    public static byte[] FloatToBytes(this float value)
    {
        return BitConverter.GetBytes(value);
    }

    public static float ToFloat(this byte[] bytes, bool isReverse = false)
    {
        if (bytes == null || bytes.Length < 4)
        {
            return 0;
        }

        if (!isReverse)
        {
            return BitConverter.ToSingle(bytes, 0);
        }

        // 避免修改输入数组
        var tmp = new byte[4];
        Array.Copy(bytes, 0, tmp, 0, 4);
        Array.Reverse(tmp);
        return BitConverter.ToSingle(tmp, 0);
    }

    public static float ToFloat(this byte[] bytes, int index)
    {
        if (bytes == null || index < 0 || index + 4 > bytes.Length)
        {
            return 0;
        }
        return BitConverter.ToSingle(bytes, index);
    }

    #endregion

    #region Double to Bytes

    public static byte[] DoubleToBytes(this object value)
    {
        if (value == null) return null;
        try
        {
            var temp = Convert.ToDouble(value, CultureInfo.InvariantCulture);
            return BitConverter.GetBytes(temp);
        }
        catch
        {
            return null;
        }
    }

    public static byte[] DoubleToBytes(this double value)
    {
        return BitConverter.GetBytes(value);
    }

    public static double ToDouble(this byte[] bytes)
    {
        if (bytes == null || bytes.Length < 8)
        {
            return 0;
        }
        return BitConverter.ToDouble(bytes, 0);
    }

    public static double ToDouble(this byte[] bytes, int index)
    {
        if (bytes == null || index < 0 || index + 8 > bytes.Length)
        {
            return 0;
        }
        return BitConverter.ToDouble(bytes, index);
    }

    #endregion

    #region Long to Bytes

    public static byte[] LongToBytes(this object value)
    {
        if (value == null) return null;
        try
        {
            var temp = Convert.ToInt64(value, CultureInfo.InvariantCulture);
            return BitConverter.GetBytes(temp);
        }
        catch
        {
            return null;
        }
    }

    public static byte[] LongToBytes(this long value)
    {
        return BitConverter.GetBytes(value);
    }

    public static long ToLong(this byte[] bytes)
    {
        if (bytes == null || bytes.Length < 8)
        {
            return 0;
        }
        return BitConverter.ToInt64(bytes, 0);
    }

    #endregion

    #region BitArray To Bytes

    public static byte[] ToBytes(this BitArray value)
    {
        if (value == null || value.Length == 0)
        {
            return null;
        }
        int count = (value.Length + 7) / 8;
        var result = new byte[count];
        value.CopyTo(result, 0);
        return result;
    }

    public static BitArray ToBitArray(this byte[] bytes)
    {
        if (bytes == null || bytes.Length == 0)
        {
            return null;
        }
        return new BitArray(bytes);
    }

    #endregion

    #region BitArray To Byte

    public static byte ToByte(this BitArray value)
    {
        if (value == null || value.Length == 0)
        {
            return 0;
        }
        int count = (value.Length + 7) / 8;
        var result = new byte[count];
        value.CopyTo(result, 0);
        return result[0];
    }

    public static BitArray ToBitArray(this byte data)
    {
        return new BitArray([data]);
    }

    #endregion

    #region Bits To Bytes

    public static byte[] GetBits(this byte[] oriData, byte index, byte bitCount)
    {
        if (oriData == null || bitCount == 0)
        {
            return null;
        }

        int totalBits = oriData.Length * 8;
        int start = index;
        int end = start + bitCount;

        if (start < 0 || end > totalBits)
        {
            return null;
        }

        var sourceArray = oriData.ToBitArray();
        var targetArray = new BitArray(bitCount);
        for (int i = 0; i < bitCount; i++)
        {
            targetArray[i] = sourceArray[start + i];
        }
        return targetArray.ToBytes();
    }

    public static byte[] SetBits(this byte[] oriData, byte index, byte bitCount, byte[] data)
    {
        if (oriData == null)
        {
            return null;
        }
        if (bitCount == 0 || data == null)
        {
            return oriData;
        }

        int totalBits = oriData.Length * 8;
        int start = index;
        int end = start + bitCount;

        if (start < 0 || end > totalBits || bitCount > data.Length * 8)
        {
            return oriData;
        }

        var sourceArray = data.ToBitArray();
        var targetArray = oriData.ToBitArray();
        for (int i = 0; i < bitCount; i++)
        {
            targetArray[start + i] = sourceArray[i];
        }
        return targetArray.ToBytes();
    }

    #endregion

    #region Bits To Byte

    public static byte GetBits(this byte oriData, byte index, byte bitCount)
    {
        if (bitCount == 0 || index + bitCount > 8)
        {
            return 0;
        }
        var sourceArray = oriData.ToBitArray();
        var targetArray = new BitArray(bitCount);
        for (int i = 0; i < bitCount; i++)
        {
            targetArray[i] = sourceArray[index + i];
        }
        return targetArray.ToByte();
    }

    public static byte SetBits(this byte oriData, byte index, byte bitCount, byte data)
    {
        if (bitCount == 0 || index + bitCount > 8)
        {
            return oriData;
        }
        var sourceArray = data.ToBitArray();
        var targetArray = oriData.ToBitArray();
        for (int i = 0; i < bitCount; i++)
        {
            targetArray[index + i] = sourceArray[i];
        }
        return targetArray.ToByte();
    }

    #endregion

    /// <summary>设置Bit高或低</summary>
    public static void SetBitHigh(this byte[] source, byte byteIndex, byte bitIndex, bool isHigh = true)
    {
        if (source == null || source.Length <= byteIndex || bitIndex > 7)
        {
            return;
        }
        var data = source[byteIndex];
        if (isHigh)
        {
            data |= (byte)(1 << bitIndex);
        }
        else
        {
            data &= (byte)~(1 << bitIndex);
        }
        source[byteIndex] = data;
    }

    /// <summary>判断字节数组某个字节的某个位是否为高电平</summary>
    public static bool BitHigh(this byte[] source, byte byteIndex, byte bitIndex)
    {
        if (source == null || source.Length <= byteIndex || bitIndex > 7)
        {
            return false;
        }
        return (source[byteIndex] & (1 << bitIndex)) != 0;
    }

    /// <summary>设置Bit高或低</summary>
    public static byte SetBitHigh(this byte data, byte i, bool isHigh = true)
    {
        if (i > 7)
        {
            return data;
        }
        return isHigh ? (byte)(data | (1 << i)) : (byte)(data & ~(1 << i));
    }

    /// <summary>读取Bit某位状态</summary>
    public static bool BitHigh(this byte data, byte i)
    {
        return i <= 7 && (data & (1 << i)) != 0;
    }

    /// <summary>将数据标准化（支持科学计数法，使用不变文化）</summary>
    public static double DataStandardize(this string str, int roundNum = 3)
    {
        if (string.IsNullOrWhiteSpace(str))
        {
            return 0;
        }

        try
        {
            var s = str.Replace("\r", "").Replace("\n", "").Trim();
            if (s.Length == 0) return 0;

            if (double.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var val))
            {
                return Math.Round(val, roundNum);
            }
            return 0;
        }
        catch (Exception)
        {
            return 0;
        }
    }
}
