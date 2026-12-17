using System.Collections.ObjectModel;

namespace AnimaRpg.Editor;

/// <summary>
/// Represents a character in the project.
/// </summary>
public class CharacterEntry
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public int Level { get; set; } = 1;
    public int MaxHealth { get; set; } = 100;
    public int CurrentHealth { get; set; } = 100;
    public int Attack { get; set; } = 10;
    public int Defense { get; set; } = 5;
    public int Speed { get; set; } = 10;
}

/// <summary>
/// Represents an item in the project.
/// </summary>
public class ItemEntry
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public int Value { get; set; }
    public bool IsEquippable { get; set; }
    public string? EquipSlot { get; set; }
}

/// <summary>
/// Represents a quest in the project.
/// </summary>
public class QuestEntry
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Priority { get; set; }
    public List<QuestObjectiveEntry> Objectives { get; } = new();
}

/// <summary>
/// Represents a quest objective.
/// </summary>
public class QuestObjectiveEntry
{
    public string Id { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CurrentProgress { get; set; }
    public int TargetProgress { get; set; } = 1;
    public bool IsComplete => CurrentProgress >= TargetProgress;
}

/// <summary>
/// Represents a dialogue in the project.
/// </summary>
public class DialogueEntry
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public List<DialogueNodeEntry> Nodes { get; } = new();
}

/// <summary>
/// Represents a dialogue node.
/// </summary>
public class DialogueNodeEntry
{
    public string Id { get; set; } = string.Empty;
    public string SpeakerName { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public string? NextNodeId { get; set; }
    public List<DialogueChoiceEntry> Choices { get; } = new();
}

/// <summary>
/// Represents a dialogue choice.
/// </summary>
public class DialogueChoiceEntry
{
    public string Text { get; set; } = string.Empty;
    public string? TargetNodeId { get; set; }
}