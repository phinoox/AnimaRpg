using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AnimaRpg.Editor.Controls;

public partial class OutlinerPanel : UserControl
{
    public OutlinerPanel()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}