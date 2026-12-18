using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AnimaRpg.Editor.Controls.DataTypes;

public partial class QuestEditor : UserControl, IDataEditor
{
    private EditorViewModel? _viewModel;

    public string DisplayName => "Quests";
    public string Icon => "📜";

    public QuestEditor()
    {
        InitializeComponent();
    }

    public void SetViewModel(EditorViewModel viewModel)
    {
        _viewModel = viewModel;
    }

    public void LoadData()
    {
        // TODO: Load quests from database
    }

    public void ClearSelection()
    {
        // Nothing to clear yet
    }

    public Control GetControl() => this;

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}