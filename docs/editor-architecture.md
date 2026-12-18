# AnimaRpg Editor Architecture

## Overview

The AnimaRpg editor follows a layered MVVM architecture with clear separation between domain logic and UI concerns.

## Project Structure

```
AnimaRpg/
├── src/
│   ├── AnimaRpg.Editor/              # Domain library (no UI dependencies)
│   │   ├── Models/                   # Domain entities (AssetEntry, SpriteAnimation, etc.)
│   │   ├── Services/                 # AssetManager, ProjectDatabase, ImportService
│   │   ├── UndoRedo/                 # Undo/redo infrastructure
│   │   │   ├── EditorCommand.cs      # Abstract command base
│   │   │   ├── UndoRedoManager.cs    # Stack-based command manager
│   │   │   ├── UndoJournal.cs        # Persistent journal for crash recovery
│   │   │   └── AutoSaveManager.cs    # Debounced auto-save
│   │   └── Commands/                 # Concrete undoable commands
│   │       ├── SpriteEditCommand.cs
│   │       └── AnimationEditCommand.cs
│   │
│   └── AnimaRpg.Editor.Exe/          # Avalonia UI executable
│       ├── Controls/
│       │   ├── Workspaces/           # Workspace controls and ViewModels
│       │   │   ├── SpriteWorkspace*  # Main workspace control
│       │   │   ├── *Panel.axaml      # Extracted panel controls
│       │   │   ├── *EditorViewModel  # Wrapper VMs for entity editing
│       │   │   └── Converters/       # Value converters
│       │   ├── Dialogs/              # Modal dialogs
│       │   └── DataTypes/            # Data type editors (Character, Item, Quest)
│       ├── MainWindow*               # Application shell
│       └── EditorViewModel.cs        # Root ViewModel (coordinates workspaces)
```

## Key Architectural Patterns

### 1. **Workspace Panel Pattern**

Workspaces are decomposed into focused panel controls that communicate with their parent through a direct reference pattern:

```csharp
// Base class for panels that need parent communication
public abstract class WorkspacePanel<TParent> : UserControl 
    where TParent : UserControl
{
    public TParent? ParentWorkspace { get; set; }
}

// Panel implementation
public partial class SpriteListPanel : WorkspacePanel<SpriteWorkspace>
{
    private void OnImportClick(object? sender, RoutedEventArgs e)
    {
        ParentWorkspace?.OnImportClick(sender, e);
    }
}

// Parent sets reference after InitializeComponent()
var listPanel = this.FindControl<SpriteListPanel>("SpriteListPanel");
listPanel!.ParentWorkspace = this;
```

**Why:** Panels remain reusable and testable while maintaining access to workspace-level operations (import, save, etc.) without complex event routing.

### 2. **Entity Editor Wrapper ViewModels**

Instead of mirroring entity properties as flat fields on the workspace ViewModel, use wrapper ViewModels that hold references to the actual domain objects:

```csharp
// Wrapper VM for editing a sprite
public partial class SpriteEditorViewModel : ObservableObject
{
    private readonly AssetEntry _sprite;

    public SpriteEditorViewModel(AssetEntry sprite)
    {
        _sprite = sprite;
    }

    public string Name
    {
        get => _sprite.Name;
        set { _sprite.Name = value; OnPropertyChanged(); }
    }

    public int FormatIndex
    {
        get => (int)_sprite.Format;
        set { _sprite.Format = (SpriteFormat)value; OnPropertyChanged(); }
    }
}

// Workspace VM holds wrapper, not flat properties
public partial class SpriteWorkspaceViewModel : ObservableObject
{
    [ObservableProperty]
    private SpriteEditorViewModel? currentSprite;

    partial void OnSelectedSpriteChanged(AssetEntry? value)
    {
        CurrentSprite = value != null ? new SpriteEditorViewModel(value) : null;
    }
}
```

**Benefits:**
- ✅ No property duplication between VM and entity
- ✅ Type-safe bindings with compile-time checking
- ✅ Edits directly affect the domain object
- ✅ Easy to extend (add new fields only to wrapper VM)
- ✅ Clean separation: workspace coordinates, wrapper edits

**XAML binding:**
```xml
<TextBox Text="{Binding CurrentSprite.Name}" />
<ComboBox SelectedIndex="{Binding CurrentSprite.FormatIndex}" />
```

### 3. **Undo/Redo System**

#### Command Pattern
All editable actions implement `EditorCommand`:

```csharp
public abstract class EditorCommand
{
    public abstract string Description { get; }
    public abstract void Execute();
    public abstract void Undo();
}
```

#### Snapshot-Based Implementation
Commands capture before/after states for reliable undo:

```csharp
public class SpriteEditCommand : EditorCommand
{
    private AssetEntry _sprite;
    private AssetEntry _before;
    private AssetEntry _after = null!;

    public SpriteEditCommand(AssetEntry sprite)
    {
        _sprite = sprite;
        _before = Clone(sprite);
    }

    public void CaptureAfterState()
    {
        _after = Clone(_sprite);
    }

    public override void Execute() => ApplyState(_after);
    public override void Undo() => ApplyState(_before);
}
```

#### Stack Manager
```csharp
public class UndoRedoManager
{
    private readonly Stack<EditorCommand> _undoStack = new();
    private readonly Stack<EditorCommand> _redoStack = new();

    public void Execute(EditorCommand command)
    {
        command.Execute();
        _undoStack.Push(command);
        _redoStack.Clear(); // New action invalidates redo
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Undo() { /* pop from undo, call Undo(), push to redo */ }
    public void Redo() { /* pop from redo, call Execute(), push to undo */ }
}
```

**Usage in workspace:**
```csharp
// In OnSaveClick or property change handler
var command = new SpriteEditCommand(sprite);
command.CaptureAfterState();
undoRedoManager.Execute(command);
autoSaveManager.NotifyChange();
```

### 4. **Auto-Save with Crash Recovery**

#### Debounced Auto-Save
```csharp
public class AutoSaveManager
{
    private System.Timers.Timer? _timer;
    private bool _hasUnsavedChanges;

    public void NotifyChange()
    {
        _hasUnsavedChanges = true;
        ResetTimer(); // Restart 5-second timer
    }

    private async Task AutoSaveAsync()
    {
        await _journal.SaveAsync();      // Persist undo journal
        await _saveAction();              // Save project data
        AutoSaved?.Invoke(this, EventArgs.Empty);
    }
}
```

#### Persistent Undo Journal
- Stores last 32 commands in `undo.journal` file
- JSON Lines format (one command per line)
- Survives crashes for state recovery

```json
{"id":"...","type":"SpriteEditCommand","timestamp":"2026-12-19T14:30:00Z","data":{"SpriteId":"...","Before":{...},"After":{...}}}
```

#### Crash Recovery Flow
1. On project open, check if `undo.journal` exists
2. If yes, show recovery dialog with timestamp
3. User chooses "Recover" → replay commands to reconstruct state
4. User chooses "Discard" → delete journal

### 5. **Live Editing Model**

No explicit Edit/Save buttons. All changes apply immediately:

- **Property changes** → wrapper VM updates domain object directly
- **Auto-save** → debounced 5-second persistence
- **Undo/redo** → Ctrl+Z / Ctrl+Y or Edit menu
- **Status bar** → shows "Auto-saved at HH:MM:SS" after each save

This matches modern editor UX (Unity, Figma, Notion) where undo/redo provides the safety net.

### 6. **Service Dependencies**

#### Centralized Services (Singleton-like)
Services live on `EditorViewModel` and are injected into workspaces:

```csharp
public class EditorViewModel
{
    public ProjectDatabase? Database { get; private set; }
    public AssetManager? AssetManager { get; private set; }
    public UndoRedoManager UndoRedoManager { get; } = new();
    public AutoSaveManager? AutoSaveManager { get; private set; }
}

// Workspace receives via SetViewModel()
public void SetViewModel(EditorViewModel viewModel)
{
    _viewModel = viewModel;
    _vm.UndoRedoManager = viewModel.UndoRedoManager;
}
```

**Why not DI container?** Keep it simple. The editor has few services, and manual wiring is clearer than configuring a DI framework.

### 7. **Global Resources**

Converters and shared resources register at application level:

```xml
<!-- App.axaml -->
<Application.Resources>
    <cv:StringToBoolConverter x:Key="StringToBoolConverter" />
    <cv:IntToBoolConverter x:Key="IntToBoolConverter" />
    <cv:StringToIntConverter x:Key="StringToIntConverter" />
</Application.Resources>
```

Any control can use `{StaticResource StringToBoolConverter}` without local declarations.

### 8. **View Mode Auto-Switching**

Tabs automatically switch preview view modes:

```csharp
partial void OnSelectedTabChanged(int value)
{
    switch (value)
    {
        case 1: // Animation tab
            ViewMode = "Animation";
            break;
        default: // Properties, Info, Atlas
            ViewMode = "Full";
            break;
    }
}
```

XAML binds TabControl to `SelectedTab`, triggering automatic view mode changes.

## Data Flow Summary

```
User Action (edit field)
    ↓
Wrapper VM setter (SpriteEditorViewModel.Name)
    ↓
Domain Object updated (AssetEntry.Name)
    ↓
Undo Command created + executed
    ↓
AutoSaveManager.NotifyChange()
    ↓
5-second debounce timer starts
    ↓
Auto-save fires:
  - Save journal to disk
  - Save project to disk
  - Status bar: "Auto-saved at HH:MM:SS"
```

## Testing Strategy

- **Domain models**: Unit testable (no UI dependencies)
- **Commands**: Testable in isolation (Execute/Undo/Redo)
- **Wrapper VMs**: Testable with mock entities
- **Panels**: Require Avalonia test infrastructure
- **Integration**: Manual testing via running app

## Future Enhancements

1. **Crash recovery for animations**: Add JSON serialization for `SpriteAnimation`
2. **Map editor undo/redo**: Create `TilePlacementCommand`
3. **Data editor undo/redo**: Create `ItemEditCommand`, `CharacterEditCommand`
4. **Export system**: Build self-contained executable from project
5. **Plugin system**: Allow custom asset importers and exporters

## References

- [MVVM Pattern](https://learn.microsoft.com/en-us/dotnet/architecture/maui/mvvm)
- [Command Pattern](https://refactoring.guru/design-patterns/command)
- [Avalonia MVVM](https://docs.avaloniaui.net/docs/basics/data-binding/viewmodels)
- [CommunityToolkit.Mvvm](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/)