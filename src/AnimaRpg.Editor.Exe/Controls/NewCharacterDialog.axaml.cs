using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AnimaRpg.Editor.Controls;

public partial class NewCharacterDialog : Window
{
    public bool IsCreated { get; private set; }
    public string CharacterName { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    public NewCharacterDialog()
    {
        InitializeComponent();
    }

    private void OnCreateClick(object? sender, RoutedEventArgs e)
    {
        var nameTextBox = this.FindControl<TextBox>("NameTextBox");
        var descriptionTextBox = this.FindControl<TextBox>("DescriptionTextBox");

        if (nameTextBox != null) CharacterName = nameTextBox.Text ?? string.Empty;
        if (descriptionTextBox != null) Description = descriptionTextBox.Text ?? string.Empty;

        IsCreated = !string.IsNullOrWhiteSpace(CharacterName);
        Close();
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        IsCreated = false;
        Close();
    }
}