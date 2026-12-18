namespace AnimaRpg.Editor.Services;

/// <summary>
/// Result of an asset import operation.
/// </summary>
public record ImportResult
{
    public bool Success { get; init; }
    public string? AssetId { get; init; }
    public string? ErrorMessage { get; init; }
    public string? TargetPath { get; init; }
}

/// <summary>
/// Asset type categories for import strategy selection.
/// </summary>
public enum AssetCategory
{
    Texture,
    Audio,
    Data,
    Unknown
}

/// <summary>
/// Strategy interface for importing different asset types.
/// </summary>
public interface IAssetImportStrategy
{
    /// <summary>
    /// The category this strategy handles.
    /// </summary>
    AssetCategory Category { get; }

    /// <summary>
    /// File extensions this strategy supports (e.g., ".png", ".jpg").
    /// </summary>
    IReadOnlyList<string> SupportedExtensions { get; }

    /// <summary>
    /// Check if this strategy can handle the given file.
    /// </summary>
    bool CanImport(string filePath);

    /// <summary>
    /// Import the asset from the given file path.
    /// </summary>
    /// <param name="filePath">Source file path</param>
    /// <param name="projectPath">Project root directory</param>
    /// <param name="assetManager">Asset manager for registration</param>
    /// <param name="progress">Progress callback (0-1)</param>
    /// <returns>Import result</returns>
    Task<ImportResult> ImportAsync(
        string filePath,
        string projectPath,
        AssetManager assetManager,
        IProgress<double>? progress = null);

    /// <summary>
    /// Get the target subdirectory for this asset category.
    /// </summary>
    string GetTargetSubdirectory();
}