using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AnimaRpg.Editor.Controls.Dialogs;

public partial class NewFolderDialog : Window
{
    public string? FolderName { get; private set; }
    public bool IsConfirmed { get; private set; }

    public NewFolderDialog()
    {
        InitializeComponent();
    }

    private void OnCreateClick(object? sender, RoutedEventArgs e)
    {
        var textBox = this.FindControl<TextBox>("FolderNameTextBox");
        if (textBox != null && !string.IsNullOrWhiteSpace(textBox.Text))
        {
            FolderName = textBox.Text.Trim();
            IsConfirmed = true;
            Close();
        }
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        IsConfirmed = false;
        Close();
    }
}