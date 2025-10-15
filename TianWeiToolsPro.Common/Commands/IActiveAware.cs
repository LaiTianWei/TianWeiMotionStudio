namespace TianWeiToolsPro.Common.Commands;

//
// 摘要:
//     Interface that defines if the object instance is active and notifies when the
//     activity changes.
public interface IActiveAware
{
    //
    // 摘要:
    //     Gets or sets a value indicating whether the object is active.
    //
    // 值:
    //     true if the object is active; otherwise false.
    bool IsActive { get; set; }

    //
    // 摘要:
    //     Notifies that the value for Prism.IActiveAware.IsActive property has changed.
    event EventHandler IsActiveChanged;
}
