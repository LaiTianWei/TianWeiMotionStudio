using System.IO;
using System.Text.Json;
using System.Xml.Serialization;

namespace TianWeiToolsPro.Common.Extensions;

public static class SerializerExtension
{
    #region BinaryFormatter  二进制

    /// <summary> 二进制模式深度复制对象（已改为System.Text.Json实现） </summary>
    public static T DeepCopyByBin<T>(this T source)
    {
        if (source == null)
        {
            return default;
        }
        var json = JsonSerializer.Serialize(source);
        return JsonSerializer.Deserialize<T>(json);
    }


    /// <summary>二进制序列化（已改为System.Text.Json实现） </summary>
    public static byte[] SerializeByBin<T>(this T obj)
    {
        if (obj == null)
        {
            return null;
        }
        return JsonSerializer.SerializeToUtf8Bytes(obj);
    }

    /// <summary> 二进制反序列化（已改为System.Text.Json实现）</summary>
    public static T DeserializeByBin<T>(this byte[] bytes)
    {
        if (bytes == null || bytes.Length == 0)
        {
            return default;
        }
        return JsonSerializer.Deserialize<T>(bytes);
    }

    #endregion

    #region XmlFormatter  Xml

    /// <summary> XmlSerializer模式深度复制对象 </summary>
    public static T DeepCopyByXml<T>(this T source)
    {
        using MemoryStream stream = new();
        XmlSerializer xml = new(typeof(T));
        xml.Serialize(stream, source);
        //将流的光标移至开头，防止反序列化对象不完整或者出错
        stream.Seek(0, SeekOrigin.Begin);
        var target = (T)xml.Deserialize(stream);
        stream.Close();
        return target;
    }

    /// <summary> XmlSerializer序列化 </summary>
    public static byte[] SerializeByXml<T>(this T obj)
    {
        using MemoryStream stream = new();
        new XmlSerializer(typeof(T)).Serialize(stream, obj);
        return stream.GetBuffer();
    }

    /// <summary> XmlSerializer反序列化</summary>
    public static T DeserializeByXml<T>(this byte[] bytes)
    {
        using MemoryStream stream = new(bytes);
        //将流的光标移至开头，防止反序列化对象不完整或者出错
        stream.Seek(0, SeekOrigin.Begin);
        return (T)new XmlSerializer(typeof(T)).Deserialize(stream);
    }

    #endregion
}
