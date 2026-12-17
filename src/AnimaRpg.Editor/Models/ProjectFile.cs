namespace AnimaRpg.Editor.Models;

/// <summary>
/// Root container for the .agame project file.
/// </summary>
public class ProjectFile
{
    public ProjectSettings Settings { get; set; } = new();
    public ProjectData Data { get; set; } = new();
}