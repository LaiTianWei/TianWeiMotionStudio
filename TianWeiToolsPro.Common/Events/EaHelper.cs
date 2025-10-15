namespace TianWeiToolsPro.Common.Events;

public class EaHelper
{
    private static readonly IEventAggregator eventAggregator = new EventAggregator();

    public static void Publish<T>(TEventArgs<T> args)
    {
        eventAggregator.GetEvent<PubSubEvent<TEventArgs<T>>>().Publish(args);
    }

    public static void Subscribe<T>(Action<TEventArgs<T>> action)
    {
        eventAggregator.GetEvent<PubSubEvent<TEventArgs<T>>>().Subscribe(action);
    }
}
