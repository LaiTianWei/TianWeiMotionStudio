using System.ComponentModel;
using System.Reflection;

namespace TianWeiToolsPro.Common.Commands;

internal class PropertyObserverNode
{
    private readonly Action action;

    private INotifyPropertyChanged inpcObject;

    public PropertyInfo PropertyInfo { get; }

    public PropertyObserverNode Next { get; set; }

    public PropertyObserverNode(PropertyInfo propertyInfo, Action action)
    {
        PropertyObserverNode propertyObserverNode = this;
        PropertyInfo = propertyInfo ?? throw new ArgumentNullException(nameof(propertyInfo));
        this.action = delegate
        {
            action?.Invoke();
            if (propertyObserverNode.Next != null)
            {
                propertyObserverNode.Next.UnsubscribeListener();
                propertyObserverNode.GenerateNextNode();
            }
        };
    }

    public void SubscribeListenerFor(INotifyPropertyChanged inpcObject)
    {
        this.inpcObject = inpcObject;
        this.inpcObject.PropertyChanged += new PropertyChangedEventHandler(OnPropertyChanged);
        if (Next != null)
        {
            GenerateNextNode();
        }
    }

    private void GenerateNextNode()
    {
        object value = PropertyInfo.GetValue(inpcObject);
        if (value != null)
        {
            INotifyPropertyChanged notifyPropertyChanged = value as INotifyPropertyChanged ?? throw new InvalidOperationException("Trying to subscribe PropertyChanged listener in object that owns '" + Next.PropertyInfo.Name + "' property, but the object does not implements INotifyPropertyChanged.");
            Next.SubscribeListenerFor(notifyPropertyChanged);
        }
    }

    private void UnsubscribeListener()
    {
        if (inpcObject != null)
        {
            inpcObject.PropertyChanged -= new PropertyChangedEventHandler(OnPropertyChanged);
        }

        Next?.UnsubscribeListener();
    }

    private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e?.PropertyName == PropertyInfo.Name || string.IsNullOrEmpty(e?.PropertyName))
        {
            action?.Invoke();
        }
    }
}
