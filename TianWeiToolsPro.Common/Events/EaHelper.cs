namespace TianWeiToolsPro.Common.Events;

public class EaHelper
{
    // 将类型从接口 IEventAggregator 改为具体类型 EventAggregator 以提高性能
    private static readonly EventAggregator eventAggregator = new();

    public static void Publish<T>(TEventArgs<T> args)
    {
        eventAggregator.GetEvent<PubSubEvent<TEventArgs<T>>>().Publish(args);
    }

    public static void Subscribe<T>(Action<TEventArgs<T>> action)
    {
        eventAggregator.GetEvent<PubSubEvent<TEventArgs<T>>>().Subscribe(action);
    }
}
