namespace AnimaRpg.Editor.UndoRedo;

/// <summary>
/// Base class for all undoable editor commands.
/// </summary>
public abstract class EditorCommand
{
    /// <summary>
    /// Human-readable description of what this command does (for UI display).
    /// </summary>
    public abstract string Description { get; }

    /// <summary>
    /// Execute the command (apply changes).
    /// </summary>
    public abstract void Execute();

    /// <summary>
    /// Undo the command (revert changes).
    /// </summary>
    public abstract void Undo();
}