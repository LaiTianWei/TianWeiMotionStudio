using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace iPEBGMotionStudio.Controls;



public class ObservableRangeCollection<T> : ObservableCollection<T>
{
    public ObservableRangeCollection() : base()
    {

    }

    public ObservableRangeCollection(IEnumerable<T> collection) : base(collection)
    {

    }


    public void AddRange(IEnumerable<T> collection)
    {
        ArgumentNullException.ThrowIfNull(collection);

        var itemsToAdd = collection.ToList();
        if (itemsToAdd.Count == 0)
        {
            return;
        }

        CheckReentrancy();

        foreach (var item in itemsToAdd)
        {
            Items.Add(item);
        }

        OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
    }


    public void RemoveRange(IEnumerable<T> collection)
    {
        ArgumentNullException.ThrowIfNull(collection);

        var itemsToRemove = collection.ToList();
        if (itemsToRemove.Count == 0)
        {
            return;
        }

        CheckReentrancy();

        foreach (var item in itemsToRemove)
        {
            Items.Remove(item);
        }
        OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));

    }


    public void RemoveRange(int index, int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);

        ArgumentOutOfRangeException.ThrowIfNegative(count);

        if (index + count > Count)
        {
            throw new ArgumentException("The specified index and count exceed the collection bounds.");
        }

        if (count == 0)
        {
            return;
        }

        CheckReentrancy();

        for (int i = 0; i < count; i++)
        {
            Items.RemoveAt(index);
        }

        OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
    }
}