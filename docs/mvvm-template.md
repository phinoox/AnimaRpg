# MVVM Template for AnimaRpg Workspaces

This document shows the MVVM pattern using CommunityToolkit.Mvvm for Avalonia workspaces.

## ViewModel Pattern

```csharp
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

public partial class MyWorkspaceViewModel : ObservableObject
{
    // Observable collections
    [ObservableProperty]
    private ObservableCollection<ItemType> items = new();

    // Observable properties
    [ObservableProperty]
    private ItemType? selectedItem;

    [ObservableProperty]
    private string itemName = string.Empty;

    [ObservableProperty]
    private bool isEditingEnabled;

    [ObservableProperty]
    private string statusMessage = "Ready";

    // Computed properties
    public bool CanSave => IsEditingEnabled && SelectedItem != null;

    // Property changed callbacks
    partial void OnSelectedItemChanged(ItemType? value)
    {
        if (value != null)
        {
            ItemName = value.Name;
            // Load other properties...
        }
        else
        {
            ClearProperties();
        }
    }

    partial void OnIsEditingEnabledChanged(bool value)
    {
        OnPropertyChanged(nameof(CanSave));
    }

    // Commands
    [RelayCommand]
    private void Edit()
    {
        IsEditingEnabled = true;
        StatusMessage = "Editing enabled";
    }

    [RelayCommand]
    private void Save()
    {
        if (SelectedItem == null) return;

        SelectedItem.Name = ItemName;
        IsEditingEnabled = false;
        StatusMessage = $"Saved '{SelectedItem.Name}'";
    }

    private void ClearProperties()
    {
        ItemName = string.Empty;
        // Clear other properties...
    }
}
```

## XAML Binding Pattern

```xml
<UserControl xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:vm="using:AnimaRpg.Editor.Controls.Workspaces">

    <Grid ColumnDefinitions="200,*">
        <!-- List with binding -->
        <ListBox Grid.Column="0"
                 ItemsSource="{Binding Items}"
                 SelectedItem="{Binding SelectedItem}" />

        <!-- Properties panel with bindings -->
        <StackPanel Grid.Column="1" Spacing="10">
            <TextBox Text="{Binding ItemName}" 
                     IsEnabled="{Binding IsEditingEnabled}" />

            <StackPanel Orientation="Horizontal" Spacing="10">
                <Button Content="Edit" Command="{Binding EditCommand}" />
                <Button Content="Save" Command="{Binding SaveCommand}"
                        IsEnabled="{Binding CanSave}" />
            </StackPanel>

            <TextBlock Text="{Binding StatusMessage}" />
        </StackPanel>
    </Grid>
</UserControl>
```

## Code-Behind Pattern

```csharp
public partial class MyWorkspace : UserControl
{
    private readonly MyWorkspaceViewModel _vm = new();

    public MyWorkspace()
    {
        InitializeComponent();
        DataContext = _vm;
    }

    public void SetViewModel(EditorViewModel editorVm)
    {
        // Wire up external dependencies
        editorVm.ProjectOpened += (s, e) => LoadData();
    }

    private void LoadData()
    {
        // Populate _vm.Items collection
        _vm.Items.Clear();
        foreach (var item in GetItemsFromSource())
        {
            _vm.Items.Add(item);
        }
    }
}
```

## Key Benefits

1. **No FindControl<T>()** - All UI state via bindings
2. **Compile-time safety** - Typos caught at build time
3. **Testable** - ViewModel logic separate from UI
4. **Less code** - No manual INPC, no event wiring
5. **Consistent** - Same pattern across all workspaces

## Migration Checklist

- [ ] Create ViewModel class with `[ObservableProperty]` fields
- [ ] Set `DataContext = _vm` in constructor
- [ ] Replace `FindControl<T>()` with `{Binding PropertyName}`
- [ ] Replace `Click="Handler"` with `Command="{Binding CommandName}"`
- [ ] Remove old event handlers
- [ ] Remove manual enable/disable logic (use `IsEnabled="{Binding ...}"`)