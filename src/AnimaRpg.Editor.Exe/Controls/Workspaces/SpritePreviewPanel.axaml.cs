using Avalonia.Input;
using Avalonia.Markup.Xaml;

namespace AnimaRpg.Editor.Controls.Workspaces;

public partial class SpritePreviewPanel : WorkspacePanel<SpriteWorkspace>
{
    public SpritePreviewPanel()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void OnCanvasDragOver(object? sender, DragEventArgs e)
    {
        ParentWorkspace?.OnCanvasDragOver(sender, e);
    }

    private void OnCanvasDrop(object? sender, DragEventArgs e)
    {
        ParentWorkspace?.OnCanvasDrop(sender, e);
    }
}