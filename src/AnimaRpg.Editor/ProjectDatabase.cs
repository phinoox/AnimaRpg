using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace AnimaRpg.Editor;

/// <summary>
/// JSON-based project database for storing game data.
/// </summary>
public class ProjectDatabase : IDisposable
{
    private readonly string _projectPath;
    private readonly string _dataFilePath;
    private ProjectData _data;

    public ProjectDatabase(string projectPath)
    {
        _projectPath = projectPath;
        Directory.CreateDirectory(projectPath);
        _dataFilePath = Path.Combine(projectPath, "project.json");
        _data = LoadData();
    }

    public void SaveProject()
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(_data, options);
        File.WriteAllText(_dataFilePath, json);
    }

    public string? LoadProject()
    {
        if (File.Exists(_dataFilePath))
            return File.ReadAllText(_dataFilePath);
        return null;
    }

    // Character operations
    public void SaveCharacter(string id, string name, string type, string data)
    {
        var character = _data.Characters.FirstOrDefault(c => c.Id == id);
        if (character == null)
        {
            _data.Characters.Add(new CharacterData { Id = id, Name = name, Type = type, Data = data });
        }
        else
        {
            character.Name = name;
            character.Type = type;
            character.Data = data;
        }
        SaveProject();
    }

    public List<CharacterData> GetAllCharacters() => _data.Characters;

    // Item operations
    public void SaveItem(string id, string name, string type, string data)
    {
        var item = _data.Items.FirstOrDefault(i => i.Id == id);
        if (item == null)
        {
            _data.Items.Add(new ItemData { Id = id, Name = name, Type = type, Data = data });
        }
        else
        {
            item.Name = name;
            item.Type = type;
            item.Data = data;
        }
        SaveProject();
    }

    public List<ItemData> GetAllItems() => _data.Items;

    // Quest operations
    public void SaveQuest(string id, string name, string description, string data)
    {
        var quest = _data.Quests.FirstOrDefault(q => q.Id == id);
        if (quest == null)
        {
            _data.Quests.Add(new QuestData { Id = id, Name = name, Description = description, Data = data });
        }
        else
        {
            quest.Name = name;
            quest.Description = description;
            quest.Data = data;
        }
        SaveProject();
    }

    public List<QuestData> GetAllQuests() => _data.Quests;

    // Dialogue operations
    public void SaveDialogue(string id, string name, string data)
    {
        var dialogue = _data.Dialogues.FirstOrDefault(d => d.Id == id);
        if (dialogue == null)
        {
            _data.Dialogues.Add(new DialogueData { Id = id, Name = name, Data = data });
        }
        else
        {
            dialogue.Name = name;
            dialogue.Data = data;
        }
        SaveProject();
    }

    public List<DialogueData> GetAllDialogues() => _data.Dialogues;

    private ProjectData LoadData()
    {
        if (File.Exists(_dataFilePath))
        {
            try
            {
                string json = File.ReadAllText(_dataFilePath);
                return JsonSerializer.Deserialize<ProjectData>(json) ?? new ProjectData();
            }
            catch
            {
                // If deserialization fails, start with empty data
                return new ProjectData();
            }
        }
        return new ProjectData();
    }

    public void Dispose()
    {
        // Cleanup if needed
    }
}

// Data classes for JSON serialization
public class ProjectData
{
    public string Name { get; set; } = string.Empty;
    public string Version { get; set; } = "1.0.0";
    public DateTime Created { get; set; } = DateTime.Now;
    public List<CharacterData> Characters { get; set; } = new();
    public List<ItemData> Items { get; set; } = new();
    public List<QuestData> Quests { get; set; } = new();
    public List<DialogueData> Dialogues { get; set; } = new();
}

public class CharacterData
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Data { get; set; } = string.Empty; // JSON serialized stats
}

public class ItemData
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Data { get; set; } = string.Empty; // JSON serialized properties
}

public class QuestData
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Data { get; set; } = string.Empty; // JSON serialized objectives/state
}

public class DialogueData
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Data { get; set; } = string.Empty; // JSON serialized dialogue tree
}