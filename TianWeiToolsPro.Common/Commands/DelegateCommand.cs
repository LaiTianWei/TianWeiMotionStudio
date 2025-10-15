using System.Linq.Expressions;
using System.Reflection;

namespace TianWeiToolsPro.Common.Commands;

/// <summary>
/// An <see cref="ICommand"/> whose delegates do not take any parameters for <see cref="Execute()"/> and <see cref="CanExecute()"/>.
/// </summary>
/// <see cref="DelegateCommandBase"/>
/// <see cref="DelegateCommand{T}"/>
public class DelegateCommand : DelegateCommandBase
{
    readonly Action executeMethod;
    Func<bool> canExecuteMethod;

    /// <summary>
    /// Creates a new instance of <see cref="DelegateCommand"/> with the <see cref="Action"/> to invoke on execution.
    /// </summary>
    /// <param name="executeMethod">The <see cref="Action"/> to invoke when <see cref="ICommand.Execute(object)"/> is called.</param>
    public DelegateCommand(Action executeMethod)
        : this(executeMethod, () => true)
    {

    }

    /// <summary>
    /// Creates a new instance of <see cref="DelegateCommand"/> with the <see cref="Action"/> to invoke on execution
    /// and a <see langword="Func" /> to query for determining if the command can execute.
    /// </summary>
    /// <param name="executeMethod">The <see cref="Action"/> to invoke when <see cref="ICommand.Execute"/> is called.</param>
    /// <param name="canExecuteMethod">The <see cref="Func{TResult}"/> to invoke when <see cref="ICommand.CanExecute"/> is called</param>
    public DelegateCommand(Action executeMethod, Func<bool> canExecuteMethod)
        : base()
    {
        if (executeMethod == null || canExecuteMethod == null)
        {
            throw new ArgumentNullException(nameof(executeMethod));
        }

        this.executeMethod = executeMethod;
        this.canExecuteMethod = canExecuteMethod;
    }

    ///<summary>
    /// Executes the command.
    ///</summary>
    public void Execute()
    {
        executeMethod();
    }

    /// <summary>
    /// Determines if the command can be executed.
    /// </summary>
    /// <returns>Returns <see langword="true"/> if the command can execute,otherwise returns <see langword="false"/>.</returns>
    public bool CanExecute()
    {
        return canExecuteMethod();
    }

    /// <summary>
    /// Handle the internal invocation of <see cref="ICommand.Execute(object)"/>
    /// </summary>
    /// <param name="parameter">Command Parameter</param>
    protected override void Execute(object parameter)
    {
        Execute();
    }

    /// <summary>
    /// Handle the internal invocation of <see cref="ICommand.CanExecute(object)"/>
    /// </summary>
    /// <param name="parameter"></param>
    /// <returns><see langword="true"/> if the Command Can Execute, otherwise <see langword="false" /></returns>
    protected override bool CanExecute(object parameter)
    {
        return CanExecute();
    }

    /// <summary>
    /// Observes a property that implements INotifyPropertyChanged, and automatically calls DelegateCommandBase.RaiseCanExecuteChanged on property changed notifications.
    /// </summary>
    /// <typeparam name="T">The object type containing the property specified in the expression.</typeparam>
    /// <param name="propertyExpression">The property expression. Example: ObservesProperty(() => PropertyName).</param>
    /// <returns>The current instance of DelegateCommand</returns>
    public DelegateCommand ObservesProperty<T>(Expression<Func<T>> propertyExpression)
    {
        ObservesPropertyInternal(propertyExpression);
        return this;
    }

    /// <summary>
    /// Observes a property that is used to determine if this command can execute, and if it implements INotifyPropertyChanged it will automatically call DelegateCommandBase.RaiseCanExecuteChanged on property changed notifications.
    /// </summary>
    /// <param name="canExecuteExpression">The property expression. Example: ObservesCanExecute(() => PropertyName).</param>
    /// <returns>The current instance of DelegateCommand</returns>
    public DelegateCommand ObservesCanExecute(Expression<Func<bool>> canExecuteExpression)
    {
        canExecuteMethod = canExecuteExpression.Compile();
        ObservesPropertyInternal(canExecuteExpression);
        return this;
    }
}


public class DelegateCommand<T> : DelegateCommandBase
{
    private readonly Action<T> executeMethod;

    private Func<T, bool> canExecuteMethod;

    //
    // 摘要:
    //     Initializes a new instance of Prism.Commands.DelegateCommand`1.
    //
    // 参数:
    //   executeMethod:
    //     Delegate to execute when Execute is called on the command. This can be null to
    //     just hook up a CanExecute delegate.
    //
    // 言论：
    //     Prism.Commands.DelegateCommand`1.CanExecute(`0) will always return true.
    public DelegateCommand(Action<T> executeMethod) : this(executeMethod, (T o) => true)
    {
    }

    //
    // 摘要:
    //     Initializes a new instance of Prism.Commands.DelegateCommand`1.
    //
    // 参数:
    //   executeMethod:
    //     Delegate to execute when Execute is called on the command. This can be null to
    //     just hook up a CanExecute delegate.
    //
    //   canExecuteMethod:
    //     Delegate to execute when CanExecute is called on the command. This can be null.
    //
    // 异常:
    //   T:System.ArgumentNullException:
    //     When both executeMethod and canExecuteMethod are null.
    public DelegateCommand(Action<T> executeMethod, Func<T, bool> canExecuteMethod)
    {
        if (executeMethod == null || canExecuteMethod == null)
        {
            throw new ArgumentNullException(nameof(executeMethod));
        }

        TypeInfo typeInfo = typeof(T).GetTypeInfo();
        if (typeInfo.IsValueType && (!typeInfo.IsGenericType || !typeof(Nullable<>).GetTypeInfo().IsAssignableFrom(typeInfo.GetGenericTypeDefinition().GetTypeInfo())))
        {
            throw new InvalidCastException();
        }

        this.executeMethod = executeMethod;
        this.canExecuteMethod = canExecuteMethod;
    }

    //
    // 摘要:
    //     Executes the command and invokes the System.Action`1 provided during construction.
    //
    // 参数:
    //   parameter:
    //     Data used by the command.
    public void Execute(T parameter)
    {
        executeMethod(parameter);
    }

    //
    // 摘要:
    //     Determines if the command can execute by invoked the System.Func`2 provided during
    //     construction.
    //
    // 参数:
    //   parameter:
    //     Data used by the command to determine if it can execute.
    //
    // 返回结果:
    //     true if this command can be executed; otherwise, false.
    public bool CanExecute(T parameter)
    {
        return canExecuteMethod(parameter);
    }

    //
    // 摘要:
    //     Handle the internal invocation of System.Windows.Input.ICommand.Execute(System.Object)
    //
    // 参数:
    //   parameter:
    //     Command Parameter
    protected override void Execute(object parameter)
    {
        Execute((T)parameter);
    }

    //
    // 摘要:
    //     Handle the internal invocation of System.Windows.Input.ICommand.CanExecute(System.Object)
    //
    // 参数:
    //   parameter:
    //
    // 返回结果:
    //     true if the Command Can Execute, otherwise false
    protected override bool CanExecute(object parameter)
    {
        return CanExecute((T)parameter);
    }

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
    //   TType:
    //     The type of the return value of the method that this delegate encapsulates
    //
    // 返回结果:
    //     The current instance of DelegateCommand
    public DelegateCommand<T> ObservesProperty<TType>(Expression<Func<TType>> propertyExpression)
    {
        ObservesPropertyInternal(propertyExpression);
        return this;
    }

    //
    // 摘要:
    //     Observes a property that is used to determine if this command can execute, and
    //     if it implements INotifyPropertyChanged it will automatically call DelegateCommandBase.RaiseCanExecuteChanged
    //     on property changed notifications.
    //
    // 参数:
    //   canExecuteExpression:
    //     The property expression. Example: ObservesCanExecute(() => PropertyName).
    //
    // 返回结果:
    //     The current instance of DelegateCommand
    public DelegateCommand<T> ObservesCanExecute(Expression<Func<bool>> canExecuteExpression)
    {
        var expression = Expression.Lambda<Func<T, bool>>(canExecuteExpression.Body, [Expression.Parameter(typeof(T), "o")]);
        canExecuteMethod = expression.Compile();
        ObservesPropertyInternal(canExecuteExpression);
        return this;
    }
}
