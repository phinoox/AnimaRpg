using Avalonia.Controls;

namespace AnimaRpg.Editor.Controls;

/// <summary>
/// Base class for workspace panels that need to communicate with their parent workspace.
/// </summary>
/// <typeparam name="TParent">The parent workspace control type.</typeparam>
public abstract class WorkspacePanel<TParent> : UserControl 
    where TParent : UserControl
{
    /// <summary>
    /// Reference to the parent workspace, set by the parent after InitializeComponent().
    /// Panels use this to call workspace methods (import, selection, etc.).
    /// </summary>
    public TParent? ParentWorkspace { get; set; }
}