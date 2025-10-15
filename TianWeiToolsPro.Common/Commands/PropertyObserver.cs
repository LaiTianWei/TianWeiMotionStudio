using System.ComponentModel;
using System.Linq.Expressions;
using System.Reflection;

namespace TianWeiToolsPro.Common.Commands;

//
// 摘要:
//     Provide a way to observe property changes of INotifyPropertyChanged objects and
//     invokes a custom action when the PropertyChanged event is fired.
internal class PropertyObserver
{
    private readonly Action action;

    private PropertyObserver(Expression propertyExpression, Action action)
    {
        this.action = action;
        SubscribeListeners(propertyExpression);
    }

    private void SubscribeListeners(Expression propertyExpression)
    {
        Stack<PropertyInfo> stack = new();
        while (true)
        {
            if (propertyExpression is not MemberExpression memberExpression)
            {
                break;
            }

            propertyExpression = memberExpression.Expression;
            stack.Push(memberExpression.Member as PropertyInfo);
        }

        ConstantExpression constantExpression = propertyExpression as ConstantExpression ?? throw new NotSupportedException("Operation not supported for the given expression type. Only MemberExpression and ConstantExpression are currently supported.");
        PropertyObserverNode propertyObserverNode = new(stack.Pop(), action);
        PropertyObserverNode propertyObserverNode2 = propertyObserverNode;
        using (Stack<PropertyInfo>.Enumerator enumerator = stack.GetEnumerator())
        {
            while (enumerator.MoveNext())
            {
                PropertyObserverNode propertyObserverNode4 = (propertyObserverNode2.Next = new PropertyObserverNode(enumerator.Current, action));
                propertyObserverNode2 = propertyObserverNode4;
            }
        }

        INotifyPropertyChanged notifyPropertyChanged = constantExpression.Value as INotifyPropertyChanged ?? throw new InvalidOperationException("Trying to subscribe PropertyChanged listener in object that owns '" + propertyObserverNode.PropertyInfo.Name + "' property, but the object does not implements INotifyPropertyChanged.");
        propertyObserverNode.SubscribeListenerFor(notifyPropertyChanged);
    }

    //
    // 摘要:
    //     Observes a property that implements INotifyPropertyChanged, and automatically
    //     calls a custom action on property changed notifications. The given expression
    //     must be in this form: "() => Prop.NestedProp.PropToObserve".
    //
    // 参数:
    //   propertyExpression:
    //     Expression representing property to be observed. Ex.: "() => Prop.NestedProp.PropToObserve".
    //
    //   action:
    //     Action to be invoked when PropertyChanged event occurs.
    internal static PropertyObserver Observes<T>(Expression<Func<T>> propertyExpression, Action action)
    {
        return new PropertyObserver(propertyExpression.Body, action);
    }
}
