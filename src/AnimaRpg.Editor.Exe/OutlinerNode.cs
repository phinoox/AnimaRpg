using System.Collections.ObjectModel;

namespace AnimaRpg.Editor;

/// <summary>
/// Node in the project outliner tree.
/// </summary>
public class OutlinerNode
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // "category", "character", "item", etc
    public ObservableCollection<OutlinerNode> Children { get; } = new();
}