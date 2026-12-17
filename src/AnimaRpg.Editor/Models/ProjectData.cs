using AnimaRpg.GameSystems;

namespace AnimaRpg.Editor.Models;

/// <summary>
/// Game data container using real game types from GameSystems.
/// </summary>
public class ProjectData
{
    public List<Character> Characters { get; set; } = new();
    public List<InventoryItem> Items { get; set; } = new();
    public List<Quest> Quests { get; set; } = new();
}