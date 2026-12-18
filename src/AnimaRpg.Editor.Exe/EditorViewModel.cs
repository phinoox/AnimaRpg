using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using AnimaRpg.Editor;
using AnimaRpg.Editor.Models;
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

    public ProjectSettings? GetProjectSettings()
    {
        return _database?.Settings;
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