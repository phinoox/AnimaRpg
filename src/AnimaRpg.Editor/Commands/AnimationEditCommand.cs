using AnimaRpg.Editor.Models;
using AnimaRpg.Editor.UndoRedo;

namespace AnimaRpg.Editor.Commands;

/// <summary>
/// Command that captures before/after snapshots of an animation for undo/redo.
/// </summary>
public class AnimationEditCommand : EditorCommand
{
    private SpriteAnimation _animation;
    private readonly AssetEntry _sprite;
    private SpriteAnimation _before;
    private SpriteAnimation _after = null!;

    public AnimationEditCommand(AssetEntry sprite, SpriteAnimation animation)
    {
        _sprite = sprite;
        _animation = animation;
        _before = Clone(animation);
    }

    /// <summary>
    /// Constructor for deserialization from journal.
    /// </summary>
    public AnimationEditCommand()
    {
        _sprite = null!;
        _animation = null!;
        _before = null!;
        _after = null!;
    }

    /// <summary>
    /// Capture the current state as the "after" snapshot.
    /// Call this after making edits to the animation.
    /// </summary>
    public void CaptureAfterState()
    {
        _after = Clone(_animation);
    }

    public override string Description => $"Edit animation '{_before.Name}' on sprite '{_sprite.Name}'";

    public override void Execute()
    {
        ApplyState(_after);
    }

    public override void Undo()
    {
        ApplyState(_before);
    }

    /// <summary>
    /// Set the animation reference for replay (used during crash recovery).
    /// </summary>
    public void SetAnimation(SpriteAnimation animation)
    {
        _animation = animation;
    }

    /// <summary>
    /// Get the before state (for journal serialization).
    /// </summary>
    public SpriteAnimation GetBeforeState() => _before;

    /// <summary>
    /// Get the after state (for journal serialization).
    /// </summary>
    public SpriteAnimation GetAfterState() => _after;

    /// <summary>
    /// Set states from journal data (for deserialization).
    /// </summary>
    public void SetStates(SpriteAnimation before, SpriteAnimation after)
    {
        _before = before;
        _after = after;
    }

    private void ApplyState(SpriteAnimation state)
    {
        _animation.Name = state.Name;
        _animation.StartIndex = state.StartIndex;
        _animation.FrameCount = state.FrameCount;
        _animation.Duration = state.Duration;
        _animation.LoopType = state.LoopType;
    }

    private static SpriteAnimation Clone(SpriteAnimation source)
    {
        return new SpriteAnimation
        {
            Id = source.Id,
            Name = source.Name,
            StartIndex = source.StartIndex,
            FrameCount = source.FrameCount,
            Duration = source.Duration,
            LoopType = source.LoopType
        };
    }
}