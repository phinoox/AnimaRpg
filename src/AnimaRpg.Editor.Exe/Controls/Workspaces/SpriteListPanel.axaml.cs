using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace AnimaRpg.Editor.Controls.Workspaces;

public partial class SpriteListPanel : UserControl
{
    public SpriteWorkspace? ParentWorkspace { get; set; }

    public SpriteListPanel()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void OnImportClick(object? sender, RoutedEventArgs e)
    {
        ParentWorkspace?.OnImportClick(sender, e);
    }

    private void OnSpriteSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        ParentWorkspace?.OnSpriteSelectionChanged(sender, e);
    }
}