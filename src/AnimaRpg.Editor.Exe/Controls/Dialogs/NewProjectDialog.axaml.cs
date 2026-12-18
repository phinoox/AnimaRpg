using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Platform.Storage;

namespace AnimaRpg.Editor.Controls;

public partial class NewProjectDialog : Window
{
    public string? ProjectName { get; private set; }
    public string? ProjectLocation { get; private set; }
    public bool IsCreated { get; private set; }

    public NewProjectDialog()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void OnCreateClick(object? sender, RoutedEventArgs e)
    {
        var nameTextBox = this.FindControl<TextBox>("ProjectNameTextBox");
        var locationTextBox = this.FindControl<TextBox>("ProjectLocationTextBox");

        if (nameTextBox != null && locationTextBox != null)
        {
            ProjectName = nameTextBox.Text?.Trim();
            ProjectLocation = locationTextBox.Text?.Trim();
            IsCreated = !string.IsNullOrWhiteSpace(ProjectName) && !string.IsNullOrWhiteSpace(ProjectLocation);
            Close();
        }
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        IsCreated = false;
        Close();
    }

    private async void OnBrowseLocationClick(object? sender, RoutedEventArgs e)
    {
        var folders = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Select Project Location",
            AllowMultiple = false
        });

        if (folders.Count > 0)
        {
            var locationTextBox = this.FindControl<TextBox>("ProjectLocationTextBox");
            if (locationTextBox != null)
            {
                locationTextBox.Text = folders[0].Path.LocalPath;
            }
        }
    }
}