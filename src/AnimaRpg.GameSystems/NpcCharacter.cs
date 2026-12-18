namespace AnimaRpg.GameSystems;

/// <summary>
/// Concrete character class for NPCs and basic characters.
/// Can be instantiated and serialized directly.
/// </summary>
public class NpcCharacter : Character
{
    public string? SpriteAssetId { get; set; }
    public string? PortraitAssetId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? DialogueId { get; set; }

    // Starting position on a map (optional)
    public string? StartMapId { get; set; }
    public int StartX { get; set; }
    public int StartY { get; set; }

    public NpcCharacter()
    {
        Id = Guid.NewGuid().ToString();
    }

    public NpcCharacter(string name) : this()
    {
        Name = name;
    }
}