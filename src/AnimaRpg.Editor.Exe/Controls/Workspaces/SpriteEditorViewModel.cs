using CommunityToolkit.Mvvm.ComponentModel;
using AnimaRpg.Editor.Models;

namespace AnimaRpg.Editor.Controls.Workspaces;

/// <summary>
/// Wrapper ViewModel for editing a Sprite (AssetEntry).
/// Properties read/write directly to the underlying entity.
/// </summary>
public partial class SpriteEditorViewModel : ObservableObject
{
    private readonly AssetEntry _sprite;

    public SpriteEditorViewModel(AssetEntry sprite)
    {
        _sprite = sprite;
    }

    public Guid Id => _sprite.Id;

    public string Name
    {
        get => _sprite.Name;
        set { _sprite.Name = value; OnPropertyChanged(); }
    }

    public Guid? FolderId
    {
        get => _sprite.FolderId;
        set { _sprite.FolderId = value; OnPropertyChanged(); }
    }

    public SpriteFormat Format
    {
        get => _sprite.Format;
        set { _sprite.Format = value; OnPropertyChanged(); OnPropertyChanged(nameof(FormatIndex)); OnPropertyChanged(nameof(IsSpriteSheet)); }
    }

    public int FormatIndex
    {
        get => (int)_sprite.Format;
        set { _sprite.Format = (SpriteFormat)value; OnPropertyChanged(); OnPropertyChanged(nameof(Format)); OnPropertyChanged(nameof(IsSpriteSheet)); }
    }

    public int? Width
    {
        get => _sprite.Width;
        set { _sprite.Width = value; OnPropertyChanged(); }
    }

    public int? Height
    {
        get => _sprite.Height;
        set { _sprite.Height = value; OnPropertyChanged(); }
    }

    public int? FrameWidth
    {
        get => _sprite.FrameWidth;
        set { _sprite.FrameWidth = value; OnPropertyChanged(); }
    }

    public int? FrameHeight
    {
        get => _sprite.FrameHeight;
        set { _sprite.FrameHeight = value; OnPropertyChanged(); }
    }

    public int? FrameCount
    {
        get => _sprite.FrameCount;
        set { _sprite.FrameCount = value; OnPropertyChanged(); }
    }

    public SpriteSheetLayout? Layout
    {
        get => _sprite.Layout;
        set { _sprite.Layout = value; OnPropertyChanged(); OnPropertyChanged(nameof(LayoutIndex)); }
    }

    public int LayoutIndex
    {
        get => (int)(_sprite.Layout ?? SpriteSheetLayout.Horizontal);
        set { _sprite.Layout = (SpriteSheetLayout)value; OnPropertyChanged(); OnPropertyChanged(nameof(Layout)); }
    }

    public int? Columns
    {
        get => _sprite.Columns;
        set { _sprite.Columns = value; OnPropertyChanged(); }
    }

    public int? Rows
    {
        get => _sprite.Rows;
        set { _sprite.Rows = value; OnPropertyChanged(); }
    }

    public bool IsSpriteSheet => _sprite.Format == SpriteFormat.SpriteSheet;

    /// <summary>
    /// Refresh all property notifications (e.g., after undo/redo).
    /// </summary>
    public void RefreshAll()
    {
        OnPropertyChanged(nameof(Name));
        OnPropertyChanged(nameof(FolderId));
        OnPropertyChanged(nameof(Format));
        OnPropertyChanged(nameof(FormatIndex));
        OnPropertyChanged(nameof(Width));
        OnPropertyChanged(nameof(Height));
        OnPropertyChanged(nameof(FrameWidth));
        OnPropertyChanged(nameof(FrameHeight));
        OnPropertyChanged(nameof(FrameCount));
        OnPropertyChanged(nameof(Layout));
        OnPropertyChanged(nameof(LayoutIndex));
        OnPropertyChanged(nameof(Columns));
        OnPropertyChanged(nameof(Rows));
        OnPropertyChanged(nameof(IsSpriteSheet));
    }
}