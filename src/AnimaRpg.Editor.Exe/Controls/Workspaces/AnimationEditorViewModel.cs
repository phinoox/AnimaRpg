using CommunityToolkit.Mvvm.ComponentModel;
using AnimaRpg.Editor.Models;

namespace AnimaRpg.Editor.Controls.Workspaces;

/// <summary>
/// Wrapper ViewModel for editing a SpriteAnimation.
/// Properties read/write directly to the underlying entity.
/// </summary>
public partial class AnimationEditorViewModel : ObservableObject
{
    private readonly SpriteAnimation _animation;

    public AnimationEditorViewModel(SpriteAnimation animation)
    {
        _animation = animation;
    }

    public Guid Id => _animation.Id;

    public string Name
    {
        get => _animation.Name;
        set { _animation.Name = value; OnPropertyChanged(); }
    }

    public int StartIndex
    {
        get => _animation.StartIndex;
        set { _animation.StartIndex = value; OnPropertyChanged(); }
    }

    public int FrameCount
    {
        get => _animation.FrameCount;
        set { _animation.FrameCount = value; OnPropertyChanged(); }
    }

    public double Duration
    {
        get => _animation.Duration;
        set { _animation.Duration = value; OnPropertyChanged(); }
    }

    public AnimationLoopType LoopType
    {
        get => _animation.LoopType;
        set { _animation.LoopType = value; OnPropertyChanged(); OnPropertyChanged(nameof(LoopTypeIndex)); }
    }

    public int LoopTypeIndex
    {
        get => (int)_animation.LoopType;
        set { _animation.LoopType = (AnimationLoopType)value; OnPropertyChanged(); OnPropertyChanged(nameof(LoopType)); }
    }

    /// <summary>
    /// Refresh all property notifications (e.g., after undo/redo).
    /// </summary>
    public void RefreshAll()
    {
        OnPropertyChanged(nameof(Name));
        OnPropertyChanged(nameof(StartIndex));
        OnPropertyChanged(nameof(FrameCount));
        OnPropertyChanged(nameof(Duration));
        OnPropertyChanged(nameof(LoopType));
        OnPropertyChanged(nameof(LoopTypeIndex));
    }
}