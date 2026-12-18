namespace AnimaRpg.Editor.UndoRedo;

/// <summary>
/// Manages undo/redo command stacks for the editor.
/// </summary>
public class UndoRedoManager
{
    private readonly Stack<EditorCommand> _undoStack = new();
    private readonly Stack<EditorCommand> _redoStack = new();

    /// <summary>
    /// Raised when the undo/redo state changes (for UI button enable/disable).
    /// </summary>
    public event EventHandler? StateChanged;

    /// <summary>
    /// Whether there are commands available to undo.
    /// </summary>
    public bool CanUndo => _undoStack.Count > 0;

    /// <summary>
    /// Whether there are commands available to redo.
    /// </summary>
    public bool CanRedo => _redoStack.Count > 0;

    /// <summary>
    /// Execute a command and push it onto the undo stack.
    /// Clears the redo stack (new action invalidates redo history).
    /// </summary>
    public void Execute(EditorCommand command)
    {
        command.Execute();
        _undoStack.Push(command);
        _redoStack.Clear();
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Undo the last command and push it onto the redo stack.
    /// </summary>
    public void Undo()
    {
        if (_undoStack.Count == 0) return;

        var command = _undoStack.Pop();
        command.Undo();
        _redoStack.Push(command);
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Redo the last undone command and push it back onto the undo stack.
    /// </summary>
    public void Redo()
    {
        if (_redoStack.Count == 0) return;

        var command = _redoStack.Pop();
        command.Execute();
        _undoStack.Push(command);
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Clear all undo/redo history (e.g., when opening a new project).
    /// </summary>
    public void Clear()
    {
        _undoStack.Clear();
        _redoStack.Clear();
        StateChanged?.Invoke(this, EventArgs.Empty);
    }
}