using System.Linq.Expressions;
using System.Windows.Input;

namespace TianWeiToolsPro.Common.Commands;


//
// 摘要:
//     An System.Windows.Input.ICommand whose delegates can be attached for Prism.Commands.DelegateCommandBase.Execute(System.Object)
//     and Prism.Commands.DelegateCommandBase.CanExecute(System.Object).
public abstract class DelegateCommandBase : ICommand, IActiveAware
{
    private bool isActive;

    private readonly SynchronizationContext synchronizationContext;

    private readonly HashSet<string> observedPropertiesExpressions = [];

    //
    // 摘要:
    //     Gets or sets a value indicating whether the object is active.
    //
    // 值:
    //     true if the object is active; otherwise false.
    public bool IsActive
    {
        get => isActive;
        set
        {
            if (isActive != value)
            {
                isActive = value;
                OnIsActiveChanged();
            }
        }
    }

    //
    // 摘要:
    //     Occurs when changes occur that affect whether or not the command should execute.
    public virtual event EventHandler CanExecuteChanged;

    //
    // 摘要:
    //     Fired if the Prism.Commands.DelegateCommandBase.IsActive property changes.
    public virtual event EventHandler IsActiveChanged;

    //
    // 摘要:
    //     Creates a new instance of a Prism.Commands.DelegateCommandBase, specifying both
    //     the execute action and the can execute function.
    protected DelegateCommandBase()
    {
        synchronizationContext = SynchronizationContext.Current;
    }

    //
    // 摘要:
    //     Raises System.Windows.Input.ICommand.CanExecuteChanged so every command invoker
    //     can requery System.Windows.Input.ICommand.CanExecute(System.Object).
    protected virtual void OnCanExecuteChanged()
    {
        EventHandler handler = CanExecuteChanged;
        if (handler == null)
        {
            return;
        }

        if (synchronizationContext != null && synchronizationContext != SynchronizationContext.Current)
        {
            synchronizationContext.Post(delegate
            {
                handler(this, EventArgs.Empty);
            }, null);
        }
        else
        {
            handler(this, EventArgs.Empty);
        }
    }

    //
    // 摘要:
    //     Raises Prism.Commands.DelegateCommandBase.CanExecuteChanged so every command
    //     invoker can requery to check if the command can execute.
    //
    // 言论：
    //     Note that this will trigger the execution of Prism.Commands.DelegateCommandBase.CanExecuteChanged
    //     once for each invoker.
    public void RaiseCanExecuteChanged()
    {
        OnCanExecuteChanged();
    }

    void ICommand.Execute(object parameter)
    {
        Execute(parameter);
    }

    bool ICommand.CanExecute(object parameter)
    {
        return CanExecute(parameter);
    }

    //
    // 摘要:
    //     Handle the internal invocation of System.Windows.Input.ICommand.Execute(System.Object)
    //
    // 参数:
    //   parameter:
    //     Command Parameter
    protected abstract void Execute(object parameter);

    //
    // 摘要:
    //     Handle the internal invocation of System.Windows.Input.ICommand.CanExecute(System.Object)
    //
    // 参数:
    //   parameter:
    //
    // 返回结果:
    //     true if the Command Can Execute, otherwise false
    protected abstract bool CanExecute(object parameter);

    //
    // 摘要:
    //     Observes a property that implements INotifyPropertyChanged, and automatically
    //     calls DelegateCommandBase.RaiseCanExecuteChanged on property changed notifications.
    //
    // 参数:
    //   propertyExpression:
    //     The property expression. Example: ObservesProperty(() => PropertyName).
    //
    // 类型参数:
    //   T:
    //     The object type containing the property specified in the expression.
    protected internal void ObservesPropertyInternal<T>(Expression<Func<T>> propertyExpression)
    {
        if (observedPropertiesExpressions.Contains(propertyExpression.ToString()))
        {
            throw new ArgumentException(propertyExpression.ToString() + " is already being observed.", nameof(propertyExpression));
        }

        observedPropertiesExpressions.Add(propertyExpression.ToString());
        PropertyObserver.Observes(propertyExpression, RaiseCanExecuteChanged);
    }

    //
    // 摘要:
    //     This raises the Prism.Commands.DelegateCommandBase.IsActiveChanged event.
    protected virtual void OnIsActiveChanged()
    {
        IsActiveChanged?.Invoke(this, EventArgs.Empty);
    }
}
