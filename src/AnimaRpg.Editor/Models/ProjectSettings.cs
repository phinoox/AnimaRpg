namespace AnimaRpg.Editor.Models;

/// <summary>
/// Project settings and metadata.
/// </summary>
public class ProjectSettings
{
    public string Name { get; set; } = string.Empty;
    public string Version { get; set; } = "1.0.0";
    public string Description { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public DateTime Created { get; set; } = DateTime.Now;
    public DateTime Modified { get; set; } = DateTime.Now;
    public string EngineVersion { get; set; } = "1.0";
}