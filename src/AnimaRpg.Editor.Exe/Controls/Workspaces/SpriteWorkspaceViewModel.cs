using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AnimaRpg.Editor.Models;
using AnimaRpg.Editor.UndoRedo;

namespace AnimaRpg.Editor.Controls.Workspaces;

/// <summary>
/// ViewModel for the Sprite Workspace.
/// </summary>
public partial class SpriteWorkspaceViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<AssetEntry> sprites = new();

    [ObservableProperty]
    private ObservableCollection<FolderTab> folderTabs = new();

    [ObservableProperty]
    private ObservableCollection<SpriteAnimation> animations = new();

    [ObservableProperty]
    private AssetEntry? selectedSprite;

    [ObservableProperty]
    private FolderTab? selectedFolderTab;

    [ObservableProperty]
    private SpriteAnimation? selectedAnimation;

    /// <summary>
    /// Wrapper ViewModel for editing the selected sprite.
    /// </summary>
    [ObservableProperty]
    private SpriteEditorViewModel? currentSprite;

    /// <summary>
    /// Wrapper ViewModel for editing the selected animation.
    /// </summary>
    [ObservableProperty]
    private AnimationEditorViewModel? currentAnimation;

    /// <summary>
    /// Reference to the undo/redo manager, set by the workspace.
    /// </summary>
    public UndoRedoManager? UndoRedoManager { get; set; }

    private List<AssetEntry> _allSprites = new();

    partial void OnSelectedFolderTabChanged(FolderTab? value)
    {
        FilterSprites();
    }

    private void FilterSprites()
    {
        Sprites.Clear();

        var filtered = _allSprites.AsEnumerable();

        // Apply type filter if set
        if (SelectedFolderTab?.TypeFilter.HasValue == true)
        {
            filtered = filtered.Where(s => s.Format == SelectedFolderTab.TypeFilter.Value);
        }

        // Apply folder filter if set (and not a type filter)
        if (SelectedFolderTab?.FolderId != null && SelectedFolderTab?.TypeFilter == null)
        {
            filtered = filtered.Where(s => s.FolderId == SelectedFolderTab.FolderId);
        }

        foreach (var sprite in filtered)
        {
            Sprites.Add(sprite);
        }
    }

    public void LoadAllSprites(List<AssetEntry> sprites)
    {
        _allSprites = sprites;
        FilterSprites();
    }

    [ObservableProperty]
    private string viewMode = "Full";

    [ObservableProperty]
    private int selectedTab = 0; // 0=Properties, 1=Animation, 2=Info, 3=Atlas

    public event EventHandler? ViewModeChanged;
    public event EventHandler? AnimationChanged;

    partial void OnViewModeChanged(string value)
    {
        ViewModeChanged?.Invoke(this, EventArgs.Empty);
    }

    partial void OnSelectedTabChanged(int value)
    {
        // Auto-switch view mode based on tab
        switch (value)
        {
            case 1: // Animation tab
                ViewMode = "Animation";
                break;
            case 0: // Properties tab
            case 2: // Info tab
            case 3: // Atlas tab
            default:
                ViewMode = "Full";
                break;
        }
    }

    [ObservableProperty]
    private string statusMessage = "Ready";

    [ObservableProperty]
    private FolderTab? selectedFolder;

    // Image metadata (populated when sprite is selected)
    [ObservableProperty]
    private int imageWidth;

    [ObservableProperty]
    private int imageHeight;

    [ObservableProperty]
    private string fileSize = string.Empty;

    [ObservableProperty]
    private string fileFormat = string.Empty;

    [ObservableProperty]
    private string colorDepth = string.Empty;

    public bool IsSpriteSheetSelected => CurrentSprite?.IsSpriteSheet == true;

    partial void OnSelectedSpriteChanged(AssetEntry? value)
    {
        if (value != null)
        {
            CurrentSprite = new SpriteEditorViewModel(value);

            Animations.Clear();
            foreach (var anim in value.Animations)
            {
                Animations.Add(anim);
            }

            SelectedAnimation = null;
            CurrentAnimation = null;
        }
        else
        {
            CurrentSprite = null;
            CurrentAnimation = null;
            Animations.Clear();
        }

        OnPropertyChanged(nameof(IsSpriteSheetSelected));
    }

    /// <summary>
    /// Update image metadata from the actual file (called by workspace).
    /// </summary>
    public void UpdateImageMetadata(int width, int height, long fileSizeBytes, string format, string colorDepth)
    {
        ImageWidth = width;
        ImageHeight = height;

        // Format file size
        if (fileSizeBytes < 1024)
            FileSize = $"{fileSizeBytes} B";
        else if (fileSizeBytes < 1024 * 1024)
            FileSize = $"{fileSizeBytes / 1024.0:F1} KB";
        else
            FileSize = $"{fileSizeBytes / (1024.0 * 1024.0):F1} MB";

        FileFormat = format;
        ColorDepth = colorDepth;
    }

    partial void OnSelectedAnimationChanged(SpriteAnimation? value)
    {
        if (value != null)
        {
            CurrentAnimation = new AnimationEditorViewModel(value);
        }
        else
        {
            CurrentAnimation = null;
        }

        AnimationChanged?.Invoke(this, EventArgs.Empty);
    }

    partial void OnCurrentAnimationChanged(AnimationEditorViewModel? value)
    {
        if (value != null && SelectedSprite != null && SelectedAnimation != null)
        {
            // Create undo command with before-state snapshot
            var command = new AnimaRpg.Editor.Commands.AnimationEditCommand(SelectedSprite, SelectedAnimation);
            
            // Capture after-state and push to undo stack
            command.CaptureAfterState();
            UndoRedoManager?.Execute(command);

            // Notify auto-save and preview
            AnimationChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    [RelayCommand]
    private void AddAnimation()
    {
        if (SelectedSprite == null) return;

        var animation = new SpriteAnimation
        {
            Name = $"Animation {SelectedSprite.Animations.Count + 1}",
            StartIndex = 0,
            FrameCount = 1,
            Duration = 1.0,
            LoopType = AnimationLoopType.Loop
        };

        SelectedSprite.Animations.Add(animation);
        Animations.Add(animation);
        SelectedAnimation = animation;
        StatusMessage = "Animation added";
    }

    [RelayCommand]
    private void RemoveAnimation()
    {
        if (SelectedAnimation == null || SelectedSprite == null) return;

        SelectedSprite.Animations.Remove(SelectedAnimation);
        Animations.Remove(SelectedAnimation);
        SelectedAnimation = null;
        CurrentAnimation = null;
        StatusMessage = "Animation removed";
    }

    [RelayCommand]
    private void SetViewMode(string mode)
    {
        ViewMode = mode;
    }

    [RelayCommand]
    private void Delete()
    {
        // TODO: Implement delete with confirmation
        StatusMessage = "Delete not yet implemented";
    }
}

/// <summary>
/// Represents a folder tab in the sprite workspace.
/// </summary>
public partial class FolderTab : ObservableObject
{
    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private Guid? folderId;

    [ObservableProperty]
    private SpriteFormat? typeFilter;
}