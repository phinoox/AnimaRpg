using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using AnimaRpg.Editor.Models;
using AnimaRpg.GameSystems;

namespace AnimaRpg.Editor;

/// <summary>
/// JSON-based project database for storing game data.
/// Uses .agame extension for settings/metadata, data.json for game data.
/// </summary>
public class ProjectDatabase : IDisposable
{
    public const string ProjectExtension = ".agame";
    public const string DataFileName = "data.json";

    private readonly string _projectPath;
    private readonly string _projectFilePath;
    private readonly string _dataFilePath;
    private ProjectSettings _settings;
    private ProjectData _data;

    public ProjectSettings Settings => _settings;

    public ProjectDatabase(string projectPath)
    {
        _projectPath = projectPath;
        Directory.CreateDirectory(projectPath);

        // Project file is named after the directory with .agame extension
        string projectName = Path.GetFileName(projectPath);
        _projectFilePath = Path.Combine(projectPath, projectName + ProjectExtension);
        _dataFilePath = Path.Combine(projectPath, DataFileName);

        _settings = LoadSettings();
        _data = LoadData();
    }

    public void Save()
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        
        // Save settings to .agame file
        var settingsJson = JsonSerializer.Serialize(_settings, options);
        File.WriteAllText(_projectFilePath, settingsJson);
        
        // Save data to data.json
        string dataJson = JsonSerializer.Serialize(_data, options);
        File.WriteAllText(_dataFilePath, dataJson);
    }

    private ProjectSettings LoadSettings()
    {
        if (File.Exists(_projectFilePath))
        {
            try
            {
                string json = File.ReadAllText(_projectFilePath);
                return JsonSerializer.Deserialize<ProjectSettings>(json) ?? new ProjectSettings();
            }
            catch
            {
                return new ProjectSettings();
            }
        }
        return new ProjectSettings();
    }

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
                return new ProjectData();
            }
        }
        return new ProjectData();
    }

    // Character operations
    public void SaveCharacter(Character character)
    {
        var existing = _data.Characters.FirstOrDefault(c => c.Id == character.Id);
        if (existing == null)
        {
            _data.Characters.Add(character);
        }
        else
        {
            // Update existing character properties
            existing.Name = character.Name;
            existing.Level = character.Level;
            existing.Experience = character.Experience;
            existing.ExperienceToLevel = character.ExperienceToLevel;
            existing.MaxHealth = character.MaxHealth;
            existing.CurrentHealth = character.CurrentHealth;
            existing.Attack = character.Attack;
            existing.Defense = character.Defense;
            existing.Magic = character.Magic;
            existing.Resistance = character.Resistance;
            existing.Speed = character.Speed;
        }
        Save();
    }

    public void SaveNpcCharacter(NpcCharacter character)
    {
        var existing = _data.Characters.FirstOrDefault(c => c.Id == character.Id);
        if (existing == null)
        {
            _data.Characters.Add(character);
        }
        else
        {
            // Update existing character properties
            existing.Name = character.Name;
            existing.Level = character.Level;
            existing.Experience = character.Experience;
            existing.ExperienceToLevel = character.ExperienceToLevel;
            existing.MaxHealth = character.MaxHealth;
            existing.CurrentHealth = character.CurrentHealth;
            existing.Attack = character.Attack;
            existing.Defense = character.Defense;
            existing.Magic = character.Magic;
            existing.Resistance = character.Resistance;
            existing.Speed = character.Speed;

            // Update NpcCharacter-specific properties if it's the right type
            if (existing is NpcCharacter existingNpc && character is NpcCharacter charNpc)
            {
                existingNpc.Description = charNpc.Description;
                existingNpc.SpriteAssetId = charNpc.SpriteAssetId;
                existingNpc.PortraitAssetId = charNpc.PortraitAssetId;
                existingNpc.DialogueId = charNpc.DialogueId;
                existingNpc.StartMapId = charNpc.StartMapId;
                existingNpc.StartX = charNpc.StartX;
                existingNpc.StartY = charNpc.StartY;
            }
        }
        Save();
    }

    public NpcCharacter? GetNpcCharacter(string id)
    {
        return _data.Characters.FirstOrDefault(c => c.Id == id) as NpcCharacter;
    }

    public void DeleteCharacter(string id)
    {
        _data.Characters.RemoveAll(c => c.Id == id);
        Save();
    }

    public List<Character> GetAllCharacters() => _data.Characters;

    // Item operations
    public void SaveItem(InventoryItem item)
    {
        var existing = _data.Items.FirstOrDefault(i => i.Id == item.Id);
        if (existing == null)
        {
            _data.Items.Add(item);
        }
        else
        {
            // Update existing item properties
            existing.Name = item.Name;
            existing.Description = item.Description;
            existing.Value = item.Value;
            existing.Rarity = item.Rarity;
            existing.MaxStackSize = item.MaxStackSize;
            existing.IsEquippable = item.IsEquippable;
            existing.EquipSlot = item.EquipSlot;
        }
        Save();
    }

    public List<InventoryItem> GetAllItems() => _data.Items;

    public BasicItem? GetItem(string id)
    {
        return _data.Items.FirstOrDefault(i => i.Id == id) as BasicItem;
    }

    public void DeleteItem(string id)
    {
        _data.Items.RemoveAll(i => i.Id == id);
        Save();
    }

    // Quest operations
    public void SaveQuest(Quest quest)
    {
        var existing = _data.Quests.FirstOrDefault(q => q.Id == quest.Id);
        if (existing == null)
        {
            _data.Quests.Add(quest);
        }
        else
        {
            // Update existing quest properties
            existing.Name = quest.Name;
            existing.Description = quest.Description;
            existing.State = quest.State;
            existing.Priority = quest.Priority;
        }
        Save();
    }

    public List<Quest> GetAllQuests() => _data.Quests;

    public void Dispose()
    {
        // Cleanup if needed
    }
}