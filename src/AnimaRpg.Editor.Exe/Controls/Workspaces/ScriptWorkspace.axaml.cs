using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AnimaRpg.Editor.Controls;

public partial class ScriptWorkspace : UserControl
{
    public ScriptWorkspace()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}