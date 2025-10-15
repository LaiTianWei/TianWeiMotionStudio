using System.Runtime.Serialization.Formatters.Binary;
using System.Xml.Serialization;

namespace TianWeiToolsPro.Common.Extensions;

public static class SerializerExtension
{
    #region BinaryFormatter  二进制

    /// <summary> 二进制模式深度复制对象 </summary>
    public static T DeepCopyByBin<T>(this T source)
    {
        if (source == null)
        {
            return default;
        }
        T target = default;
        using (MemoryStream stream = new())
        {
            BinaryFormatter formatter = new();
            //序列化成流
            formatter.Serialize(stream, source);
            stream.Seek(0, SeekOrigin.Begin);
            //反序列化成对象
            target = (T)formatter.Deserialize(stream);
            stream.Close();
        }
        return target;
    }

    /// <summary>二进制序列化 </summary>
    public static byte[] SerializeByBin<T>(this T obj)
    {

        using MemoryStream stream = new();
        BinaryFormatter formatter = new();
        formatter.Serialize(stream, obj);
        byte[] byts = stream.GetBuffer();
        if (byts.IsAll(0))
        {
            return null;
        }
        return stream.GetBuffer();

    }

    /// <summary> 二进制反序列化</summary>
    public static T DeserializeByBin<T>(this byte[] bytes)
    {
        using MemoryStream stream = new(bytes.Length * 2);
        stream.Write(bytes, 0, bytes.Length);
        //将流的光标移至开头，防止反序列化对象不完整或者出错
        stream.Seek(0, SeekOrigin.Begin);
        return (T)new BinaryFormatter().Deserialize(stream);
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
