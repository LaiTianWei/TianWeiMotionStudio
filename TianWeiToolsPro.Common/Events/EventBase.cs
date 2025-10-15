namespace TianWeiToolsPro.Common.Events;

//
// 摘要:
//     Defines a base class to publish and subscribe to events.
public abstract class EventBase
{
    private readonly List<IEventSubscription> subscriptions = [];

    //
    // 摘要:
    //     Allows the SynchronizationContext to be set by the EventAggregator for UI Thread
    //     Dispatching
    public SynchronizationContext SynchronizationContext { get; set; }

    //
    // 摘要:
    //     Gets the list of current subscriptions.
    //
    // 值:
    //     The current subscribers.
    protected ICollection<IEventSubscription> Subscriptions => subscriptions;

    //
    // 摘要:
    //     Adds the specified Prism.Events.IEventSubscription to the subscribers' collection.
    //
    // 参数:
    //   eventSubscription:
    //     The subscriber.
    //
    // 返回结果:
    //     The Prism.Events.SubscriptionToken that uniquely identifies every subscriber.
    //
    // 言论：
    //     Adds the subscription to the internal list and assigns it a new Prism.Events.SubscriptionToken.
    protected virtual SubscriptionToken InternalSubscribe(IEventSubscription eventSubscription)
    {
        if (eventSubscription == null)
        {
            throw new ArgumentNullException(nameof(eventSubscription));
        }

        eventSubscription.SubscriptionToken = new SubscriptionToken(Unsubscribe);
        lock (Subscriptions)
        {
            Subscriptions.Add(eventSubscription);
        }

        return eventSubscription.SubscriptionToken;
    }

    //
    // 摘要:
    //     Calls all the execution strategies exposed by the list of Prism.Events.IEventSubscription.
    //
    // 参数:
    //   arguments:
    //     The arguments that will be passed to the listeners.
    //
    // 言论：
    //     Before executing the strategies, this class will prune all the subscribers from
    //     the list that return a null System.Action`1 when calling the Prism.Events.IEventSubscription.GetExecutionStrategy
    //     method.
    protected virtual void InternalPublish(params object[] arguments)
    {
        foreach (Action<object[]> item in PruneAndReturnStrategies())
        {
            item(arguments);
        }
    }

    //
    // 摘要:
    //     Removes the subscriber matching the Prism.Events.SubscriptionToken.
    //
    // 参数:
    //   token:
    //     The Prism.Events.SubscriptionToken returned by Prism.Events.EventBase while subscribing
    //     to the event.
    public virtual void Unsubscribe(SubscriptionToken token)
    {
        lock (Subscriptions)
        {
            IEventSubscription eventSubscription = Subscriptions.FirstOrDefault((IEventSubscription evt) => evt.SubscriptionToken == token);
            if (eventSubscription != null)
            {
                Subscriptions.Remove(eventSubscription);
            }
        }
    }

    //
    // 摘要:
    //     Returns true if there is a subscriber matching Prism.Events.SubscriptionToken.
    //
    // 参数:
    //   token:
    //     The Prism.Events.SubscriptionToken returned by Prism.Events.EventBase while subscribing
    //     to the event.
    //
    // 返回结果:
    //     true if there is a Prism.Events.SubscriptionToken that matches; otherwise false.
    public virtual bool Contains(SubscriptionToken token)
    {
        lock (Subscriptions)
        {
            return Subscriptions.FirstOrDefault((IEventSubscription evt) => evt.SubscriptionToken == token) != null;
        }
    }

    private List<Action<object[]>> PruneAndReturnStrategies()
    {
        List<Action<object[]>> list = [];
        lock (Subscriptions)
        {
            for (int num = Subscriptions.Count - 1; num >= 0; num--)
            {
                Action<object[]> executionStrategy = subscriptions[num].GetExecutionStrategy();
                if (executionStrategy == null)
                {
                    subscriptions.RemoveAt(num);
                }
                else
                {
                    list.Add(executionStrategy);
                }
            }

            return list;
        }
    }

    //
    // 摘要:
    //     Forces the PubSubEvent to remove any subscriptions that no longer have an execution
    //     strategy.
    public void Prune()
    {
        lock (Subscriptions)
        {
            for (int num = Subscriptions.Count - 1; num >= 0; num--)
            {
                if (subscriptions[num].GetExecutionStrategy() == null)
                {
                    subscriptions.RemoveAt(num);
                }
            }
        }
    }
}
