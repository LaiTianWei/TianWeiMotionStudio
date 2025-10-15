namespace TianWeiToolsPro.Common.Events;

//
// 摘要:
//     Represents a reference to a System.Delegate.
public interface IDelegateReference
{
    //
    // 摘要:
    //     Gets the referenced System.Delegate object.
    //
    // 值:
    //     A System.Delegate instance if the target is valid; otherwise null.
    Delegate Target { get; }
}
