using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Markup.Xaml;

namespace AnimaRpg.Editor.Controls.Workspaces;

public partial class SpritePreviewPanel : UserControl
{
    public SpriteWorkspace? ParentWorkspace { get; set; }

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