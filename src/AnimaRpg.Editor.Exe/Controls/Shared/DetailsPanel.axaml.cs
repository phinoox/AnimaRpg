using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AnimaRpg.Editor.Controls;

public partial class DetailsPanel : UserControl
{
    public DetailsPanel()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}