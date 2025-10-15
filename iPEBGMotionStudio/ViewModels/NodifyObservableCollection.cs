using PropertyChanged;
using System.Collections;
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

    // 重入保护
    private readonly SimpleMonitor monitor = new();

    /// <summary>
    /// 延迟通知,当deferLevel &gt; 0时，抑制INotifyCollectionChanged/PropertyChanged，直到deferLevel为0时再统一通知。
    /// </summary>
    private int deferLevel;
    private bool deferredCountChanged;
    private bool deferredIndexerChanged;
    private bool deferredCollectionChanged;

    public event NotifyCollectionChangedEventHandler CollectionChanged;
    public event PropertyChangedEventHandler PropertyChanged;

    public NodifyObservableCollection()
    {
    }

    public NodifyObservableCollection(IEnumerable<T> collection) : base([.. collection])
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
        if (Count == 0)
        {
            // 空集合清理无任何效果，避免多余事件
            return;
        }

        // 使用数组以减少额外 List<T> 包装开销
        var items = new T[Count];
        for (int i = 0; i < items.Length; i++)
        {
            items[i] = this[i];
        }

        base.ClearItems();

        if (cleared.Count > 0)
        {
            NotifyOnItemsCleared(items);
        }
        else
        {
            for (int i = 0; i < items.Length; i++)
            {
                NotifyOnItemRemoved(items[i]);
            }
        }

        RaisePropertyChanged(CountPropertyChanged);
        RaisePropertyChanged(IndexerPropertyChanged);
        RaiseCollectionChanged(ResetCollectionChanged);
    }

    protected override void InsertItem(int index, T item)
    {
        base.InsertItem(index, item);

        RaisePropertyChanged(CountPropertyChanged);
        RaisePropertyChanged(IndexerPropertyChanged);
        RaiseCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, item, index));
        NotifyOnItemAdded(item);
    }

    protected override void RemoveItem(int index)
    {
        T item = base[index];
        base.RemoveItem(index);

        RaisePropertyChanged(CountPropertyChanged);
        RaisePropertyChanged(IndexerPropertyChanged);
        RaiseCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, item, index));
        NotifyOnItemRemoved(item);
    }

    protected override void SetItem(int index, T item)
    {
        T prev = base[index];
        base.SetItem(index, item);

        RaisePropertyChanged(IndexerPropertyChanged);
        RaiseCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, item, prev, index));
        NotifyOnItemRemoved(prev);
        NotifyOnItemAdded(item);
    }

    public void Move(int oldIndex, int newIndex)
    {
        T prev = base[oldIndex];
        base.RemoveItem(oldIndex);
        base.InsertItem(newIndex, prev);

        RaisePropertyChanged(IndexerPropertyChanged);
        RaiseCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Move, prev, newIndex, oldIndex));
    }

    #endregion

    #region Batch Operations

    /// <summary>
    /// 批量添加，触发一次范围变更事件（或在延迟模式下合并到 Reset）
    /// </summary>
    public void AddRange(IEnumerable<T> collection)
    {
        ArgumentNullException.ThrowIfNull(collection);

        // 尽量避免重复枚举
        IList<T> items = collection as IList<T> ?? [.. collection];
        if (items.Count == 0)
        {
            return;
        }

        int startIndex = Count;
        // 使用 base.InsertItem 跳过单项事件
        for (int i = 0; i < items.Count; i++)
        {
            base.InsertItem(Count, items[i]);
            // 保持自定义回调行为：逐项触发
            NotifyOnItemAdded(items[i]);
        }

        RaisePropertyChanged(CountPropertyChanged);
        RaisePropertyChanged(IndexerPropertyChanged);

        // IList (非泛型) 构造器支持范围事件
        NotifyCollectionChangedEventArgs eventArgs = new(NotifyCollectionChangedAction.Add, items is List<T> list ? list : [.. items], startIndex);
        RaiseCollectionChanged(eventArgs);
    }

    /// <summary>
    /// 按连续区间批量删除，触发一次范围变更事件（或在延迟模式下合并到 Reset）
    /// </summary>
    public void RemoveRange(int index, int count)
    {
        if (index < 0 || count < 0 || index + count > Count)
        {
            throw new ArgumentOutOfRangeException();
        }

        if (count == 0)
        {
            return;
        }

        var removedItems = new List<T>(capacity: count);
        for (int i = 0; i < count; i++)
        {
            removedItems.Add(this[index + i]);
        }

        // 从后向前删除，避免索引移动带来的 O(n^2) 移位成本
        for (int i = index + count - 1; i >= index; i--)
        {
            base.RemoveItem(i);
        }

        // 自定义回调逐项触发
        for (int i = 0; i < removedItems.Count; i++)
        {
            NotifyOnItemRemoved(removedItems[i]);
        }

        RaisePropertyChanged(CountPropertyChanged);
        RaisePropertyChanged(IndexerPropertyChanged);

        NotifyCollectionChangedEventArgs eventArgs = new(NotifyCollectionChangedAction.Remove, removedItems, index);
        RaiseCollectionChanged(eventArgs);
    }

    /// <summary>
    /// 以新集合替换全部项。为最优刷新，最终触发一次 Reset（或在延迟模式下合并到 Reset）。
    /// </summary>
    public void ReplaceAll(IEnumerable<T> collection)
    {
        ArgumentNullException.ThrowIfNull(collection);

        // 备份旧项以执行回调
        var oldItems = Count > 0 ? this.ToArray() : [];

        // 清空
        base.ClearItems();

        // 回调清空
        if (oldItems.Length > 0)
        {
            if (cleared.Count > 0)
            {
                NotifyOnItemsCleared(oldItems);
            }
            else
            {
                for (int i = 0; i < oldItems.Length; i++)
                {
                    NotifyOnItemRemoved(oldItems[i]);
                }
            }
        }

        // 填充新项
        IList<T> newItems = collection as IList<T> ?? [.. collection];
        for (int i = 0; i < newItems.Count; i++)
        {
            base.InsertItem(i, newItems[i]);
            NotifyOnItemAdded(newItems[i]);
        }

        // 属性变化与一次 Reset 通知
        RaisePropertyChanged(CountPropertyChanged);
        RaisePropertyChanged(IndexerPropertyChanged);
        RaiseCollectionChanged(ResetCollectionChanged);
    }

    #endregion

    #region Notification deferral & reentrancy

    /// <summary>
    /// 延迟通知：在 using 生命周期内抑制 INotifyCollectionChanged/PropertyChanged，
    /// 在结束时合并为 Count/Item[] 变化和一次 Reset。
    /// 自定义回调（WhenAdded/Removed/Cleared）不受影响，仍逐项触发。
    /// </summary>
    public IDisposable DeferNotifications() => new NotificationDeferral(this);

    private bool IsDeferring => deferLevel > 0;

    private sealed class SimpleMonitor : IDisposable
    {
        private int busy;
        public bool IsBusy => busy > 0;
        public void Enter() => busy++;
        public void Dispose() => busy--;
    }

    protected IDisposable BlockReentrancy()
    {
        monitor.Enter();
        return monitor;
    }

    protected void CheckReentrancy()
    {
        if (!monitor.IsBusy)
        {
            return;
        }

        // 如果有多个订阅者，拒绝在通知过程中再次修改集合（与 ObservableCollection 行为一致）
        if (CollectionChanged != null && CollectionChanged.GetInvocationList().Length > 1)
        {
            throw new InvalidOperationException("不允许在集合变更通知期间对集合进行可重入修改。");
        }
    }

    private void RaisePropertyChanged(PropertyChangedEventArgs args)
    {
        if (IsDeferring)
        {
            if (ReferenceEquals(args, CountPropertyChanged))
            {
                deferredCountChanged = true;
            }
            else if (ReferenceEquals(args, IndexerPropertyChanged))
            {
                deferredIndexerChanged = true;
            }
            return;
        }
        OnPropertyChanged(args);
    }

    private void RaiseCollectionChanged(NotifyCollectionChangedEventArgs e)
    {
        if (IsDeferring)
        {
            deferredCollectionChanged = true;
            return;
        }

        OnCollectionChanged(e);
    }

    private void BeginDefer()
    {
        deferLevel++;
    }

    private void EndDefer()
    {
        deferLevel--;
        if (deferLevel == 0)
        {
            try
            {
                if (deferredCountChanged)
                {
                    OnPropertyChanged(CountPropertyChanged);
                }

                if (deferredIndexerChanged)
                {
                    OnPropertyChanged(IndexerPropertyChanged);
                }

                if (deferredCollectionChanged)
                {
                    OnCollectionChanged(ResetCollectionChanged);
                }
            }
            finally
            {
                deferredCountChanged = false;
                deferredIndexerChanged = false;
                deferredCollectionChanged = false;
            }
        }
    }

    private readonly struct NotificationDeferral : IDisposable
    {
        private readonly NodifyObservableCollection<T> owner;
        public NotificationDeferral(NodifyObservableCollection<T> owner)
        {
            this.owner = owner;
            this.owner.BeginDefer();
        }
        public void Dispose() => owner.EndDefer();
    }

    #endregion

    #region Event invocation

    [SuppressPropertyChangedWarnings]
    protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
    {
        CheckReentrancy();
        using (BlockReentrancy())
        {
            CollectionChanged?.Invoke(this, e);
        }
    }


    [SuppressPropertyChangedWarnings]
    protected virtual void OnPropertyChanged(PropertyChangedEventArgs args) => PropertyChanged?.Invoke(this, args);


    #endregion
}
