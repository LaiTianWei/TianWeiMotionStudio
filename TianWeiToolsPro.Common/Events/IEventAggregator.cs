namespace TianWeiToolsPro.Common.Events;

//
// 摘要:
//     Defines an interface to get instances of an event type.
public interface IEventAggregator
{
    //
    // 摘要:
    //     Gets an instance of an event type.
    //
    // 类型参数:
    //   TEventType:
    //     The type of event to get.
    //
    // 返回结果:
    //     An instance of an event object of type TEventType.
    TEventType GetEvent<TEventType>() where TEventType : EventBase, new();
}
