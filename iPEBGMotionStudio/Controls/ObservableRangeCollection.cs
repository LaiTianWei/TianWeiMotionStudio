using Nodify.Shared;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using TianWeiToolsPro.Common.Extensions;

namespace iPEBGMotionStudio.Controls;

/// <summary>
/// Represents a dynamic data collection that provides notifications when items get added, removed, or when the whole list is refreshed.
/// Provides methods to add and remove ranges of items efficiently.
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
    /// This implementation avoids firing a notification for each item added.
    /// </summary>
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

    /// <summary>
    /// Removes a range of elements from the <see cref="ObservableCollection{T}"/>.
    /// </summary>
    /// <param name="index">The zero-based starting index of the range of elements to remove.</param>
    /// <param name="count">The number of elements to remove.</param>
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