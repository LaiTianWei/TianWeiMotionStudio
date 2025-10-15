namespace TianWeiToolsPro.Common.Events;

//
// 摘要:
//     Extends Prism.Events.EventSubscription`1 to invoke the Prism.Events.EventSubscription`1.Action
//     delegate in a specific System.Threading.SynchronizationContext.
//
// 类型参数:
//   TPayload:
//     The type to use for the generic System.Action`1 and System.Predicate`1 types.
public class DispatcherEventSubscription<TPayload> : EventSubscription<TPayload>
{
    private readonly SynchronizationContext syncContext;

    //
    // 摘要:
    //     Creates a new instance of Prism.Events.BackgroundEventSubscription`1.
    //
    // 参数:
    //   actionReference:
    //     A reference to a delegate of type System.Action`1.
    //
    //   filterReference:
    //     A reference to a delegate of type System.Predicate`1.
    //
    //   context:
    //     The synchronization context to use for UI thread dispatching.
    //
    // 异常:
    //   T:System.ArgumentNullException:
    //     When actionReference or filterReference are null.
    //
    //   T:System.ArgumentException:
    //     When the target of actionReference is not of type System.Action`1, or the target
    //     of filterReference is not of type System.Predicate`1.
    public DispatcherEventSubscription(IDelegateReference actionReference, IDelegateReference filterReference,
                                       SynchronizationContext context) : base(actionReference, filterReference)
    {
        syncContext = context;
    }

    //
    // 摘要:
    //     Invokes the specified System.Action`1 asynchronously in the specified System.Threading.SynchronizationContext.
    //
    // 参数:
    //   action:
    //     The action to execute.
    //
    //   argument:
    //     The payload to pass action while invoking it.
    public override void InvokeAction(Action<TPayload> action, TPayload argument)
    {
        syncContext.Post(delegate (object o)
        {
            action((TPayload)o);
        }, argument);
    }
}
