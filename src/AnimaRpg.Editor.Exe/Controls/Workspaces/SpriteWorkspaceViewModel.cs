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
    private string spriteName = string.Empty;

    [ObservableProperty]
    private string spriteFolder = "All";

    [ObservableProperty]
    private int spriteTypeIndex;

    [ObservableProperty]
    private int spriteWidth = 32;

    [ObservableProperty]
    private int spriteHeight = 32;

    [ObservableProperty]
    private int frameWidth = 32;

    [ObservableProperty]
    private int frameHeight = 32;

    [ObservableProperty]
    private int frameCount = 1;

    [ObservableProperty]
    private int sheetLayoutIndex;

    [ObservableProperty]
    private int columns = 4;

    [ObservableProperty]
    private int rows = 4;

    [ObservableProperty]
    private string animationName = string.Empty;

    [ObservableProperty]
    private int animationStartFrame;

    [ObservableProperty]
    private int animationFrameCount = 1;

    [ObservableProperty]
    private double animationDuration = 1.0;

    [ObservableProperty]
    private int animationLoopTypeIndex = 1;

    [ObservableProperty]
    private bool isEditingEnabled = true;

    [ObservableProperty]
    private string viewMode = "Full";

    public event EventHandler? ViewModeChanged;
    public event EventHandler? AnimationChanged;

    partial void OnViewModeChanged(string value)
    {
        ViewModeChanged?.Invoke(this, EventArgs.Empty);
    }

    [ObservableProperty]
    private string statusMessage = "Ready";

    [ObservableProperty]
    private FolderTab? selectedFolder;

    public bool IsSpriteSheetSelected => SelectedSprite?.Format == SpriteFormat.SpriteSheet;

    partial void OnSelectedSpriteChanged(AssetEntry? value)
    {
        if (value != null)
        {
            SpriteName = value.Name;
            SpriteFolder = value.FolderId?.ToString() ?? "All";
            SpriteTypeIndex = (int)value.Format;
            SpriteWidth = value.Width ?? 32;
            SpriteHeight = value.Height ?? 32;
            FrameWidth = value.FrameWidth ?? 32;
            FrameHeight = value.FrameHeight ?? 32;
            FrameCount = value.FrameCount ?? 1;
            SheetLayoutIndex = (int)(value.Layout ?? SpriteSheetLayout.Horizontal);
            Columns = value.Columns ?? 4;
            Rows = value.Rows ?? 4;

            Animations.Clear();
            foreach (var anim in value.Animations)
            {
                Animations.Add(anim);
            }
        }
        else
        {
            ClearSpriteProperties();
        }

        OnPropertyChanged(nameof(IsSpriteSheetSelected));
    }

    partial void OnSelectedAnimationChanged(SpriteAnimation? value)
    {
        if (value != null)
        {
            
            AnimationName = value.Name;
            AnimationStartFrame = value.StartIndex;
            AnimationFrameCount = value.FrameCount;
            AnimationDuration = value.Duration;
            AnimationLoopTypeIndex = (int)value.LoopType;
        }
        
        AnimationChanged?.Invoke(this, EventArgs.Empty);
    }

    partial void OnAnimationStartFrameChanged(int value)
    {
       AnimationChanged?.Invoke(this, EventArgs.Empty);
       SaveAnimation();
    }

    partial void OnAnimationFrameCountChanged(int value)
    {
        AnimationChanged?.Invoke(this, EventArgs.Empty);
        SaveAnimation();
    }

    private void ClearSpriteProperties()
    {
        SpriteName = string.Empty;
        SpriteFolder = "All";
        SpriteTypeIndex = 0;
        SpriteWidth = 32;
        SpriteHeight = 32;
        FrameWidth = 32;
        FrameHeight = 32;
        FrameCount = 1;
        SheetLayoutIndex = 0;
        Columns = 4;
        Rows = 4;
        Animations.Clear();
        SelectedAnimation = null;
    }

    [RelayCommand]
    private void Edit()
    {
        IsEditingEnabled = true;
        StatusMessage = "Editing enabled. Make changes and click Save.";
    }

    [RelayCommand]
    private void Save()
    {
        if (SelectedSprite == null) return;

        SelectedSprite.Name = SpriteName;
        SelectedSprite.Width = SpriteWidth;
        SelectedSprite.Height = SpriteHeight;

        if (SelectedSprite.Format == SpriteFormat.SpriteSheet)
        {
            SelectedSprite.FrameWidth = FrameWidth;
            SelectedSprite.FrameHeight = FrameHeight;
            SelectedSprite.FrameCount = FrameCount;
            SelectedSprite.Layout = (SpriteSheetLayout)SheetLayoutIndex;
            
            if ((SpriteSheetLayout)SheetLayoutIndex == SpriteSheetLayout.Grid)
            {
                SelectedSprite.Columns = Columns;
                SelectedSprite.Rows = Rows;
            }
        }

        StatusMessage = $"Saved sprite '{SelectedSprite.Name}'";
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
        StatusMessage = "Animation removed";
    }

    [RelayCommand]
    private void SaveAnimation()
    {
        if (SelectedAnimation == null) return;

        SelectedAnimation.Name = AnimationName;
        SelectedAnimation.StartIndex = AnimationStartFrame;
        SelectedAnimation.FrameCount = AnimationFrameCount;
        SelectedAnimation.Duration = AnimationDuration;
        SelectedAnimation.LoopType = (AnimationLoopType)AnimationLoopTypeIndex;

        StatusMessage = $"Saved animation '{SelectedAnimation.Name}'";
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