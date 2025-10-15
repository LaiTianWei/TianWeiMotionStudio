using System.Reflection;

namespace TianWeiToolsPro.Common.Events;

//
// 摘要:
//     Represents a reference to a System.Delegate that may contain a System.WeakReference
//     to the target. This class is used internally by the Prism Library.
public class DelegateReference : IDelegateReference
{
    private readonly Delegate dlg;

    private readonly WeakReference weakReference;

    private readonly MethodInfo method;

    private readonly Type delegateType;

    //
    // 摘要:
    //     Gets the System.Delegate (the target) referenced by the current Prism.Events.DelegateReference
    //     object.
    //
    // 值:
    //     null if the object referenced by the current Prism.Events.DelegateReference object
    //     has been garbage collected; otherwise, a reference to the System.Delegate referenced
    //     by the current Prism.Events.DelegateReference object.
    public Delegate Target
    {
        get
        {
            if (dlg is not null)
            {
                return dlg;
            }

            return TryGetDelegate();
        }
    }

    //
    // 摘要:
    //     Initializes a new instance of Prism.Events.DelegateReference.
    //
    // 参数:
    //   delegate:
    //     The original System.Delegate to create a reference for.
    //
    //   keepReferenceAlive:
    //     If false the class will create a weak reference to the delegate, allowing it
    //     to be garbage collected. Otherwise it will keep a strong reference to the target.
    //
    // 异常:
    //   T:System.ArgumentNullException:
    //     If the passed delegate is not assignable to System.Delegate.
    public DelegateReference(Delegate dlgt, bool keepReferenceAlive)
    {
        if (dlgt is null)
        {
            throw new ArgumentNullException("delegate");
        }

        if (keepReferenceAlive)
        {
            dlg = dlgt;
            return;
        }

        weakReference = new WeakReference(dlgt.Target);
        method = dlgt.GetMethodInfo();
        delegateType = dlgt.GetType();
    }

    //
    // 摘要:
    //     Checks if the System.Delegate (the target) referenced by the current Prism.Events.DelegateReference
    //     object are equal to another System.Delegate. This is equivalent with comparing
    //     Prism.Events.DelegateReference.Target with delegate, only more efficient.
    //
    // 参数:
    //   delegate:
    //     The other delegate to compare with.
    //
    // 返回结果:
    //     True if the target referenced by the current object are equal to delegate.
    public bool TargetEquals(Delegate @delegate)
    {
        if (dlg is not null)
        {
            return dlg == @delegate;
        }

        if (@delegate is null)
        {
            if (!method.IsStatic)
            {
                return !weakReference.IsAlive;
            }

            return false;
        }

        if (weakReference.Target == @delegate.Target)
        {
            return object.Equals(method, @delegate.GetMethodInfo());
        }

        return false;
    }

    private Delegate TryGetDelegate()
    {
        if (method.IsStatic)
        {
            return method.CreateDelegate(delegateType, null);
        }

        object target = weakReference.Target;
        if (target != null)
        {
            return method.CreateDelegate(delegateType, target);
        }

        return null;
    }
}
