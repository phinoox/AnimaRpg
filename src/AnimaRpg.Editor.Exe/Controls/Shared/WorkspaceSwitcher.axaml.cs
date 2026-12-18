using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace AnimaRpg.Editor.Controls;

public partial class WorkspaceSwitcher : UserControl
{
    public event EventHandler<string>? WorkspaceChanged;

    public WorkspaceSwitcher()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void OnMapClick(object? sender, RoutedEventArgs e) => WorkspaceChanged?.Invoke(this, "Map");
    private void OnStoryClick(object? sender, RoutedEventArgs e) => WorkspaceChanged?.Invoke(this, "Story");
    private void OnDataClick(object? sender, RoutedEventArgs e) => WorkspaceChanged?.Invoke(this, "Data");
    private void OnScriptClick(object? sender, RoutedEventArgs e) => WorkspaceChanged?.Invoke(this, "Script");
}