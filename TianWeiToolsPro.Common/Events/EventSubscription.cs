using System.Globalization;

namespace TianWeiToolsPro.Common.Events;

//
// 摘要:
//     Provides a way to retrieve a System.Delegate to execute an action depending on
//     the value of a second filter predicate that returns true if the action should
//     execute.
//
// 类型参数:
//   TPayload:
//     The type to use for the generic System.Action`1 and System.Predicate`1 types.
public class EventSubscription<TPayload> : IEventSubscription
{
    private readonly IDelegateReference actionReference;

    private readonly IDelegateReference filterReference;

    //
    // 摘要:
    //     Gets the target System.Action`1 that is referenced by the Prism.Events.IDelegateReference.
    //
    // 值:
    //     An System.Action`1 or null if the referenced target is not alive.
    public Action<TPayload> Action => (Action<TPayload>)actionReference.Target;

    //
    // 摘要:
    //     Gets the target System.Predicate`1 that is referenced by the Prism.Events.IDelegateReference.
    //
    // 值:
    //     An System.Predicate`1 or null if the referenced target is not alive.
    public Predicate<TPayload> Filter => (Predicate<TPayload>)filterReference.Target;

    //
    // 摘要:
    //     Gets or sets a Prism.Events.EventSubscription`1.SubscriptionToken that identifies
    //     this Prism.Events.IEventSubscription.
    //
    // 值:
    //     A token that identifies this Prism.Events.IEventSubscription.
    public SubscriptionToken SubscriptionToken { get; set; }

    //
    // 摘要:
    //     Creates a new instance of Prism.Events.EventSubscription`1.
    //
    // 参数:
    //   actionReference:
    //     A reference to a delegate of type System.Action`1.
    //
    //   filterReference:
    //     A reference to a delegate of type System.Predicate`1.
    //
    // 异常:
    //   T:System.ArgumentNullException:
    //     When actionReference or filterReference are null.
    //
    //   T:System.ArgumentException:
    //     When the target of actionReference is not of type System.Action`1, or the target
    //     of filterReference is not of type System.Predicate`1.
    public EventSubscription(IDelegateReference actionReference, IDelegateReference filterReference)
    {
        if (actionReference == null)
        {
            throw new ArgumentNullException(nameof(actionReference));
        }

        if (actionReference.Target is not Action<TPayload>)
        {
            throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, typeof(Action<TPayload>).FullName), nameof(actionReference));
        }

        if (filterReference == null)
        {
            throw new ArgumentNullException(nameof(filterReference));
        }

        if (filterReference.Target is not Predicate<TPayload>)
        {
            throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, typeof(Predicate<TPayload>).FullName), nameof(filterReference));
        }

        this.actionReference = actionReference;
        this.filterReference = filterReference;
    }

    //
    // 摘要:
    //     Gets the execution strategy to publish this event.
    //
    // 返回结果:
    //     An System.Action`1 with the execution strategy, or null if the Prism.Events.IEventSubscription
    //     is no longer valid.
    //
    // 言论：
    //     If Prism.Events.EventSubscription`1.Action or Prism.Events.EventSubscription`1.Filter
    //     are no longer valid because they were garbage collected, this method will return
    //     null. Otherwise it will return a delegate that evaluates the Prism.Events.EventSubscription`1.Filter
    //     and if it returns true will then call Prism.Events.EventSubscription`1.InvokeAction(System.Action{`0},`0).
    //     The returned delegate holds hard references to the Prism.Events.EventSubscription`1.Action
    //     and Prism.Events.EventSubscription`1.Filter target delegates. As long as the
    //     returned delegate is not garbage collected, the Prism.Events.EventSubscription`1.Action
    //     and Prism.Events.EventSubscription`1.Filter references delegates won't get collected
    //     either.
    public virtual Action<object[]> GetExecutionStrategy()
    {
        Action<TPayload> action = Action;
        Predicate<TPayload> filter = Filter;
        if (action != null && filter != null)
        {
            return delegate (object[] arguments)
            {
                TPayload val = default;
                if (arguments != null && arguments.Length != 0 && arguments[0] != null)
                {
                    val = (TPayload)arguments[0];
                }

                if (filter(val))
                {
                    InvokeAction(action, val);
                }
            };
        }

        return null;
    }

    //
    // 摘要:
    //     Invokes the specified System.Action`1 synchronously when not overridden.
    //
    // 参数:
    //   action:
    //     The action to execute.
    //
    //   argument:
    //     The payload to pass action while invoking it.
    //
    // 异常:
    //   T:System.ArgumentNullException:
    //     An System.ArgumentNullException is thrown if action is null.
    public virtual void InvokeAction(Action<TPayload> action, TPayload argument)
    {
        if (action == null)
        {
            throw new ArgumentNullException(nameof(action));
        }

        action(argument);
    }
}
