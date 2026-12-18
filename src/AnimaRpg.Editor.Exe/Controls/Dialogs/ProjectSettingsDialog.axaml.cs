using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using AnimaRpg.Editor.Models;

namespace AnimaRpg.Editor.Controls;

public partial class ProjectSettingsDialog : Window
{
    private ProjectSettings? _settings;
    private bool _saved;

    public ProjectSettingsDialog(ProjectSettings? settings)
    {
        InitializeComponent();
        _settings = settings;
        _saved = false;

        if (_settings != null)
        {
            var nameTextBox = this.FindControl<TextBox>("NameTextBox");
            var descriptionTextBox = this.FindControl<TextBox>("DescriptionTextBox");
            var authorTextBox = this.FindControl<TextBox>("AuthorTextBox");
            var versionTextBox = this.FindControl<TextBox>("VersionTextBox");
            var createdTextBlock = this.FindControl<TextBlock>("CreatedTextBlock");
            var modifiedTextBlock = this.FindControl<TextBlock>("ModifiedTextBlock");

            if (nameTextBox != null) nameTextBox.Text = _settings.Name;
            if (descriptionTextBox != null) descriptionTextBox.Text = _settings.Description;
            if (authorTextBox != null) authorTextBox.Text = _settings.Author;
            if (versionTextBox != null) versionTextBox.Text = _settings.Version;
            if (createdTextBlock != null) createdTextBlock.Text = $"Created: {_settings.Created:yyyy-MM-dd HH:mm}";
            if (modifiedTextBlock != null) modifiedTextBlock.Text = $"Modified: {_settings.Modified:yyyy-MM-dd HH:mm}";
        }
    }

    public bool IsSaved => _saved;

    public ProjectSettings? GetUpdatedSettings()
    {
        if (!_saved || _settings == null) return null;

        var nameTextBox = this.FindControl<TextBox>("NameTextBox");
        var descriptionTextBox = this.FindControl<TextBox>("DescriptionTextBox");
        var authorTextBox = this.FindControl<TextBox>("AuthorTextBox");

        if (nameTextBox != null) _settings.Name = nameTextBox.Text;
        if (descriptionTextBox != null) _settings.Description = descriptionTextBox.Text;
        if (authorTextBox != null) _settings.Author = authorTextBox.Text;

        return _settings;
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        var nameTextBox = this.FindControl<TextBox>("NameTextBox");
        
        if (nameTextBox == null || string.IsNullOrWhiteSpace(nameTextBox.Text))
        {
            // Simple validation - could add a message dialog
            return;
        }

        _saved = true;
        Close();
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        _saved = false;
        Close();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}