using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using AnimaRpg.Editor;

namespace AnimaRpg.Editor;

/// <summary>
/// Main editor view model - manages project state and UI binding.
/// </summary>
public class EditorViewModel : INotifyPropertyChanged
{
    private ProjectDatabase? _database;
    private string _projectPath = string.Empty;
    private string _projectName = string.Empty;
    private bool _isProjectOpen;
    private string _statusMessage = "Ready";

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
            IsProjectOpen = true;
            LoadProjectData();
            StatusMessage = $"New project '{name}' created";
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
            IsProjectOpen = true;
            LoadProjectData();
            StatusMessage = $"Project '{ProjectName}' opened";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error opening project: {ex.Message}";
        }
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
        foreach (var charData in _database.GetAllCharacters())
        {
            Characters.Add(new CharacterEntry
            {
                Id = charData.Id,
                Name = charData.Name,
                Type = charData.Type
            });
            charactersNode.Children.Add(new OutlinerNode { Name = charData.Name, Type = "character" });
        }

        // Load items
        foreach (var itemData in _database.GetAllItems())
        {
            Items.Add(new ItemEntry
            {
                Id = itemData.Id,
                Name = itemData.Name,
                Type = itemData.Type
            });
            itemsNode.Children.Add(new OutlinerNode { Name = itemData.Name, Type = "item" });
        }

        // Load quests
        foreach (var questData in _database.GetAllQuests())
        {
            Quests.Add(new QuestEntry
            {
                Id = questData.Id,
                Name = questData.Name,
                Description = questData.Description
            });
            questsNode.Children.Add(new OutlinerNode { Name = questData.Name, Type = "quest" });
        }

        // Load dialogues
        foreach (var dialogueData in _database.GetAllDialogues())
        {
            Dialogues.Add(new DialogueEntry
            {
                Id = dialogueData.Id,
                Name = dialogueData.Name
            });
            dialoguesNode.Children.Add(new OutlinerNode { Name = dialogueData.Name, Type = "dialogue" });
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
            _database.SaveProject();
            StatusMessage = "Project saved";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error saving project: {ex.Message}";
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
    }

    // Add new entries
    public void AddCharacter(string name, string type = "HeroCharacter")
    {
        if (!IsProjectOpen || _database == null) return;

        string id = Guid.NewGuid().ToString();
        var character = new CharacterEntry { Id = id, Name = name, Type = type };
        Characters.Add(character);
        _database.SaveCharacter(id, name, type, "{}");
        StatusMessage = $"Character '{name}' added";
    }

    public void AddItem(string name, string description, int value = 0)
    {
        if (!IsProjectOpen || _database == null) return;

        string id = Guid.NewGuid().ToString();
        var item = new ItemEntry { Id = id, Name = name, Description = description, Value = value };
        Items.Add(item);
        _database.SaveItem(id, name, "HealthPotion", "{}");
        StatusMessage = $"Item '{name}' added";
    }

    public void AddQuest(string name, string description)
    {
        if (!IsProjectOpen || _database == null) return;

        string id = Guid.NewGuid().ToString();
        var quest = new QuestEntry { Id = id, Name = name, Description = description };
        Quests.Add(quest);
        _database.SaveQuest(id, name, description, "{}");
        StatusMessage = $"Quest '{name}' added";
    }

    public void AddDialogue(string name)
    {
        if (!IsProjectOpen || _database == null) return;

        string id = Guid.NewGuid().ToString();
        var dialogue = new DialogueEntry { Id = id, Name = name };
        Dialogues.Add(dialogue);
        _database.SaveDialogue(id, name, "{}");
        StatusMessage = $"Dialogue '{name}' added";
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}