namespace AnimaRpg.GameSystems;

/// <summary>
/// Concrete inventory item class for editor use.
/// Can be instantiated and serialized directly.
/// </summary>
public class BasicItem : InventoryItem
{
    public string? SpriteAssetId { get; set; }
    public string? IconAssetId { get; set; }

    public BasicItem()
    {
        Id = Guid.NewGuid().ToString();
    }

    public BasicItem(string name) : this()
    {
        Name = name;
    }
}