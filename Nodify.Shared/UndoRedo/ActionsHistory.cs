using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Nodify.Shared;
public interface IActionsHistory : INotifyPropertyChanged
{
    int MaxSize { get; set; }
    bool CanUndo { get; }
    bool CanRedo { get; }
    bool IsEnabled { get; set; }
    IAction? Current { get; }

    void Undo();
    void Redo();

    void Clear();

    /// <summary>
    /// All future modifications will be merged together to create a single history item until batch is disposed.
    /// </summary>
    IDisposable Batch(string? label = default);

    void Record(IAction action);

    /// <summary>
    /// All future modifications will be merged together to create a single history item until history is resumed.
    /// </summary>
    void Pause(string? label = default);

    /// <summary>Each future modifications will create a new history item.</summary>
    void Resume();
}

public interface IAction
{
    string? Label { get; }

    void Execute();
    void Undo();
}

public static class ActionsHistoryExtensions
{
    public static void Record(this IActionsHistory history, Action execute, Action unexecute, string? label = default)
        => history.Record(new DelegateAction(execute, unexecute, label));

    public static void ExecuteAction(this IActionsHistory history, IAction action)
    {
        history.Record(action);
        action.Execute();
    }
}

public class ActionsHistory : IActionsHistory
{
    private readonly List<IAction> history = [];
    private readonly List<IAction> batchHistory = [];
    private int position = -1;
    private bool isApplyingOperation = false;
    private string? batchLabel;
    private int batchDepth;

    private static readonly PropertyChangedEventArgs canRedoArgs = new(nameof(CanRedo));
    private static readonly PropertyChangedEventArgs canUndoArgs = new(nameof(CanUndo));

    public event PropertyChangedEventHandler? PropertyChanged;
    public static readonly ActionsHistory Global = new();

    public bool IsBatching { get; private set; }

    public int MaxSize { get; set; } = 50;

    public bool CanRedo => history.Count > 0 && position < history.Count - 1;

    public bool CanUndo => position > -1;

    public bool IsEnabled { get; set; } = true;

    public IAction? Current => CanUndo ? history[position] : null;

    public IDisposable Batch(string? label = default)
        => new BatchOperation(label, this);

    public void Record(IAction op)
    {
        // Prevent recording the undo or redo operation
        if (isApplyingOperation || !IsEnabled)
        {
            return;
        }

        if (IsBatching)
        {
            batchHistory.Add(op);
        }
        else
        {
            AddToUndoStack(op);
        }
    }

    private void AddToUndoStack(IAction op)
    {
        if (position < history.Count - 1)
        {
            history.RemoveRange(position + 1, history.Count - position - 1);
        }

        if (history.Count >= MaxSize)
        {
            history.RemoveAt(0);
            position--;
        }

        history.Add(op);
        position++;

        PropertyChanged?.Invoke(this, canRedoArgs);
        PropertyChanged?.Invoke(this, canUndoArgs);
    }

    public void Undo()
    {
        if (IsBatching)
        {
            throw new InvalidOperationException($"{nameof(Undo)} is not allowed during a batch.");
        }

        if (CanUndo)
        {
            var op = history[position];
            isApplyingOperation = true;
            op.Undo();
            isApplyingOperation = false;
            position--;
        }
    }

    public void Redo()
    {
        if (IsBatching)
        {
            throw new InvalidOperationException($"{nameof(Redo)} is not allowed during a batch.");
        }

        if (CanRedo)
        {
            position++;
            var op = history[position];
            isApplyingOperation = true;
            op.Execute();
            isApplyingOperation = false;
        }
    }

    public void Clear()
    {
        history.Clear();
        batchHistory.Clear();
    }

    public void Pause(string? label = default)
    {
        if (batchDepth > 0)
        {
            return;
        }

        batchLabel = label;
        IsBatching = true;
    }

    public void Resume()
    {
        if (batchDepth > 0)
        {
            return;
        }

        if (batchHistory.Count > 0)
        {
            AddToUndoStack(new BatchAction(batchLabel, batchHistory));
            batchHistory.Clear();
        }

        batchLabel = null;
        IsBatching = false;
    }

    private class BatchOperation : IDisposable
    {
        private readonly ActionsHistory _history;
        private bool _disposed;

        public BatchOperation(string? label, ActionsHistory history)
        {
            _history = history;
            _history.Pause(label);
            _history.batchDepth++;
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
                _history.batchDepth--;
                _history.Resume();
            }
        }
    }
}
