using PropertyChanged;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace iPEBGMotionStudio.ViewModels;

public class NodifyObservableCollection<T> : Collection<T>, INodifyObservableCollection<T>, INotifyPropertyChanged, INotifyCollectionChanged
{
    protected static readonly PropertyChangedEventArgs IndexerPropertyChanged = new("Item[]");
    protected static readonly PropertyChangedEventArgs CountPropertyChanged = new("Count");
    protected static readonly NotifyCollectionChangedEventArgs ResetCollectionChanged = new(NotifyCollectionChangedAction.Reset);

    private readonly List<Action<T>> added = [];
    private readonly List<Action<T>> removed = [];
    private readonly List<Action<IList<T>>> cleared = [];

    public event NotifyCollectionChangedEventHandler CollectionChanged;
    public event PropertyChangedEventHandler PropertyChanged;

    public NodifyObservableCollection()
    {
    }

    public NodifyObservableCollection(IEnumerable<T> collection)
        : base(new List<T>(collection))
    {
    }


    #region Collection Events

    public INodifyObservableCollection<T> WhenAdded(Action<T> added)
    {
        if (added != null)
        {
            this.added.Add(added);
        }
        return this;
    }

    public INodifyObservableCollection<T> WhenRemoved(Action<T> removed)
    {
        if (removed != null)
        {
            this.removed.Add(removed);
        }
        return this;
    }

    public INodifyObservableCollection<T> WhenCleared(Action<IList<T>> cleared)
    {
        if (cleared != null)
        {
            this.cleared.Add(cleared);
        }
        return this;
    }

    protected virtual void NotifyOnItemAdded(T item)
    {
        for (int i = 0; i < added.Count; i++)
        {
            added[i](item);
        }
    }

    protected virtual void NotifyOnItemRemoved(T item)
    {
        for (int i = 0; i < removed.Count; i++)
        {
            removed[i](item);
        }
    }

    protected virtual void NotifyOnItemsCleared(IList<T> items)
    {
        for (int i = 0; i < cleared.Count; i++)
        {
            cleared[i](items);
        }
    }

    #endregion

    #region Collection Handlers

    protected override void ClearItems()
    {
        var items = new List<T>(this);
        base.ClearItems();

        if (cleared.Count > 0)
        {
            NotifyOnItemsCleared(items);
        }
        else
        {
            for (int i = 0; i < items.Count; i++)
            {
                NotifyOnItemRemoved(items[i]);
            }
        }

        OnPropertyChanged(CountPropertyChanged);
        OnPropertyChanged(IndexerPropertyChanged);
        OnCollectionChanged(ResetCollectionChanged);
    }

    protected override void InsertItem(int index, T item)
    {
        base.InsertItem(index, item);

        OnPropertyChanged(CountPropertyChanged);
        OnPropertyChanged(IndexerPropertyChanged);
        OnCollectionChanged(NotifyCollectionChangedAction.Add, item, index);
        NotifyOnItemAdded(item);
    }

    protected override void RemoveItem(int index)
    {
        T item = base[index];
        base.RemoveItem(index);

        OnPropertyChanged(CountPropertyChanged);
        OnPropertyChanged(IndexerPropertyChanged);
        OnCollectionChanged(NotifyCollectionChangedAction.Remove, item, index);
        NotifyOnItemRemoved(item);
    }

    protected override void SetItem(int index, T item)
    {
        T prev = base[index];
        base.SetItem(index, item);
        OnPropertyChanged(IndexerPropertyChanged);
        OnCollectionChanged(NotifyCollectionChangedAction.Replace, prev, item, index);
        NotifyOnItemRemoved(prev);
        NotifyOnItemAdded(item);
    }

    public void Move(int oldIndex, int newIndex)
    {
        T prev = base[oldIndex];
        base.RemoveItem(oldIndex);
        base.InsertItem(newIndex, prev);
        OnPropertyChanged(IndexerPropertyChanged);
        OnCollectionChanged(NotifyCollectionChangedAction.Move, prev, newIndex, oldIndex);
    }

    [SuppressPropertyChangedWarnings]
    protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
        => CollectionChanged?.Invoke(this, e);

    [SuppressPropertyChangedWarnings]
    protected virtual void OnPropertyChanged(PropertyChangedEventArgs args)
        => PropertyChanged?.Invoke(this, args);

    [SuppressPropertyChangedWarnings]
    private void OnCollectionChanged(NotifyCollectionChangedAction action, object item, int index)
        => OnCollectionChanged(new NotifyCollectionChangedEventArgs(action, item, index));

    [SuppressPropertyChangedWarnings]
    private void OnCollectionChanged(NotifyCollectionChangedAction action, object item, int index, int oldIndex)
        => OnCollectionChanged(new NotifyCollectionChangedEventArgs(action, item, index, oldIndex));

    [SuppressPropertyChangedWarnings]
    private void OnCollectionChanged(NotifyCollectionChangedAction action, object oldItem, object newItem, int index)
        => OnCollectionChanged(new NotifyCollectionChangedEventArgs(action, newItem, oldItem, index));

    #endregion
}
