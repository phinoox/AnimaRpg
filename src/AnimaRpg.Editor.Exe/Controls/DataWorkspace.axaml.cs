using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AnimaRpg.Editor.Controls;

public partial class DataWorkspace : UserControl
{
    public DataWorkspace()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}