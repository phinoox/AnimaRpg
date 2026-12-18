using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using AnimaRpg.Editor;
using AnimaRpg.Editor.Models;
using AnimaRpg.GameSystems;

namespace AnimaRpg.Editor.Controls.DataTypes;

public partial class CharacterEditor : UserControl, IDataEditor
{
    private EditorViewModel? _viewModel;
    private NpcCharacter? _currentCharacter;
    private bool _isEditing;

    public string DisplayName => "Characters";
    public string Icon => "👤";

    public CharacterEditor()
    {
        InitializeComponent();
    }

    public void SetViewModel(EditorViewModel viewModel)
    {
        _viewModel = viewModel;
    }

    public void LoadData()
    {
        if (_viewModel == null) return;

        var characterList = this.FindControl<ListBox>("CharacterList");
        if (characterList == null) return;

        characterList.Items.Clear();
        foreach (var entry in _viewModel.Characters)
        {
            characterList.Items.Add(entry);
        }
    }

    public void ClearSelection()
    {
        _currentCharacter = null;
        _isEditing = false;

        var charNameTextBox = this.FindControl<TextBox>("CharNameTextBox");
        var charDescriptionTextBox = this.FindControl<TextBox>("CharDescriptionTextBox");
        var previewText = this.FindControl<TextBlock>("PreviewText");

        if (charNameTextBox != null) charNameTextBox.Text = string.Empty;
        if (charDescriptionTextBox != null) charDescriptionTextBox.Text = string.Empty;
        if (previewText != null) previewText.Text = "Select a character to preview";

        SetFormEnabled(false);
    }

    public Control GetControl() => this;

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void OnCharacterSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        var characterList = this.FindControl<ListBox>("CharacterList");
        if (characterList?.SelectedItem is not CharacterEntry entry) return;

        LoadCharacter(entry.Id);
    }

    private void LoadCharacter(string id)
    {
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
            if (charNameTextBox != null) charNameTextBox.Text = string.Empty;
            if (previewText != null) previewText.Text = "Character not found";
        }

        _isEditing = false;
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

    private async void OnEditClick(object? sender, RoutedEventArgs e)
    {
        _isEditing = true;
        SetFormEnabled(true);
    }

    private async void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        if (_currentCharacter == null || _viewModel?.Database == null) return;

        var charNameTextBox = this.FindControl<TextBox>("CharNameTextBox");
        var charDescriptionTextBox = this.FindControl<TextBox>("CharDescriptionTextBox");
        var charLevelTextBox = this.FindControl<TextBox>("CharLevelTextBox");
        var charMaxHealthTextBox = this.FindControl<TextBox>("CharMaxHealthTextBox");
        var charAttackTextBox = this.FindControl<TextBox>("CharAttackTextBox");
        var charDefenseTextBox = this.FindControl<TextBox>("CharDefenseTextBox");
        var charMagicTextBox = this.FindControl<TextBox>("CharMagicTextBox");
        var charSpeedTextBox = this.FindControl<TextBox>("CharSpeedTextBox");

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

        _viewModel.Database.SaveNpcCharacter(_currentCharacter);
        _viewModel.ReloadCharacters();
        LoadData();

        _isEditing = false;
        SetFormEnabled(false);
        _viewModel.StatusMessage = $"Character '{_currentCharacter.Name}' saved";
    }

    private async void OnDeleteClick(object? sender, RoutedEventArgs e)
    {
        if (_currentCharacter == null || _viewModel?.Database == null) return;

        var dialog = new ConfirmationDialog();
        dialog.SetContent("Delete Character", $"Are you sure you want to delete character '{_currentCharacter.Name}'?");

        var mainWindow = MainWindow.Instance;
        if (mainWindow != null)
        {
            await dialog.ShowDialog(mainWindow);
        }

        if (!dialog.IsConfirmed) return;

        _viewModel.Database.DeleteCharacter(_currentCharacter.Id);
        _viewModel.ReloadCharacters();

        _currentCharacter = null;
        LoadData();
        ClearSelection();
        _viewModel.StatusMessage = "Character deleted";
    }
}