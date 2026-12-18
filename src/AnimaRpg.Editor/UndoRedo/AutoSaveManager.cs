namespace AnimaRpg.Editor.UndoRedo;

/// <summary>
/// Manages debounced auto-save with a persistent undo journal.
/// </summary>
public class AutoSaveManager : IDisposable
{
    private readonly UndoRedoManager _undoRedoManager;
    private readonly UndoJournal _journal;
    private readonly Func<Task> _saveAction;
    private readonly int _delayMilliseconds;
    private readonly CancellationTokenSource _cts = new();
    private System.Timers.Timer? _timer;
    private bool _hasUnsavedChanges;

    /// <summary>
    /// Raised when auto-save completes.
    /// </summary>
    public event EventHandler? AutoSaved;

    /// <summary>
    /// Raised when auto-save fails.
    /// </summary>
    public event EventHandler<Exception>? SaveFailed;

    public AutoSaveManager(
        UndoRedoManager undoRedoManager,
        UndoJournal journal,
        Func<Task> saveAction,
        int delaySeconds = 5)
    {
        _undoRedoManager = undoRedoManager;
        _journal = journal;
        _saveAction = saveAction;
        _delayMilliseconds = delaySeconds * 1000;

        // Subscribe to undo/redo state changes
        _undoRedoManager.StateChanged += OnStateChanged;
    }

    private void OnStateChanged(object? sender, EventArgs e)
    {
        // Any undo/redo operation means we have unsaved changes
        _hasUnsavedChanges = true;
        ResetTimer();
    }

    /// <summary>
    /// Signal that a change occurred and auto-save should be scheduled.
    /// </summary>
    public void NotifyChange()
    {
        _hasUnsavedChanges = true;
        ResetTimer();
    }

    private void ResetTimer()
    {
        lock (this)
        {
            _timer?.Stop();
            _timer?.Dispose();

            _timer = new System.Timers.Timer(_delayMilliseconds);
            _timer.AutoReset = false;
            _timer.Elapsed += async (s, e) => await AutoSaveAsync();
            _timer.Start();
        }
    }

    private async Task AutoSaveAsync()
    {
        if (!_hasUnsavedChanges)
            return;

        try
        {
            // Save the journal first
            await _journal.SaveAsync(_cts.Token);

            // Then save the project data
            await _saveAction();

            _hasUnsavedChanges = false;
            AutoSaved?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            SaveFailed?.Invoke(this, ex);
        }
    }

    /// <summary>
    /// Force an immediate save (e.g., when closing the project).
    /// </summary>
    public async Task ForceSaveAsync()
    {
        _timer?.Stop();
        await AutoSaveAsync();
    }

    /// <summary>
    /// Clear the journal and reset state (after explicit save or discard).
    /// </summary>
    public void ClearJournal()
    {
        _journal.Clear();
        _hasUnsavedChanges = false;
    }

    public void Dispose()
    {
        _timer?.Stop();
        _timer?.Dispose();
        _cts.Cancel();
        _cts.Dispose();
        _undoRedoManager.StateChanged -= OnStateChanged;
    }
}