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
}

/// <summary>
/// Asset manifest containing all imported assets.
/// </summary>
public class AssetManifest
{
    public List<AssetEntry> Assets { get; set; } = new();
}