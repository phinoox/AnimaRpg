using AnimaRpg.Editor.Models;
using AnimaRpg.Editor.UndoRedo;

namespace AnimaRpg.Editor.Commands;

/// <summary>
/// Command that captures before/after snapshots of a sprite entity for undo/redo.
/// </summary>
public class SpriteEditCommand : EditorCommand
{
    private AssetEntry _sprite;
    private AssetEntry _before;
    private AssetEntry _after = null!;

    public SpriteEditCommand(AssetEntry sprite)
    {
        _sprite = sprite;
        _before = Clone(sprite);
    }

    /// <summary>
    /// Constructor for deserialization from journal.
    /// </summary>
    public SpriteEditCommand()
    {
        _sprite = null!;
        _before = null!;
        _after = null!;
    }

    /// <summary>
    /// Capture the current state as the "after" snapshot and apply changes.
    /// Call this after making edits to the sprite.
    /// </summary>
    public void CaptureAfterState()
    {
        _after = Clone(_sprite);
    }

    public override string Description => $"Edit sprite '{_before.Name}'";

    public override void Execute()
    {
        ApplyState(_after);
    }

    public override void Undo()
    {
        ApplyState(_before);
    }

    /// <summary>
    /// Set the sprite reference for replay (used during crash recovery).
    /// </summary>
    public void SetSprite(AssetEntry sprite)
    {
        _sprite = sprite;
    }

    /// <summary>
    /// Get the before state (for journal serialization).
    /// </summary>
    public AssetEntry GetBeforeState() => _before;

    /// <summary>
    /// Get the after state (for journal serialization).
    /// </summary>
    public AssetEntry GetAfterState() => _after;

    /// <summary>
    /// Set states from journal data (for deserialization).
    /// </summary>
    public void SetStates(AssetEntry before, AssetEntry after)
    {
        _before = before;
        _after = after;
    }

    private void ApplyState(AssetEntry state)
    {
        _sprite.Name = state.Name;
        _sprite.FolderId = state.FolderId;
        _sprite.Format = state.Format;
        _sprite.Width = state.Width;
        _sprite.Height = state.Height;
        _sprite.FrameWidth = state.FrameWidth;
        _sprite.FrameHeight = state.FrameHeight;
        _sprite.FrameCount = state.FrameCount;
        _sprite.Layout = state.Layout;
        _sprite.Columns = state.Columns;
        _sprite.Rows = state.Rows;
    }

    private static AssetEntry Clone(AssetEntry source)
    {
        return new AssetEntry
        {
            Id = source.Id,
            Name = source.Name,
            FolderId = source.FolderId,
            Format = source.Format,
            Width = source.Width,
            Height = source.Height,
            FrameWidth = source.FrameWidth,
            FrameHeight = source.FrameHeight,
            FrameCount = source.FrameCount,
            Layout = source.Layout,
            Columns = source.Columns,
            Rows = source.Rows
        };
    }
}