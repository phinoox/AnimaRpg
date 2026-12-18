using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using AnimaRpg.Editor;
using AnimaRpg.Editor.Models;
using AnimaRpg.GameSystems;

namespace AnimaRpg.Editor.Controls.DataTypes;

public partial class ItemEditor : UserControl, IDataEditor
{
    private EditorViewModel? _viewModel;
    private BasicItem? _currentItem;
    private bool _isEditing;

    public string DisplayName => "Items";
    public string Icon => "📦";

    public ItemEditor()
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

        var itemList = this.FindControl<ListBox>("ItemList");
        if (itemList == null) return;

        itemList.Items.Clear();
        foreach (var entry in _viewModel.Items)
        {
            itemList.Items.Add(entry);
        }
    }

    public void ClearSelection()
    {
        _currentItem = null;
        _isEditing = false;

        var itemNameTextBox = this.FindControl<TextBox>("ItemNameTextBox");
        var itemDescriptionTextBox = this.FindControl<TextBox>("ItemDescriptionTextBox");
        var previewText = this.FindControl<TextBlock>("PreviewText");

        if (itemNameTextBox != null) itemNameTextBox.Text = string.Empty;
        if (itemDescriptionTextBox != null) itemDescriptionTextBox.Text = string.Empty;
        if (previewText != null) previewText.Text = "Select an item to preview";

        SetFormEnabled(false);
    }

    public Control GetControl() => this;

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void OnItemSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        var itemList = this.FindControl<ListBox>("ItemList");
        if (itemList?.SelectedItem is not ItemEntry entry) return;

        LoadItem(entry.Id);
    }

    private void LoadItem(string id)
    {
        _currentItem = _viewModel?.Database?.GetItem(id);

        var itemNameTextBox = this.FindControl<TextBox>("ItemNameTextBox");
        var itemDescriptionTextBox = this.FindControl<TextBox>("ItemDescriptionTextBox");
        var itemValueTextBox = this.FindControl<TextBox>("ItemValueTextBox");
        var itemRarityComboBox = this.FindControl<ComboBox>("ItemRarityComboBox");
        var itemStackSizeTextBox = this.FindControl<TextBox>("ItemStackSizeTextBox");
        var itemMaxStackTextBox = this.FindControl<TextBox>("ItemMaxStackTextBox");
        var itemEquippableCheckBox = this.FindControl<CheckBox>("ItemEquippableCheckBox");
        var itemEquipSlotComboBox = this.FindControl<ComboBox>("ItemEquipSlotComboBox");
        var previewText = this.FindControl<TextBlock>("PreviewText");

        if (_currentItem != null)
        {
            if (itemNameTextBox != null) itemNameTextBox.Text = _currentItem.Name;
            if (itemDescriptionTextBox != null) itemDescriptionTextBox.Text = _currentItem.Description;
            if (itemValueTextBox != null) itemValueTextBox.Text = _currentItem.Value.ToString();
            if (itemStackSizeTextBox != null) itemStackSizeTextBox.Text = _currentItem.StackSize.ToString();
            if (itemMaxStackTextBox != null) itemMaxStackTextBox.Text = _currentItem.MaxStackSize.ToString();
            if (itemEquippableCheckBox != null) itemEquippableCheckBox.IsChecked = _currentItem.IsEquippable;

            if (itemRarityComboBox != null)
            {
                itemRarityComboBox.SelectedIndex = (int)_currentItem.Rarity;
            }

            if (itemEquipSlotComboBox != null)
            {
                itemEquipSlotComboBox.SelectedIndex = _currentItem.EquipSlot.HasValue 
                    ? (int)_currentItem.EquipSlot.Value 
                    : -1;
            }

            if (previewText != null) previewText.Text = $"Editing: {_currentItem.Name}";
        }
        else
        {
            if (itemNameTextBox != null) itemNameTextBox.Text = string.Empty;
            if (previewText != null) previewText.Text = "Item not found";
        }

        _isEditing = false;
        SetFormEnabled(false);
    }

    private void SetFormEnabled(bool enabled)
    {
        var editButton = this.FindControl<Button>("EditButton");
        var saveButton = this.FindControl<Button>("SaveButton");
        var deleteButton = this.FindControl<Button>("DeleteButton");

        var itemNameTextBox = this.FindControl<TextBox>("ItemNameTextBox");
        var itemDescriptionTextBox = this.FindControl<TextBox>("ItemDescriptionTextBox");
        var itemValueTextBox = this.FindControl<TextBox>("ItemValueTextBox");
        var itemRarityComboBox = this.FindControl<ComboBox>("ItemRarityComboBox");
        var itemStackSizeTextBox = this.FindControl<TextBox>("ItemStackSizeTextBox");
        var itemMaxStackTextBox = this.FindControl<TextBox>("ItemMaxStackTextBox");
        var itemEquippableCheckBox = this.FindControl<CheckBox>("ItemEquippableCheckBox");
        var itemEquipSlotComboBox = this.FindControl<ComboBox>("ItemEquipSlotComboBox");

        if (editButton != null) editButton.IsEnabled = _currentItem != null && !_isEditing;
        if (saveButton != null) saveButton.IsEnabled = _isEditing;
        if (deleteButton != null) deleteButton.IsEnabled = _currentItem != null && !_isEditing;

        if (itemNameTextBox != null) itemNameTextBox.IsEnabled = _isEditing;
        if (itemDescriptionTextBox != null) itemDescriptionTextBox.IsEnabled = _isEditing;
        if (itemValueTextBox != null) itemValueTextBox.IsEnabled = _isEditing;
        if (itemRarityComboBox != null) itemRarityComboBox.IsEnabled = _isEditing;
        if (itemStackSizeTextBox != null) itemStackSizeTextBox.IsEnabled = _isEditing;
        if (itemMaxStackTextBox != null) itemMaxStackTextBox.IsEnabled = _isEditing;
        if (itemEquippableCheckBox != null) itemEquippableCheckBox.IsEnabled = _isEditing;
        if (itemEquipSlotComboBox != null) itemEquipSlotComboBox.IsEnabled = _isEditing;
    }

    private async void OnEditClick(object? sender, RoutedEventArgs e)
    {
        _isEditing = true;
        SetFormEnabled(true);
    }

    private async void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        if (_currentItem == null || _viewModel?.Database == null) return;

        var itemNameTextBox = this.FindControl<TextBox>("ItemNameTextBox");
        var itemDescriptionTextBox = this.FindControl<TextBox>("ItemDescriptionTextBox");
        var itemValueTextBox = this.FindControl<TextBox>("ItemValueTextBox");
        var itemRarityComboBox = this.FindControl<ComboBox>("ItemRarityComboBox");
        var itemStackSizeTextBox = this.FindControl<TextBox>("ItemStackSizeTextBox");
        var itemMaxStackTextBox = this.FindControl<TextBox>("ItemMaxStackTextBox");
        var itemEquippableCheckBox = this.FindControl<CheckBox>("ItemEquippableCheckBox");
        var itemEquipSlotComboBox = this.FindControl<ComboBox>("ItemEquipSlotComboBox");

        if (itemNameTextBox != null && !string.IsNullOrWhiteSpace(itemNameTextBox.Text))
            _currentItem.Name = itemNameTextBox.Text;
        if (itemDescriptionTextBox != null)
            _currentItem.Description = itemDescriptionTextBox.Text;
        if (itemValueTextBox != null && int.TryParse(itemValueTextBox.Text, out int value))
            _currentItem.Value = value;
        if (itemRarityComboBox != null && itemRarityComboBox.SelectedIndex >= 0)
            _currentItem.Rarity = (ItemRarity)itemRarityComboBox.SelectedIndex;
        if (itemStackSizeTextBox != null && int.TryParse(itemStackSizeTextBox.Text, out int stackSize))
            _currentItem.StackSize = stackSize;
        if (itemMaxStackTextBox != null && int.TryParse(itemMaxStackTextBox.Text, out int maxStack))
            _currentItem.MaxStackSize = maxStack;
        if (itemEquippableCheckBox != null)
            _currentItem.IsEquippable = itemEquippableCheckBox.IsChecked == true;
        if (itemEquipSlotComboBox != null && itemEquipSlotComboBox.SelectedIndex >= 0)
            _currentItem.EquipSlot = (EquipmentSlot)itemEquipSlotComboBox.SelectedIndex;

        _viewModel.Database.SaveItem(_currentItem);
        _viewModel.ReloadItems();
        LoadData();

        _isEditing = false;
        SetFormEnabled(false);
        _viewModel.StatusMessage = $"Item '{_currentItem.Name}' saved";
    }

    private async void OnDeleteClick(object? sender, RoutedEventArgs e)
    {
        if (_currentItem == null || _viewModel?.Database == null) return;

        var dialog = new ConfirmationDialog();
        dialog.SetContent("Delete Item", $"Are you sure you want to delete item '{_currentItem.Name}'?");

        var mainWindow = MainWindow.Instance;
        if (mainWindow != null)
        {
            await dialog.ShowDialog(mainWindow);
        }

        if (!dialog.IsConfirmed) return;

        _viewModel.Database.DeleteItem(_currentItem.Id);
        _viewModel.ReloadItems();

        _currentItem = null;
        LoadData();
        ClearSelection();
        _viewModel.StatusMessage = "Item deleted";
    }
}