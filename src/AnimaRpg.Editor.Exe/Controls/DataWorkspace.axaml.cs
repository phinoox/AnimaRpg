using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using AnimaRpg.Editor;
using AnimaRpg.Editor.Models;
using AnimaRpg.GameSystems;

namespace AnimaRpg.Editor.Controls;

public partial class DataWorkspace : UserControl
{
    private EditorViewModel? _viewModel;
    private NpcCharacter? _currentCharacter;
    private bool _isEditing;

    public DataWorkspace()
    {
        InitializeComponent();
    }

    public void SetViewModel(EditorViewModel viewModel)
    {
        _viewModel = viewModel;

        // Subscribe to project events
        _viewModel.ProjectOpened += OnProjectOpened;
        _viewModel.ProjectClosed += OnProjectClosed;

        // Initialize if project is already open
        if (_viewModel.IsProjectOpen)
        {
            InitializeCharacters();
        }
    }

    private void OnProjectOpened(object? sender, EventArgs e)
    {
        // Reload characters from database into view model
        _viewModel?.ReloadCharacters();
        InitializeCharacters();
    }

    private void OnProjectClosed(object? sender, EventArgs e)
    {
        _currentCharacter = null;
        _isEditing = false;
        UpdateCharacterList();
        ClearForm();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void InitializeCharacters()
    {
        UpdateCharacterList();
    }

    private void UpdateCharacterList()
    {
        var characterListBox = this.FindControl<ListBox>("CharacterListBox");
        if (characterListBox == null) return;

        characterListBox.Items.Clear();

        if (_viewModel == null) return;

        foreach (var entry in _viewModel.Characters)
        {
            characterListBox.Items.Add(entry);
        }
    }

    private void OnCharacterSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        var characterListBox = this.FindControl<ListBox>("CharacterListBox");
        if (characterListBox?.SelectedItem is not CharacterEntry entry) return;

        LoadCharacter(entry.Id);
    }

    private void LoadCharacter(string id)
    {
        var characterListBox = this.FindControl<ListBox>("CharacterListBox");
        if (characterListBox?.SelectedItem is not CharacterEntry entry) return;

        // Load actual character from database
        _currentCharacter = _viewModel?.Database?.GetNpcCharacter(id);

        var charNameTextBox = this.FindControl<TextBox>("CharNameTextBox");
        var charDescriptionTextBox = this.FindControl<TextBox>("CharDescriptionTextBox");
        var charLevelTextBox = this.FindControl<TextBox>("CharLevelTextBox");
        var charMaxHealthTextBox = this.FindControl<TextBox>("CharMaxHealthTextBox");
        var charAttackTextBox = this.FindControl<TextBox>("CharAttackTextBox");
        var charDefenseTextBox = this.FindControl<TextBox>("CharDefenseTextBox");
        var charMagicTextBox = this.FindControl<TextBox>("CharMagicTextBox");
        var charSpeedTextBox = this.FindControl<TextBox>("CharSpeedTextBox");
        var previewText = this.FindControl<TextBlock>("PreviewText");

        if (_currentCharacter != null)
        {
            if (charNameTextBox != null) charNameTextBox.Text = _currentCharacter.Name;
            if (charDescriptionTextBox != null) charDescriptionTextBox.Text = _currentCharacter.Description;
            if (charLevelTextBox != null) charLevelTextBox.Text = _currentCharacter.Level.ToString();
            if (charMaxHealthTextBox != null) charMaxHealthTextBox.Text = _currentCharacter.MaxHealth.ToString();
            if (charAttackTextBox != null) charAttackTextBox.Text = _currentCharacter.Attack.ToString();
            if (charDefenseTextBox != null) charDefenseTextBox.Text = _currentCharacter.Defense.ToString();
            if (charMagicTextBox != null) charMagicTextBox.Text = _currentCharacter.Magic.ToString();
            if (charSpeedTextBox != null) charSpeedTextBox.Text = _currentCharacter.Speed.ToString();
            if (previewText != null) previewText.Text = $"Editing: {_currentCharacter.Name}";
        }
        else
        {
            // Fallback to entry data if character not found in database
            if (charNameTextBox != null) charNameTextBox.Text = entry.Name;
            if (previewText != null) previewText.Text = $"Editing: {entry.Name}";
        }

        // Reset edit mode
        _isEditing = false;
        SetFormEnabled(false);
    }

    private void ClearForm()
    {
        var charNameTextBox = this.FindControl<TextBox>("CharNameTextBox");
        var charDescriptionTextBox = this.FindControl<TextBox>("CharDescriptionTextBox");
        var previewText = this.FindControl<TextBlock>("PreviewText");

        if (charNameTextBox != null) charNameTextBox.Text = string.Empty;
        if (charDescriptionTextBox != null) charDescriptionTextBox.Text = string.Empty;
        if (previewText != null) previewText.Text = "Select a character to edit";

        SetFormEnabled(false);
    }

    private void SetFormEnabled(bool enabled)
    {
        var editButton = this.FindControl<Button>("EditButton");
        var saveButton = this.FindControl<Button>("SaveButton");
        var deleteButton = this.FindControl<Button>("DeleteButton");

        var charNameTextBox = this.FindControl<TextBox>("CharNameTextBox");
        var charDescriptionTextBox = this.FindControl<TextBox>("CharDescriptionTextBox");
        var charLevelTextBox = this.FindControl<TextBox>("CharLevelTextBox");
        var charMaxHealthTextBox = this.FindControl<TextBox>("CharMaxHealthTextBox");
        var charAttackTextBox = this.FindControl<TextBox>("CharAttackTextBox");
        var charDefenseTextBox = this.FindControl<TextBox>("CharDefenseTextBox");
        var charMagicTextBox = this.FindControl<TextBox>("CharMagicTextBox");
        var charSpeedTextBox = this.FindControl<TextBox>("CharSpeedTextBox");

        if (editButton != null) editButton.IsEnabled = _currentCharacter != null && !_isEditing;
        if (saveButton != null) saveButton.IsEnabled = _isEditing;
        if (deleteButton != null) deleteButton.IsEnabled = _currentCharacter != null && !_isEditing;

        if (charNameTextBox != null) charNameTextBox.IsEnabled = _isEditing;
        if (charDescriptionTextBox != null) charDescriptionTextBox.IsEnabled = _isEditing;
        if (charLevelTextBox != null) charLevelTextBox.IsEnabled = _isEditing;
        if (charMaxHealthTextBox != null) charMaxHealthTextBox.IsEnabled = _isEditing;
        if (charAttackTextBox != null) charAttackTextBox.IsEnabled = _isEditing;
        if (charDefenseTextBox != null) charDefenseTextBox.IsEnabled = _isEditing;
        if (charMagicTextBox != null) charMagicTextBox.IsEnabled = _isEditing;
        if (charSpeedTextBox != null) charSpeedTextBox.IsEnabled = _isEditing;
    }

    private async void OnNewCharacterClick(object? sender, RoutedEventArgs e)
    {
        if (_viewModel == null || _viewModel.Database == null) return;

        // Create a new character dialog
        var dialog = new NewCharacterDialog();
        var mainWindow = MainWindow.Instance;
        if (mainWindow != null)
        {
            await dialog.ShowDialog(mainWindow);
        }

        if (dialog.IsCreated && !string.IsNullOrWhiteSpace(dialog.CharacterName))
        {
            // Create new NpcCharacter
            var character = new NpcCharacter(dialog.CharacterName)
            {
                Id = Guid.NewGuid().ToString(),
                Description = dialog.Description
            };

            // Save to database
            _viewModel.Database.SaveNpcCharacter(character);

            // Reload characters from database to keep view model in sync
            _viewModel.ReloadCharacters();

            UpdateCharacterList();
            _viewModel.StatusMessage = $"Character '{character.Name}' created";
        }
    }

    private void OnEditClick(object? sender, RoutedEventArgs e)
    {
        _isEditing = true;
        SetFormEnabled(true);
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        if (_currentCharacter == null || _viewModel?.Database == null) return;

        // Gather form values
        var charNameTextBox = this.FindControl<TextBox>("CharNameTextBox");
        var charDescriptionTextBox = this.FindControl<TextBox>("CharDescriptionTextBox");
        var charLevelTextBox = this.FindControl<TextBox>("CharLevelTextBox");
        var charMaxHealthTextBox = this.FindControl<TextBox>("CharMaxHealthTextBox");
        var charAttackTextBox = this.FindControl<TextBox>("CharAttackTextBox");
        var charDefenseTextBox = this.FindControl<TextBox>("CharDefenseTextBox");
        var charMagicTextBox = this.FindControl<TextBox>("CharMagicTextBox");
        var charSpeedTextBox = this.FindControl<TextBox>("CharSpeedTextBox");

        // Update character
        if (charNameTextBox != null && !string.IsNullOrWhiteSpace(charNameTextBox.Text))
            _currentCharacter.Name = charNameTextBox.Text;
        if (charDescriptionTextBox != null)
            _currentCharacter.Description = charDescriptionTextBox.Text;
        if (charLevelTextBox != null && int.TryParse(charLevelTextBox.Text, out int level))
            _currentCharacter.Level = level;
        if (charMaxHealthTextBox != null && int.TryParse(charMaxHealthTextBox.Text, out int maxHealth))
            _currentCharacter.MaxHealth = maxHealth;
        if (charAttackTextBox != null && int.TryParse(charAttackTextBox.Text, out int attack))
            _currentCharacter.Attack = attack;
        if (charDefenseTextBox != null && int.TryParse(charDefenseTextBox.Text, out int defense))
            _currentCharacter.Defense = defense;
        if (charMagicTextBox != null && int.TryParse(charMagicTextBox.Text, out int magic))
            _currentCharacter.Magic = magic;
        if (charSpeedTextBox != null && int.TryParse(charSpeedTextBox.Text, out int speed))
            _currentCharacter.Speed = speed;

        // Save to database
        _viewModel.Database.SaveNpcCharacter(_currentCharacter);

        // Reload characters from database to keep view model in sync
        _viewModel.ReloadCharacters();

        _isEditing = false;
        SetFormEnabled(false);
        UpdateCharacterList();
        _viewModel.StatusMessage = $"Character '{_currentCharacter.Name}' saved";
    }

    private async void OnDeleteClick(object? sender, RoutedEventArgs e)
    {
        if (_currentCharacter == null || _viewModel?.Database == null) return;

        // Show confirmation dialog
        var dialog = new ConfirmationDialog();
        dialog.SetContent("Delete Character", $"Are you sure you want to delete character '{_currentCharacter.Name}'?");

        var mainWindow = MainWindow.Instance;
        if (mainWindow != null)
        {
            await dialog.ShowDialog(mainWindow);
        }

        if (!dialog.IsConfirmed) return;

        // Delete from database
        _viewModel.Database.DeleteCharacter(_currentCharacter.Id);

        // Reload characters from database to keep view model in sync
        _viewModel.ReloadCharacters();

        _currentCharacter = null;
        UpdateCharacterList();
        ClearForm();
        _viewModel.StatusMessage = "Character deleted";
    }
}