namespace TianWeiToolsPro.Common.Events;


public class TEventArgs<T>
{
    public object Sender { get; set; }

    public string ParaName { get; set; }
    public T Value { get; set; }

    public MessageLevel Level { get; set; }
    public ushort Channel { get; set; }

    public TEventArgs(object sender, string paraName, T value)
    {
        Sender = sender;
        ParaName = paraName;
        Value = value;
    }

    public TEventArgs(object sender, string paraName, T value, MessageLevel level, ushort channel)
    {
        Sender = sender;
        ParaName = paraName;
        Value = value;
        Level = level;
        Channel = channel;
    }
}

