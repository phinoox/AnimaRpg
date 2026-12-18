# Undo/Redo Quick Reference

## How It Works

### For Users
- **Ctrl+Z** or **Edit → Undo**: Revert last change
- **Ctrl+Y** or **Edit → Redo**: Reapply undone change
- **Auto-save**: Changes persist automatically after 5 seconds of idle time
- **Crash recovery**: If app crashes, you'll be offered to restore unsaved changes on restart

### For Developers

#### Adding a New Editable Action

1. **Create a command class** in `AnimaRpg.Editor/Commands/`:

```csharp
public class MyEntityEditCommand : EditorCommand
{
    private MyEntity _entity;
    private MyEntity _before;
    private MyEntity _after = null!;

    public MyEntityEditCommand(MyEntity entity)
    {
        _entity = entity;
        _before = Clone(entity);
    }

    public void CaptureAfterState()
    {
        _after = Clone(_entity);
    }

    public override string Description => $"Edit {entity.Name}";
    public override void Execute() => ApplyState(_after);
    public override void Undo() => ApplyState(_before);

    private void ApplyState(MyEntity state) { /* copy properties */ }
    private static MyEntity Clone(MyEntity source) { /* deep copy */ }
}
```

2. **Execute the command** in your workspace ViewModel:

```csharp
var command = new MyEntityEditCommand(entity);
// ... make changes to entity ...
command.CaptureAfterState();
UndoRedoManager.Execute(command);
AutoSaveManager?.NotifyChange();
```

3. **Add to journal** (for crash recovery):

In `UndoJournal.AddCommand()`, add serialization logic:

```csharp
else if (command is MyEntityEditCommand myCmd)
{
    entry.Data = new Dictionary<string, object>
    {
        ["EntityId"] = myCmd.GetBeforeState().Id,
        ["Before"] = myCmd.GetBeforeState(),
        ["After"] = myCmd.GetAfterState()
    };
}
```

4. **Add deserialization** in `EditorViewModel.DeserializeCommand()`:

```csharp
if (entry.CommandType == "MyEntityEditCommand")
{
    // Deserialize and reconstruct command
}
```

## Architecture Diagram

```
┌─────────────────────────────────────────────┐
│         User Action (edit field)             │
└──────────────────┬──────────────────────────┘
                   ↓
┌─────────────────────────────────────────────┐
│    Wrapper VM Setter                         │
│    (SpriteEditorViewModel.Name = "New")      │
└──────────────────┬──────────────────────────┘
                   ↓
┌─────────────────────────────────────────────┐
│    Domain Object Updated                     │
│    (AssetEntry.Name = "New")                 │
└──────────────────┬──────────────────────────┘
                   ↓
┌─────────────────────────────────────────────┐
│    Undo Command Created + Executed           │
│    (SpriteEditCommand captures before/after) │
└──────────────────┬──────────────────────────┘
                   ↓
┌─────────────────────────────────────────────┐
│    AutoSaveManager.NotifyChange()            │
│    (Starts 5-second debounce timer)          │
└──────────────────┬──────────────────────────┘
                   ↓
┌─────────────────────────────────────────────┐
│    Auto-Save Fires (after 5s idle)           │
│    • Save undo.journal to disk               │
│    • Save project.data.json to disk          │
│    • Status: "Auto-saved at HH:MM:SS"        │
└─────────────────────────────────────────────┘
```

## Key Files

| File | Purpose |
|------|---------|
| `EditorCommand.cs` | Abstract base for all undoable commands |
| `UndoRedoManager.cs` | Stack-based undo/redo stack manager |
| `UndoJournal.cs` | Persistent journal for crash recovery |
| `AutoSaveManager.cs` | Debounced auto-save with timer |
| `SpriteEditCommand.cs` | Concrete command for sprite edits |
| `AnimationEditCommand.cs` | Concrete command for animation edits |

## Common Patterns

### Property Change Handler with Undo

```csharp
partial void OnPropertyNameChanged(T value)
{
    if (SelectedEntity == null) return;

    var command = new EntityEditCommand(SelectedEntity);
    
    // Changes already applied via wrapper VM
    
    command.CaptureAfterState();
    UndoRedoManager?.Execute(command);
    AutoSaveManager?.NotifyChange();
    
    StatusMessage = $"Updated {SelectedEntity.Name}";
}
```

### Multi-Property Atomic Edit

```csharp
private void ApplyMultipleChanges()
{
    var command = new EntityEditCommand(entity);
    
    // Make multiple changes
    entity.Name = newName;
    entity.Width = newWidth;
    entity.Height = newHeight;
    
    // Single undo step for all changes
    command.CaptureAfterState();
    UndoRedoManager.Execute(command);
}
```

## Testing Undo/Redo

### Unit Test Example

```csharp
[Test]
public void Undo_RevertsSpriteName()
{
    // Arrange
    var sprite = new AssetEntry { Name = "Original" };
    var command = new SpriteEditCommand(sprite);
    
    // Act
    sprite.Name = "Changed";
    command.CaptureAfterState();
    command.Execute();
    command.Undo();
    
    // Assert
    Assert.AreEqual("Original", sprite.Name);
}
```

### Manual Testing Checklist

- [ ] Edit sprite name → Ctrl+Z → name reverts
- [ ] Edit sprite dimensions → Ctrl+Y → dimensions restored
- [ ] Edit animation → close app → reopen → recovery dialog appears
- [ ] Click "Recover" → changes restored
- [ ] Click "Discard" → changes lost, no dialog on next open

## Troubleshooting

### Undo doesn't work
- Check that `UndoRedoManager` is wired up in workspace
- Verify command is being executed (breakpoint in `Execute()`)
- Ensure `CaptureAfterState()` is called before `Execute()`

### Auto-save doesn't trigger
- Verify `NotifyChange()` is called after edits
- Check timer delay (should be 5 seconds)
- Look for exceptions in `AutoSaved` event handler

### Crash recovery doesn't show dialog
- Check if `undo.journal` file exists in project folder
- Verify `HasCrashRecoveryAvailable` returns true
- Ensure `CheckForCrashRecovery()` is called in `OpenProject()`

## Performance Notes

- **Journal size**: Limited to 32 commands (configurable)
- **Auto-save delay**: 5 seconds (configurable)
- **Memory usage**: Commands hold full entity snapshots (acceptable for typical sprite/animation data)
- **Disk I/O**: Auto-save writes entire project file (consider incremental saves for large projects)

## Future Improvements

1. **Incremental saves**: Only write changed entities instead of full project
2. **Command compression**: Deduplicate identical consecutive commands
3. **Selective recovery**: Let user choose which changes to recover
4. **Undo history UI**: Show list of recent actions in a panel
5. **Branching undo**: Support alternative edit paths (like Git branches)