namespace TianWeiToolsPro.Common.Events;

//
// 摘要:
//     Subscription token returned from Prism.Events.EventBase on subscribe.
public class SubscriptionToken : IEquatable<SubscriptionToken>, IDisposable
{
    private readonly Guid id;

    private Action<SubscriptionToken> unsubscribeAction;

    //
    // 摘要:
    //     Initializes a new instance of Prism.Events.SubscriptionToken.
    public SubscriptionToken(Action<SubscriptionToken> unsubscribeAction)
    {
        this.unsubscribeAction = unsubscribeAction;
        id = Guid.NewGuid();
    }

    //
    // 摘要:
    //     Indicates whether the current object is equal to another object of the same type.
    //
    // 参数:
    //   other:
    //     An object to compare with this object.
    //
    // 返回结果:
    //     true if the current object is equal to the other parameter; otherwise, false.
    public bool Equals(SubscriptionToken other)
    {
        if (other == null)
        {
            return false;
        }

        return object.Equals(id, other.id);
    }

    //
    // 摘要:
    //     Determines whether the specified System.Object is equal to the current System.Object.
    //
    // 参数:
    //   obj:
    //     The System.Object to compare with the current System.Object.
    //
    // 返回结果:
    //     true if the specified System.Object is equal to the current System.Object; otherwise,
    //     false.
    //
    // 异常:
    //   T:System.NullReferenceException:
    //     The obj parameter is null.
    public override bool Equals(object obj)
    {
        if (this == obj)
        {
            return true;
        }

        return Equals(obj as SubscriptionToken);
    }

    //
    // 摘要:
    //     Serves as a hash function for a particular type.
    //
    // 返回结果:
    //     A hash code for the current System.Object.
    public override int GetHashCode()
    {
        return id.GetHashCode();
    }

    //
    // 摘要:
    //     Disposes the SubscriptionToken, removing the subscription from the corresponding
    //     Prism.Events.EventBase.
    public virtual void Dispose()
    {
        if (unsubscribeAction != null)
        {
            unsubscribeAction(this);
            unsubscribeAction = null;
        }

        GC.SuppressFinalize(this);
    }
}
