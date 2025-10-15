using System.Collections;
using System.Text;

namespace TianWeiToolsPro.Common.Extensions;

public static class ConvertExtension
{
    /// <summary>以blockSize个字节为单位进行操作，切换字节数据的大小端模式 </summary>
    public static byte[] SwitchBytes(this byte[] data, int blockSize = 2)
    {
        if (data == null || blockSize < 2 || data.Length < blockSize || data.Length % blockSize != 0)
        {
            return data;
        }
        var sourceSpan = data.AsSpan();
        byte[] result = new byte[data.Length];
        for (int i = 0; i < data.Length; i += blockSize)
        {
            Span<byte> temp = sourceSpan.Slice(i, blockSize);
            temp.Reverse();
            var targetSpan = result.AsSpan(i, blockSize);
            temp.CopyTo(targetSpan);
        }
        return result;
    }


    #region Hex to Bytes

    /// <summary>16进制字符串转成字节数组</summary>
    public static byte HexToByte(this string str)
    {
        str = str.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("0x", "");
        if (string.IsNullOrEmpty(str))
        {
            return 0;
        }

        if (!byte.TryParse(str, out byte result))
        {
            return 0;
        }

        return result;
    }

    /// <summary>字节数组转成16进制字符串</summary>
    public static string ByteToHex(this byte data)
    {
        return Convert.ToString(data, 16).PadLeft(2, '0').ToUpper();
    }



    /// <summary> 16进制字符串转成字节数组 </summary>
    public static byte[] HexToBytes(this string str, bool isReverse = false)
    {
        if (string.IsNullOrEmpty(str))
        {
            return null;
        }
        str = str.Replace(" ", "").Replace("\r", "").Replace("\n", "");
        if (string.IsNullOrEmpty(str))
        {
            return null;
        }
        try
        {
            byte[] bytes = new byte[str.Length / 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[i] = Convert.ToByte(str.Substring(2 * i, 2), 16);
            }

            if (isReverse)
            {
                bytes.AsSpan().Reverse();
            }
            return bytes;
        }
        catch (Exception ex)
        {
            LogExtension.LogFatal(ex);
            return null;
        }
    }

    /// <summary> 16进制字符串转成字节数组 </summary>
    public static byte[] StrToBytes(this string str, Encoding encoding = null)
    {
        if (string.IsNullOrEmpty(str))
        {
            return null;
        }
        str = str.Replace(" ", "").Replace("\r", "").Replace("\n", "");
        if (string.IsNullOrEmpty(str))
        {
            return null;
        }
        try
        {
            return encoding == null ? Encoding.UTF8.GetBytes(str) : encoding.GetBytes(str);
        }
        catch (Exception ex)
        {
            LogExtension.LogFatal(ex);
            return null;
        }
    }

    /// <summary> 字节数组转成16进制字符串</summary>
    public static string ToHex(this byte[] data, bool isWithSpace = false, string pre = null, bool isReverse = false)
    {
        if (data == null || data.Length < 1)
        {
            return null;
        }
        try
        {
            if (isReverse)
            {
                data.AsSpan().Reverse();
            }
            StringBuilder sb = new(data.Length * 2);
            if (isWithSpace)
            {
                foreach (byte b in data)
                {
                    sb.Append(Convert.ToString(b, 16).PadLeft(2, '0').PadLeft(3, ' '));
                }
            }
            else
            {
                foreach (byte b in data)
                {
                    sb.Append(Convert.ToString(b, 16).PadLeft(2, '0'));
                }
            }

            return $"{pre}{sb.ToString().ToUpper().Trim()}";
        }
        catch (Exception ex)
        {
            LogExtension.LogFatal(ex);
            return null;
        }
    }

    /// <summary> 字节数组转成16进制字符串</summary>
    public static string ToStr(this byte[] data, Encoding encoding = null)
    {
        if (data == null || data.Length < 1)
        {
            return null;
        }
        try
        {
            return encoding == null ? Encoding.UTF8.GetString(data) : encoding.GetString(data);
        }
        catch (Exception ex)
        {
            LogExtension.LogFatal(ex);
            return null;
        }
    }

    #endregion

    #region Int to Bytes

    /// <summary>将int32转为 [-低位在前,高位在后-] 的byte 4字节数组</summary>
    public static byte[] IntToBytes(this object value)
    {
        if (value == null || !int.TryParse(value.ToString(), out int temp))
        {
            return null;
        }
        return BitConverter.GetBytes(temp);
    }

    /// <summary>将int32转为 [-低位在前,高位在后-] 的byte 4字节数组</summary>
    public static byte[] IntToBytes(this int value)
    {
        return BitConverter.GetBytes(value);
    }


    /// <summary>将 [低位在前,高位在后] 的byte数组转化成int32整数 </summary>
    public static int ToInt(this byte[] bytes)
    {
        if (bytes == null || bytes.Length < 4)
        {
            return 0;
        }
        return BitConverter.ToInt32(bytes, 0);
    }

    /// <summary> 将 [-低位在前,高位在后-] 的byte数组转化成int32整数</summary>
    public static int ToInt(this byte[] bytes, int index)
    {
        if (bytes == null || bytes.Length < 4 || index < 0 || index + 4 > bytes.Length)
        {
            return 0;
        }
        byte[] result = new byte[4];
        Array.Copy(bytes, index, result, 0, 4);
        return BitConverter.ToInt32(result, 0);
    }

    #endregion

    #region Uint to Bytes

    /// <summary>/ 将Uint32转为 [-低位在前,高位在后-] 的byte 4字节数组</summary>
    public static byte[] UintToBytes(this object value)
    {
        if (value == null)
        {
            return null;
        }

        try
        {
            uint temp = Convert.ToUInt32(value);
            return BitConverter.GetBytes(temp);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>/ 将Uint32转为 [-低位在前,高位在后-] 的byte 4字节数组</summary>
    public static byte[] UintToBytes(this uint value)
    {
        return BitConverter.GetBytes(value);
    }

    /// <summary> 将 [-低位在前,高位在后-] 的byte数组转化成Uint32整数 </summary>
    public static uint ToUint(this byte[] bytes)
    {
        if (bytes == null || bytes.Length < 4)
        {
            return 0;
        }

        return BitConverter.ToUInt32(bytes, 0);
    }

    /// <summary> 将 [-低位在前,高位在后-] 的byte数组转化成Uint32整数</summary>
    public static uint ToUint(this byte[] bytes, int index)
    {
        if (bytes == null || index < 0 || index + 4 > bytes.Length)
        {
            return 0;
        }
        byte[] result = new byte[4];
        Array.Copy(bytes, index, result, 0, 4);
        return BitConverter.ToUInt32(result, 0);
    }

    #endregion

    #region Short to Bytes

    public static byte[] ShortToBytes(this object value)
    {
        if (value == null)
        {
            return null;
        }
        try
        {
            short temp = Convert.ToInt16(value);
            return BitConverter.GetBytes(temp);
        }
        catch
        {
            return null;
        }
    }

    /// <summary> 将int32转为 [-低位在前,高位在后-] 的byte数组 </summary>
    public static byte[] ShortToBytes(this short value)
    {
        return BitConverter.GetBytes(value);
    }

    /// <summary> 将 [-低位在前,高位在后-] 的byte数组转化成Short整数</summary>
    public static short ToShort(this byte[] bytes)
    {
        if (bytes == null || bytes.Length < 2)
        {
            return 0;
        }

        return BitConverter.ToInt16(bytes, 0);
    }

    /// <summary> 将 [-低位在前,高位在后-] 的byte数组转化成Short整数</summary>
    public static short ToShort(this byte[] bytes, int index)
    {
        if (bytes == null || bytes.Length < 2 || index < 0 || index + 2 > bytes.Length)
        {
            return 0;
        }
        byte[] result = new byte[2];
        Array.Copy(bytes, index, result, 0, 2);
        return BitConverter.ToInt16(result, 0);
    }

    #endregion

    #region Ushort to Bytes

    public static byte[] UshortToBytes(this object value)
    {
        if (value == null)
        {
            return null;
        }
        try
        {
            ushort temp = Convert.ToUInt16(value);
            return BitConverter.GetBytes(temp);
        }
        catch
        {
            return null;
        }
    }


    /// <summary>将ushort转为 [-低位在前,高位在后-] 的byte数组</summary>
    public static byte[] UshortToBytes(this ushort value, bool isReverse = false)
    {
        byte[] result = BitConverter.GetBytes(value);
        if (isReverse)
        {
            Array.Reverse(result);
        }
        return result;
    }

    /// <summary>将 [-低位在前,高位在后-] 的byte数组转化成ushort整数 </summary>
    public static ushort ToUshort(this byte[] bytes)
    {
        if (bytes == null || bytes.Length < 2)
        {
            return 0;
        }
        return BitConverter.ToUInt16(bytes, 0);
    }

    /// <summary> 将 [-低位在前,高位在后-] 的byte数组转化成ushort整数</summary>
    public static ushort ToUshort(this byte[] bytes, int index)
    {
        if (bytes == null || bytes.Length < 2 || index < 0 || index + 2 > bytes.Length)
        {
            return 0;
        }
        byte[] result = new byte[2];
        Array.Copy(bytes, index, result, 0, 2);
        return BitConverter.ToUInt16(result, 0);
    }

    #endregion

    #region Float to Bytes


    public static byte[] FloatToBytes(this object value)
    {
        if (value == null)
        {
            return null;
        }
        try
        {
            float temp = Convert.ToSingle(value);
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
        if (isReverse && bytes != null)
        {
            Array.Reverse(bytes);
        }
        return bytes == null ? 0 : BitConverter.ToSingle(bytes, 0);
    }

    public static float ToFloat(this byte[] bytes, int index)
    {
        if (bytes == null || bytes.Length < 4 || index < 0 || index + 4 > bytes.Length)
        {
            return 0;
        }
        byte[] result = new byte[4];
        Array.Copy(bytes, index, result, 0, 4);
        return BitConverter.ToSingle(result, 0);
    }

    #endregion

    #region Double to Bytes


    public static byte[] DoubleToBytes(this object value)
    {
        if (value == null)
        {
            return null;
        }
        try
        {
            double temp = Convert.ToDouble(value);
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
        return BitConverter.ToDouble(bytes, 0);
    }

    public static double ToDouble(this byte[] bytes, int index)
    {
        if (bytes == null || bytes.Length < 8 || index < 0 || index + 8 > bytes.Length)
        {
            return 0;
        }
        byte[] result = new byte[8];
        Array.Copy(bytes, index, result, 0, 8);
        return BitConverter.ToDouble(result, 0);
    }

    #endregion

    #region Long to Bytes

    public static byte[] LongToBytes(this object value)
    {
        if (value == null)
        {
            return null;
        }
        try
        {
            long temp = Convert.ToInt64(value);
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
        return bytes == null ? 0 : BitConverter.ToInt64(bytes, 0);
    }

    #endregion

    #region BitArray To Bytes

    public static byte[] ToBytes(this BitArray value)
    {
        if (value == null || value.Length == 0)
        {
            return null;
        }
        int conutBase = value.Length / 8;
        int mod = value.Length % 8 == 0 ? 0 : 1;
        byte[] result = new byte[conutBase + mod];
        value.CopyTo(result, 0);
        return result;
    }


    public static BitArray ToBitArray(this byte[] bytes)
    {
        if (bytes == null || bytes.Length == 0)
        {
            return null;
        }
        BitArray bitArray = new(bytes);
        return bitArray;
    }



    #endregion

    #region BitArray To Byte

    public static byte ToByte(this BitArray value)
    {
        if (value == null || value.Length == 0)
        {
            return 0;
        }
        int conutBase = value.Length / 8;
        int mod = value.Length % 8 == 0 ? 0 : 1;
        byte[] result = new byte[conutBase + mod];
        value.CopyTo(result, 0);
        return result[0];
    }

    public static BitArray ToBitArray(this byte data)
    {
        BitArray bitArray = new(new byte[] { data });
        return bitArray;
    }


    #endregion

    #region Bits To Bytes

    public static byte[] GetBits(this byte[] oriData, byte index, byte bitCount)
    {
        if (oriData == null || bitCount > (oriData.Length * 8))
        {
            return null;
        }
        var sourceArray = oriData.ToBitArray();
        BitArray targetArray = new(bitCount);
        for (byte i = 0; i < bitCount; i++)
        {
            targetArray[i] = sourceArray[index + i];
        }
        byte[] result = targetArray.ToBytes();
        return result;
    }


    public static byte[] SetBits(this byte[] oriData, byte index, byte bitCount, byte[] data)
    {
        if (oriData == null)
        {
            return null;
        }
        if (data == null || index + bitCount > (oriData.Length * 8) || bitCount > data.Length * 8)
        {
            return oriData;
        }
        var sourceArray = data.ToBitArray();
        var targetArray = oriData.ToBitArray();
        for (byte i = 0; i < bitCount; i++)
        {
            targetArray[index + i] = sourceArray[i];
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
        BitArray targetArray = new(bitCount);
        for (byte i = 0; i < bitCount; i++)
        {
            targetArray[i] = sourceArray[index + i];
        }
        byte result = targetArray.ToByte();
        return result;
    }


    public static byte SetBits(this byte oriData, byte index, byte bitCount, byte data)
    {
        if (bitCount == 0 || index + bitCount > 8)
        {
            return oriData;
        }
        var sourceArray = data.ToBitArray();
        var targetArray = oriData.ToBitArray();
        for (byte i = 0; i < bitCount; i++)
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
        byte data = source[byteIndex];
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

    /// <summary>
    /// 判断字节数组某个字节的某个位是否为高电平
    /// </summary>
    /// <param name="source">源数组</param>
    /// <param name="byteIndex">字节索引</param>
    /// <param name="bitIndex">位索引</param>
    /// <returns></returns>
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
        if (isHigh)
        {
            return data |= (byte)(1 << i);
        }
        return data &= (byte)~(1 << i);
    }

    /// <summary> 读取Bit某位状态</summary>
    public static bool BitHigh(this byte data, byte i)
    {
        return i <= 7 && (data & (1 << i)) != 0;
    }

    /// <summary>将数据标准化</summary>
    public static double DataStandardize(this string str, int roundNum = 3)
    {
        if (string.IsNullOrEmpty(str))
        {
            return 0;
        }
        try
        {
            str = str.Replace("\r", "").Replace("\n", "").Replace(" ", "");
            if (string.IsNullOrEmpty(str))
            {
                return 0;
            }
            double val;
            if (str.Contains('E'))
            {
                string[] strArr = str.Split('E');
                string baseStr = strArr[0];
                double baseVal = Convert.ToDouble(baseStr);
                string powerStr = strArr[1];
                double powerVal = Convert.ToInt32(powerStr);
                val = Math.Pow(10, powerVal) * baseVal;
            }
            else
            {
                val = Convert.ToDouble(str);
            }
            return Math.Round(val, roundNum);
        }
        catch (Exception)
        {
            return 0;
        }
    }
}
