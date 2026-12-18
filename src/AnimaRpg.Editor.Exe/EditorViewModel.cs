using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using AnimaRpg.Editor;
using AnimaRpg.Editor.Models;
using AnimaRpg.Editor.UndoRedo;
using AnimaRpg.GameSystems;

namespace AnimaRpg.Editor;

/// <summary>
/// Main editor view model - manages project state and UI binding.
/// </summary>
public class EditorViewModel : INotifyPropertyChanged
{
    private ProjectDatabase? _database;
    private AssetManager? _assetManager;
    private string _projectPath = string.Empty;
    private string _projectName = string.Empty;
    private bool _isProjectOpen;
    private string _statusMessage = "Ready";
    private readonly UndoRedoManager _undoRedoManager = new();
    private UndoJournal? _undoJournal;
    private AutoSaveManager? _autoSaveManager;

    // Events
    public event EventHandler? ProjectOpened;
    public event EventHandler? ProjectClosed;

    /// <summary>
    /// Access the project database for direct data operations.
    /// </summary>
    public ProjectDatabase? Database => _database;

    /// <summary>
    /// Central asset manager for the open project.
    /// </summary>
    public AssetManager? AssetManager => _assetManager;

    /// <summary>
    /// Undo/redo manager for editor commands.
    /// </summary>
    public UndoRedoManager UndoRedoManager => _undoRedoManager;

    /// <summary>
    /// Auto-save manager for debounced persistence.
    /// </summary>
    public AutoSaveManager? AutoSaveManager => _autoSaveManager;

    // Collections for data binding
    public ObservableCollection<CharacterEntry> Characters { get; } = new();
    public ObservableCollection<ItemEntry> Items { get; } = new();
    public ObservableCollection<QuestEntry> Quests { get; } = new();
    public ObservableCollection<DialogueEntry> Dialogues { get; } = new();
    public ObservableCollection<OutlinerNode> ProjectTree { get; } = new();

    public event PropertyChangedEventHandler? PropertyChanged;

    public string ProjectPath
    {
        get => _projectPath;
        set
        {
            _projectPath = value;
            OnPropertyChanged();
        }
    }

    public string ProjectName
    {
        get => _projectName;
        set
        {
            _projectName = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Title));
        }
    }

    public bool IsProjectOpen
    {
        get => _isProjectOpen;
        set
        {
            _isProjectOpen = value;
            OnPropertyChanged();
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set
        {
            _statusMessage = value;
            OnPropertyChanged();
        }
    }

    public string Title => IsProjectOpen ? $"{ProjectName} - AnimaRpg Editor" : "AnimaRpg Editor";

    public void NewProject(string name, string path)
    {
        try
        {
            ProjectName = name;
            ProjectPath = path;
            _database = new ProjectDatabase(path);
            _assetManager = new AssetManager(path);

            // Set project settings
            _database.Settings.Name = name;
            _database.Settings.Created = DateTime.Now;
            _database.Settings.Modified = DateTime.Now;
            _database.Save();

            IsProjectOpen = true;
            LoadProjectData();
            StatusMessage = $"New project '{name}' created";

            // Notify listeners
            ProjectOpened?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error creating project: {ex.Message}";
        }
    }

    public void OpenProject(string path)
    {
        try
        {
            ProjectPath = path;
            _database = new ProjectDatabase(path);
            _assetManager = new AssetManager(path);
            IsProjectOpen = true;

            // Initialize undo journal and auto-save manager
            var projectFolder = Path.GetDirectoryName(path) ?? string.Empty;
            _undoJournal = new UndoJournal(projectFolder, maxEntries: 32);
            
            // Check for crash recovery before initializing auto-save
            CheckForCrashRecovery();
            
            _autoSaveManager = new AutoSaveManager(
                _undoRedoManager,
                _undoJournal,
                SaveProjectAsync,
                delaySeconds: 5);

            _autoSaveManager.AutoSaved += (s, e) =>
            {
                StatusMessage = $"Auto-saved at {DateTime.Now:T}";
            };

            // Load project name from settings
            ProjectName = _database.Settings.Name;

            LoadProjectData();
            StatusMessage = $"Project '{ProjectName}' opened";

            // Notify listeners
            ProjectOpened?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error opening project: {ex.Message}";
        }
    }

    public void SaveProject()
    {
        if (!IsProjectOpen || _database == null)
        {
            StatusMessage = "No project to save";
            return;
        }

        try
        {
            _database.Settings.Modified = DateTime.Now;
            _database.Save();
            StatusMessage = "Project saved";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error saving project: {ex.Message}";
        }
    }

    private async Task SaveProjectAsync()
    {
        if (!IsProjectOpen || _database == null)
            return;

        await Task.Run(() =>
        {
            _database.Settings.Modified = DateTime.Now;
            _database.Save();
        });
    }

    private void CheckForCrashRecovery()
    {
        if (_undoJournal == null)
            return;

        // Load journal asynchronously to check if it exists
        Task.Run(async () =>
        {
            await _undoJournal.LoadAsync();
            
            if (_undoJournal.HasJournal && _undoJournal.LastEntryTimestamp.HasValue)
            {
                // Journal exists - indicate that recovery is available
                // The actual recovery dialog will be shown by the UI layer
                StatusMessage = $"Found unsaved changes from {_undoJournal.LastEntryTimestamp.Value:g}. Recovery available.";
            }
        }).Wait();
    }

    public ProjectSettings? GetProjectSettings()
    {
        return _database?.Settings;
    }

    /// <summary>
    /// Check if crash recovery is available (journal exists with entries).
    /// </summary>
    public bool HasCrashRecoveryAvailable => _undoJournal?.HasJournal == true && _undoJournal.LastEntryTimestamp.HasValue;

    /// <summary>
    /// Get the timestamp of the last journal entry for display in recovery dialog.
    /// </summary>
    public DateTime? LastRecoveryTimestamp => _undoJournal?.LastEntryTimestamp;

    /// <summary>
    /// Perform crash recovery by loading and replaying journal commands.
    /// Returns true if recovery was attempted, false if no journal existed.
    /// </summary>
    public async Task<bool> PerformCrashRecoveryAsync()
    {
        if (_undoJournal == null || !_undoJournal.HasJournal)
            return false;

        try
        {
            StatusMessage = "Recovering from crash...";
            
            // Load journal entries
            await _undoJournal.LoadAsync();
            
            // Replay each command to reconstruct state
            foreach (var entry in _undoJournal.GetEntries())
            {
                try
                {
                    var command = DeserializeCommand(entry);
                    if (command != null)
                    {
                        // Execute the command to apply the changes
                        command.Execute();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Failed to replay command {entry.CommandType}: {ex.Message}");
                    // Continue with other commands
                }
            }
            
            // Save the recovered state
            await SaveProjectAsync();
            
            // Clear the journal after successful recovery
            _undoJournal.Clear();
            StatusMessage = "Crash recovery complete";
            return true;
        }
        catch (Exception ex)
        {
            StatusMessage = $"Crash recovery failed: {ex.Message}";
            return false;
        }
    }

    private EditorCommand? DeserializeCommand(JournalEntry entry)
    {
        if (entry.Data == null)
            return null;

        try
        {
            // Handle SpriteEditCommand
            if (entry.CommandType == "SpriteEditCommand")
            {
                if (!entry.Data.TryGetValue("SpriteId", out var spriteIdObj) ||
                    !entry.Data.TryGetValue("Before", out var beforeObj) ||
                    !entry.Data.TryGetValue("After", out var afterObj))
                {
                    return null;
                }

                var spriteId = Guid.Parse(spriteIdObj.ToString()!);
                var sprite = _assetManager?.GetAssetsByType(Models.AssetType.Sprite)
                    .FirstOrDefault(s => s.Id == spriteId);

                if (sprite == null)
                    return null;

                var before = DeserializeAssetEntry(beforeObj);
                var after = DeserializeAssetEntry(afterObj);

                if (before == null || after == null)
                    return null;

                var command = new AnimaRpg.Editor.Commands.SpriteEditCommand();
                command.SetSprite(sprite);
                command.SetStates(before, after);

                return command;
            }

            // Handle AnimationEditCommand
            if (entry.CommandType == "AnimationEditCommand")
            {
                if (!entry.Data.TryGetValue("AnimationId", out var animIdObj) ||
                    !entry.Data.TryGetValue("Before", out var beforeObj) ||
                    !entry.Data.TryGetValue("After", out var afterObj))
                {
                    return null;
                }

                var animId = Guid.Parse(animIdObj.ToString()!);
                
                // Find the animation in any sprite
                Models.SpriteAnimation? beforeAnim = null;
                Models.SpriteAnimation? afterAnim = null;
                
                var sprites = _assetManager?.GetAssetsByType(Models.AssetType.Sprite);
                if (sprites == null)
                    return null;

                foreach (var sprite in sprites)
                {
                    beforeAnim = sprite.Animations.FirstOrDefault(a => a.Id == animId);
                    if (beforeAnim != null)
                        break;
                }

                if (beforeAnim == null)
                    return null;

                // For now, we can't easily deserialize SpriteAnimation from JSON
                // This is a limitation - we'd need proper serialization
                // For now, just return null and skip this command
                return null;
            }

            return null;
        }
        catch
        {
            return null;
        }
    }

    private Models.AssetEntry? DeserializeAssetEntry(object? obj)
    {
        if (obj is not JsonElement element)
            return null;

        try
        {
            var entry = new Models.AssetEntry
            {
                Id = element.GetProperty("Id").GetGuid(),
                Name = element.GetProperty("Name").GetString() ?? "",
                Format = (Models.SpriteFormat)element.GetProperty("Format").GetInt32(),
                Width = element.GetProperty("Width").GetInt32(),
                Height = element.GetProperty("Height").GetInt32()
            };

            // Optional properties
            if (element.TryGetProperty("FolderId", out var folderId))
                entry.FolderId = folderId.GetGuid();
            
            if (element.TryGetProperty("FrameWidth", out var fw))
                entry.FrameWidth = fw.GetInt32();
            
            if (element.TryGetProperty("FrameHeight", out var fh))
                entry.FrameHeight = fh.GetInt32();
            
            if (element.TryGetProperty("FrameCount", out var fc))
                entry.FrameCount = fc.GetInt32();
            
            if (element.TryGetProperty("Layout", out var layout))
                entry.Layout = (Models.SpriteSheetLayout)layout.GetInt32();
            
            if (element.TryGetProperty("Columns", out var cols))
                entry.Columns = cols.GetInt32();
            
            if (element.TryGetProperty("Rows", out var rows))
                entry.Rows = rows.GetInt32();

            return entry;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Discard crash recovery journal (user chose not to recover).
    /// </summary>
    public void DiscardCrashRecovery()
    {
        _undoJournal?.Clear();
        StatusMessage = "Crash recovery discarded";
    }

    public void UpdateProjectSettings(string name, string description, string author)
    {
        if (_database == null) return;

        _database.Settings.Name = name;
        _database.Settings.Description = description;
        _database.Settings.Author = author;
        _database.Settings.Modified = DateTime.Now;
        _database.Save();

        ProjectName = name;
        StatusMessage = "Project settings updated";
    }

    /// <summary>
    /// Reload characters from the database into the Characters collection.
    /// Call this after database changes to refresh the UI.
    /// </summary>
    public void ReloadCharacters()
    {
        if (_database == null) return;

        Characters.Clear();
        foreach (var character in _database.GetAllCharacters())
        {
            Characters.Add(new CharacterEntry
            {
                Id = character.Id,
                Name = character.Name,
                Type = character.GetType().Name
            });
        }
        OnPropertyChanged(nameof(Characters));
    }

    /// <summary>
    /// Reload items from the database into the Items collection.
    /// Call this after database changes to refresh the UI.
    /// </summary>
    public void ReloadItems()
    {
        if (_database == null) return;

        Items.Clear();
        foreach (var item in _database.GetAllItems())
        {
            Items.Add(new ItemEntry
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                Value = item.Value,
                IsEquippable = item.IsEquippable,
                EquipSlot = item.EquipSlot?.ToString()
            });
        }
        OnPropertyChanged(nameof(Items));
    }

    private void LoadProjectData()
    {
        Characters.Clear();
        Items.Clear();
        Quests.Clear();
        Dialogues.Clear();
        ProjectTree.Clear();

        // Build outliner tree
        var charactersNode = new OutlinerNode { Name = "Characters", Type = "category" };
        var itemsNode = new OutlinerNode { Name = "Items", Type = "category" };
        var questsNode = new OutlinerNode { Name = "Quests", Type = "category" };
        var dialoguesNode = new OutlinerNode { Name = "Dialogues", Type = "category" };
        var mapsNode = new OutlinerNode { Name = "Maps", Type = "category" };

        ProjectTree.Add(charactersNode);
        ProjectTree.Add(itemsNode);
        ProjectTree.Add(questsNode);
        ProjectTree.Add(dialoguesNode);
        ProjectTree.Add(mapsNode);

        if (_database == null) return;

        // Load characters
        foreach (var character in _database.GetAllCharacters())
        {
            Characters.Add(new CharacterEntry
            {
                Id = character.Id,
                Name = character.Name,
                Type = character.GetType().Name
            });
            charactersNode.Children.Add(new OutlinerNode { Name = character.Name, Type = "character" });
        }

        // Load items
        foreach (var item in _database.GetAllItems())
        {
            Items.Add(new ItemEntry
            {
                Id = item.Id,
                Name = item.Name,
                Type = item.GetType().Name // Use actual type name
            });
            itemsNode.Children.Add(new OutlinerNode { Name = item.Name, Type = "item" });
        }

        // Load quests
        foreach (var quest in _database.GetAllQuests())
        {
            Quests.Add(new QuestEntry
            {
                Id = quest.Id,
                Name = quest.Name,
                Description = quest.Description
            });
            questsNode.Children.Add(new OutlinerNode { Name = quest.Name, Type = "quest" });
        }
    }

    public void CloseProject()
    {
        _database?.Dispose();
        _database = null;
        ProjectName = string.Empty;
        ProjectPath = string.Empty;
        IsProjectOpen = false;
        StatusMessage = "Project closed";
        
        // Notify listeners
        ProjectClosed?.Invoke(this, EventArgs.Empty);
    }

    // Add new entries
    public void AddCharacter(string name)
    {
        if (!IsProjectOpen || _database == null) return;

        string id = Guid.NewGuid().ToString();
        // TODO: Create actual Character instance based on type selection
        var character = new CharacterEntry { Id = id, Name = name, Type = "BaseCharacter" };
        Characters.Add(character);
        
        // TODO: Save actual Character object to database
        StatusMessage = $"Character '{name}' added";
    }

    public void AddItem(string name, string description, int value = 0)
    {
        if (!IsProjectOpen || _database == null) return;

        string id = Guid.NewGuid().ToString();
        var item = new ItemEntry { Id = id, Name = name, Description = description, Value = value };
        Items.Add(item);
        
        // TODO: Save actual InventoryItem object to database
        StatusMessage = $"Item '{name}' added";
    }

    public void AddQuest(string name, string description)
    {
        if (!IsProjectOpen || _database == null) return;

        string id = Guid.NewGuid().ToString();
        var quest = new QuestEntry { Id = id, Name = name, Description = description };
        Quests.Add(quest);
        
        // TODO: Save actual Quest object to database
        StatusMessage = $"Quest '{name}' added";
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}