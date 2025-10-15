namespace TianWeiToolsPro.Common.Events;

//
// 摘要:
//     Defines a class that manages publication and subscription to events.
//
// 类型参数:
//   TPayload:
//     The type of message that will be passed to the subscribers.
public class PubSubEvent<TPayload> : EventBase
{
    //
    // 摘要:
    //     Subscribes a delegate to an event that will be published on the Prism.Events.ThreadOption.PublisherThread.
    //     Prism.Events.PubSubEvent`1 will maintain a System.WeakReference to the target
    //     of the supplied action delegate.
    //
    // 参数:
    //   action:
    //     The delegate that gets executed when the event is published.
    //
    // 返回结果:
    //     A Prism.Events.SubscriptionToken that uniquely identifies the added subscription.
    //
    // 言论：
    //     The PubSubEvent collection is thread-safe.
    public SubscriptionToken Subscribe(Action<TPayload> action)
    {
        return Subscribe(action, ThreadOption.PublisherThread);
    }

    //
    // 摘要:
    //     Subscribes a delegate to an event that will be published on the Prism.Events.ThreadOption.PublisherThread
    //
    // 参数:
    //   action:
    //     The delegate that gets executed when the event is raised.
    //
    //   filter:
    //     Filter to evaluate if the subscriber should receive the event.
    //
    // 返回结果:
    //     A Prism.Events.SubscriptionToken that uniquely identifies the added subscription.
    public virtual SubscriptionToken Subscribe(Action<TPayload> action, Predicate<TPayload> filter)
    {
        return Subscribe(action, ThreadOption.PublisherThread, keepSubscriberReferenceAlive: false, filter);
    }

    //
    // 摘要:
    //     Subscribes a delegate to an event. PubSubEvent will maintain a System.WeakReference
    //     to the Target of the supplied action delegate.
    //
    // 参数:
    //   action:
    //     The delegate that gets executed when the event is raised.
    //
    //   threadOption:
    //     Specifies on which thread to receive the delegate callback.
    //
    // 返回结果:
    //     A Prism.Events.SubscriptionToken that uniquely identifies the added subscription.
    //
    // 言论：
    //     The PubSubEvent collection is thread-safe.
    public SubscriptionToken Subscribe(Action<TPayload> action, ThreadOption threadOption)
    {
        return Subscribe(action, threadOption, keepSubscriberReferenceAlive: false);
    }

    //
    // 摘要:
    //     Subscribes a delegate to an event that will be published on the Prism.Events.ThreadOption.PublisherThread.
    //
    // 参数:
    //   action:
    //     The delegate that gets executed when the event is published.
    //
    //   keepSubscriberReferenceAlive:
    //     When true, the Prism.Events.PubSubEvent`1 keeps a reference to the subscriber
    //     so it does not get garbage collected.
    //
    // 返回结果:
    //     A Prism.Events.SubscriptionToken that uniquely identifies the added subscription.
    //
    // 言论：
    //     If keepSubscriberReferenceAlive is set to false, Prism.Events.PubSubEvent`1 will
    //     maintain a System.WeakReference to the Target of the supplied action delegate.
    //     If not using a WeakReference (keepSubscriberReferenceAlive is true), the user
    //     must explicitly call Unsubscribe for the event when disposing the subscriber
    //     in order to avoid memory leaks or unexpected behavior.
    //     The PubSubEvent collection is thread-safe.
    public SubscriptionToken Subscribe(Action<TPayload> action, bool keepSubscriberReferenceAlive)
    {
        return Subscribe(action, ThreadOption.PublisherThread, keepSubscriberReferenceAlive);
    }

    //
    // 摘要:
    //     Subscribes a delegate to an event.
    //
    // 参数:
    //   action:
    //     The delegate that gets executed when the event is published.
    //
    //   threadOption:
    //     Specifies on which thread to receive the delegate callback.
    //
    //   keepSubscriberReferenceAlive:
    //     When true, the Prism.Events.PubSubEvent`1 keeps a reference to the subscriber
    //     so it does not get garbage collected.
    //
    // 返回结果:
    //     A Prism.Events.SubscriptionToken that uniquely identifies the added subscription.
    //
    // 言论：
    //     If keepSubscriberReferenceAlive is set to false, Prism.Events.PubSubEvent`1 will
    //     maintain a System.WeakReference to the Target of the supplied action delegate.
    //     If not using a WeakReference (keepSubscriberReferenceAlive is true), the user
    //     must explicitly call Unsubscribe for the event when disposing the subscriber
    //     in order to avoid memory leaks or unexpected behavior.
    //     The PubSubEvent collection is thread-safe.
    public SubscriptionToken Subscribe(Action<TPayload> action, ThreadOption threadOption, bool keepSubscriberReferenceAlive)
    {
        return Subscribe(action, threadOption, keepSubscriberReferenceAlive, null);
    }

    //
    // 摘要:
    //     Subscribes a delegate to an event.
    //
    // 参数:
    //   action:
    //     The delegate that gets executed when the event is published.
    //
    //   threadOption:
    //     Specifies on which thread to receive the delegate callback.
    //
    //   keepSubscriberReferenceAlive:
    //     When true, the Prism.Events.PubSubEvent`1 keeps a reference to the subscriber
    //     so it does not get garbage collected.
    //
    //   filter:
    //     Filter to evaluate if the subscriber should receive the event.
    //
    // 返回结果:
    //     A Prism.Events.SubscriptionToken that uniquely identifies the added subscription.
    //
    // 言论：
    //     If keepSubscriberReferenceAlive is set to false, Prism.Events.PubSubEvent`1 will
    //     maintain a System.WeakReference to the Target of the supplied action delegate.
    //     If not using a WeakReference (keepSubscriberReferenceAlive is true), the user
    //     must explicitly call Unsubscribe for the event when disposing the subscriber
    //     in order to avoid memory leaks or unexpected behavior. The PubSubEvent collection
    //     is thread-safe.
    public virtual SubscriptionToken Subscribe(Action<TPayload> action, ThreadOption threadOption, bool keepSubscriberReferenceAlive, Predicate<TPayload> filter)
    {
        IDelegateReference actionReference = new DelegateReference(action, keepSubscriberReferenceAlive);
        IDelegateReference filterReference = ((filter == null) ? new DelegateReference((Predicate<TPayload>)((TPayload _003Cp0_003E) => true), keepReferenceAlive: true) : new DelegateReference(filter, keepSubscriberReferenceAlive));
        EventSubscription<TPayload> eventSubscription;
        switch (threadOption)
        {
            case ThreadOption.PublisherThread:
                eventSubscription = new EventSubscription<TPayload>(actionReference, filterReference);
                break;
            case ThreadOption.BackgroundThread:
                eventSubscription = new BackgroundEventSubscription<TPayload>(actionReference, filterReference);
                break;
            case ThreadOption.UIThread:
                if (base.SynchronizationContext == null)
                {
                    throw new InvalidOperationException("EventAggregatorNotConstructedOnUIThread");
                }

                eventSubscription = new DispatcherEventSubscription<TPayload>(actionReference, filterReference, base.SynchronizationContext);
                break;
            default:
                eventSubscription = new EventSubscription<TPayload>(actionReference, filterReference);
                break;
        }

        return InternalSubscribe(eventSubscription);
    }

    //
    // 摘要:
    //     Publishes the Prism.Events.PubSubEvent`1.
    //
    // 参数:
    //   payload:
    //     Message to pass to the subscribers.
    public virtual void Publish(TPayload payload)
    {
        InternalPublish(payload);
    }

    //
    // 摘要:
    //     Removes the first subscriber matching System.Action`1 from the subscribers' list.
    //
    // 参数:
    //   subscriber:
    //     The System.Action`1 used when subscribing to the event.
    public virtual void Unsubscribe(Action<TPayload> subscriber)
    {
        lock (base.Subscriptions)
        {
            IEventSubscription eventSubscription = base.Subscriptions.Cast<EventSubscription<TPayload>>().FirstOrDefault((EventSubscription<TPayload> evt) => evt.Action == subscriber);
            if (eventSubscription != null)
            {
                base.Subscriptions.Remove(eventSubscription);
            }
        }
    }

    //
    // 摘要:
    //     Returns true if there is a subscriber matching System.Action`1.
    //
    // 参数:
    //   subscriber:
    //     The System.Action`1 used when subscribing to the event.
    //
    // 返回结果:
    //     true if there is an System.Action`1 that matches; otherwise false.
    public virtual bool Contains(Action<TPayload> subscriber)
    {
        IEventSubscription eventSubscription;
        lock (base.Subscriptions)
        {
            eventSubscription = base.Subscriptions.Cast<EventSubscription<TPayload>>().FirstOrDefault((EventSubscription<TPayload> evt) => evt.Action == subscriber);
        }

        return eventSubscription != null;
    }
}
