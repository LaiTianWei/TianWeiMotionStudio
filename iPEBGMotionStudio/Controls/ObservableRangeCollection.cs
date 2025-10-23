using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace iPEBGMotionStudio.Controls;

/// <summary>
/// Represents a dynamic data collection that provides notifications when items get added, removed, or when the whole list is refreshed.
/// Provides methods to add and remove ranges of items.
/// </summary>
/// <typeparam name="T">The type of elements in the collection.</typeparam>
public class ObservableRangeCollection<T> : ObservableCollection<T>
{
    public ObservableRangeCollection()
        : base()
    {
    }

    public ObservableRangeCollection(IEnumerable<T> collection)
        : base(collection)
    {
    }

    /// <summary>
    /// Adds the elements of the specified collection to the end of the ObservableCollection(Of T).
    /// </summary>
    public void AddRange(IEnumerable<T> collection)
    {
        ArgumentNullException.ThrowIfNull(collection);

        var itemsToAdd = collection.ToList();
        if (!itemsToAdd.Any())
        {
            return;
        }

        CheckReentrancy();
        
        int startingIndex = Count;
        foreach (var item in itemsToAdd)
        {
            Items.Add(item);
        }

        OnPropertyChanged(new PropertyChangedEventArgs("Count"));
        OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
        OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, itemsToAdd, startingIndex));
    }

    /// <summary>
    /// Removes the first occurrences of a specified range of objects from the ObservableCollection(Of T).
    /// </summary>
    public void RemoveRange(IEnumerable<T> collection)
    {
        ArgumentNullException.ThrowIfNull(collection);

        var itemsToRemove = collection.ToList();
        if (!itemsToRemove.Any())
        {
            return;
        }

        CheckReentrancy();

        var removedItems = new List<T>();
        foreach (var item in itemsToRemove)
        {
            if (Items.Remove(item))
            {
                removedItems.Add(item);
            }
        }

        if (removedItems.Any())
        {
            OnPropertyChanged(new PropertyChangedEventArgs("Count"));
            OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
            // Using Reset is simpler if we can't guarantee the items were contiguous.
            OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
        }
    }
}