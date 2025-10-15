namespace TianWeiToolsPro.Common.Events;

//
// 摘要:
//     Defines a contract for an event subscription to be used by Prism.Events.EventBase.
public interface IEventSubscription
{
    //
    // 摘要:
    //     Gets or sets a Prism.Events.IEventSubscription.SubscriptionToken that identifies
    //     this Prism.Events.IEventSubscription.
    //
    // 值:
    //     A token that identifies this Prism.Events.IEventSubscription.
    SubscriptionToken SubscriptionToken { get; set; }

    //
    // 摘要:
    //     Gets the execution strategy to publish this event.
    //
    // 返回结果:
    //     An System.Action`1 with the execution strategy, or null if the Prism.Events.IEventSubscription
    //     is no longer valid.
    Action<object[]> GetExecutionStrategy();
}
