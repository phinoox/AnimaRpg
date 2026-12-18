using Avalonia.Controls;

namespace AnimaRpg.Editor.Controls.DataTypes;

/// <summary>
/// Base interface for data type editors in the Data workspace.
/// </summary>
public interface IDataEditor
{
    /// <summary>
    /// The display name for this data type.
    /// </summary>
    string DisplayName { get; }

    /// <summary>
    /// The icon for this data type.
    /// </summary>
    string Icon { get; }

    /// <summary>
    /// Initialize the editor with the view model.
    /// </summary>
    void SetViewModel(EditorViewModel viewModel);

    /// <summary>
    /// Load data for this type.
    /// </summary>
    void LoadData();

    /// <summary>
    /// Clear any selection or form state.
    /// </summary>
    void ClearSelection();

    /// <summary>
    /// Get the control that will be displayed in the workspace.
    /// </summary>
    Control GetControl();
}