using System.Text.Json.Serialization;

namespace AnimaRpg.Editor.Models;

/// <summary>
/// Types of assets that can be imported.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum AssetType
{
    Tile,
    Sprite,
    Icon,
    Background,
    Portrait
}

/// <summary>
/// Folder information for organizing assets.
/// </summary>
public class FolderInfo
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

/// <summary>
/// Asset metadata entry in the manifest.
/// </summary>
public class AssetEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public AssetType Type { get; set; }
    public int? Width { get; set; }
    public int? Height { get; set; }
    public Guid? FolderId { get; set; }
    
    // Sprite-specific properties
    public SpriteFormat Format { get; set; } = SpriteFormat.SingleImage;
    public int? FrameWidth { get; set; }
    public int? FrameHeight { get; set; }
    public int? FrameCount { get; set; }
    public SpriteSheetLayout? Layout { get; set; }
    public int? Columns { get; set; }
    public int? Rows { get; set; }
}

/// <summary>
/// Sprite format type.
/// </summary>
public enum SpriteFormat
{
    SingleImage,
    SpriteSheet,
    SpriteAtlas
}

/// <summary>
/// Sprite sheet layout type.
/// </summary>
public enum SpriteSheetLayout
{
    Horizontal,
    Vertical,
    Grid
}

/// <summary>
/// Asset manifest containing all imported assets and folders.
/// </summary>
public class AssetManifest
{
    public List<AssetEntry> Assets { get; set; } = new();
    public List<FolderInfo> Folders { get; set; } = new();
}