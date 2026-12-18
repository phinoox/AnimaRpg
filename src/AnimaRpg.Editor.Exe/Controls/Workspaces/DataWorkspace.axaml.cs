using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using AnimaRpg.Editor;
using AnimaRpg.Editor.Controls.DataTypes;
using AnimaRpg.GameSystems;

namespace AnimaRpg.Editor.Controls;

public partial class DataWorkspace : UserControl
{
    private EditorViewModel? _viewModel;
    private string _currentDataType = "Character";
    private readonly Dictionary<string, IDataEditor> _editors = new();

    public DataWorkspace()
    {
        InitializeComponent();
        InitializeEditors();
    }

    private void InitializeEditors()
    {
        _editors["Character"] = new CharacterEditor();
        _editors["Item"] = new ItemEditor();
        _editors["Quest"] = new QuestEditor();
    }

    public void SetViewModel(EditorViewModel viewModel)
    {
        _viewModel = viewModel;

        // Subscribe to project events
        _viewModel.ProjectOpened += OnProjectOpened;
        _viewModel.ProjectClosed += OnProjectClosed;

        // Set view model on all editors
        foreach (var editor in _editors.Values)
        {
            editor.SetViewModel(viewModel);
        }

        // Ensure dropdown has Characters selected by default
        var comboBox = this.FindControl<ComboBox>("DataTypeComboBox");
        if (comboBox != null && comboBox.SelectedIndex < 0)
        {
            comboBox.SelectedIndex = 0; // Select "Characters"
        }

        // Initialize if project is already open
        if (_viewModel.IsProjectOpen)
        {
            _viewModel.ReloadCharacters();
            LoadDataForCurrentType();
        }
    }

    private void OnProjectOpened(object? sender, EventArgs e)
    {
        _viewModel?.ReloadCharacters();
        LoadDataForCurrentType();
    }

    private void OnProjectClosed(object? sender, EventArgs e)
    {
        foreach (var editor in _editors.Values)
        {
            editor.ClearSelection();
        }
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void OnDataTypeChanged(object? sender, SelectionChangedEventArgs e)
    {
        var comboBox = this.FindControl<ComboBox>("DataTypeComboBox");
        if (comboBox?.SelectedItem is not ComboBoxItem item) return;

        _currentDataType = item.Tag?.ToString() ?? "Character";
        LoadDataForCurrentType();
    }

    private void LoadDataForCurrentType()
    {
        if (!_editors.TryGetValue(_currentDataType, out var editor)) return;

        // Set the editor content
        var editorContent = this.FindControl<ContentControl>("EditorContent");
        if (editorContent != null)
        {
            editorContent.Content = editor.GetControl();
        }

        // Load data for this editor
        editor.LoadData();
    }

    private async void OnNewItemClick(object? sender, RoutedEventArgs e)
    {
        if (_viewModel?.Database == null) return;

        switch (_currentDataType)
        {
            case "Character":
                await CreateNewCharacter();
                break;
            case "Item":
                await CreateNewItem();
                break;
            case "Quest":
                // TODO: Create new quest dialog
                break;
        }
    }

    private async System.Threading.Tasks.Task CreateNewCharacter()
    {
        if (_viewModel == null || _viewModel.Database == null) return;

        var dialog = new NewCharacterDialog();
        var mainWindow = MainWindow.Instance;
        if (mainWindow != null)
        {
            await dialog.ShowDialog(mainWindow);
        }

        if (dialog.IsCreated && !string.IsNullOrWhiteSpace(dialog.CharacterName))
        {
            var character = new NpcCharacter(dialog.CharacterName)
            {
                Id = Guid.NewGuid().ToString(),
                Description = dialog.Description
            };

            _viewModel.Database.SaveNpcCharacter(character);
            _viewModel.ReloadCharacters();
            LoadDataForCurrentType();
            _viewModel.StatusMessage = $"Character '{character.Name}' created";
        }
    }

    private async System.Threading.Tasks.Task CreateNewItem()
    {
        if (_viewModel == null || _viewModel.Database == null) return;

        var dialog = new NewItemDialog();
        var mainWindow = MainWindow.Instance;
        if (mainWindow != null)
        {
            await dialog.ShowDialog(mainWindow);
        }

        if (dialog.IsCreated && !string.IsNullOrWhiteSpace(dialog.ItemName))
        {
            var item = new BasicItem(dialog.ItemName)
            {
                Id = Guid.NewGuid().ToString(),
                Description = dialog.Description
            };

            _viewModel.Database.SaveItem(item);
            _viewModel.ReloadItems();
            LoadDataForCurrentType();
            _viewModel.StatusMessage = $"Item '{item.Name}' created";
        }
    }
}