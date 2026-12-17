using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace AnimaRpg.Editor.Controls;

public partial class ViewportPanel : UserControl
{
    private EditorViewModel? _viewModel;

    public ViewportPanel()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public void SetViewModel(EditorViewModel viewModel)
    {
        _viewModel = viewModel;
        DataContext = viewModel;
    }

    private void OnAddItemClick(object? sender, RoutedEventArgs e)
    {
        _viewModel?.AddItem("New Item", "Item description", 10);
    }

    private void OnAddQuestClick(object? sender, RoutedEventArgs e)
    {
        _viewModel?.AddQuest("New Quest", "Quest description");
    }

    private void OnAddDialogueClick(object? sender, RoutedEventArgs e)
    {
        _viewModel?.AddDialogue("New Dialogue");
    }
}