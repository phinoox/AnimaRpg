namespace AnimaRpg.Editor.Services;

/// <summary>
/// General-purpose asset import service using strategy pattern.
/// Routes files to appropriate import strategies based on type.
/// </summary>
public class AssetImportService
{
    private readonly List<IAssetImportStrategy> _strategies = new();

    public AssetImportService()
    {
        // Register built-in strategies
        RegisterStrategy(new TextureImportStrategy());
        // TODO: Register audio strategy when implemented
    }

    /// <summary>
    /// Register a new import strategy.
    /// </summary>
    public void RegisterStrategy(IAssetImportStrategy strategy)
    {
        _strategies.Add(strategy);
    }

    /// <summary>
    /// Find the appropriate strategy for a file.
    /// </summary>
    public IAssetImportStrategy? GetStrategyForFile(string filePath)
    {
        return _strategies.FirstOrDefault(s => s.CanImport(filePath));
    }

    /// <summary>
    /// Import a file using the appropriate strategy.
    /// </summary>
    public async Task<ImportResult> ImportAsync(
        string filePath,
        string projectPath,
        AssetManager assetManager,
        IProgress<double>? progress = null)
    {
        var strategy = GetStrategyForFile(filePath);
        if (strategy == null)
        {
            return new ImportResult
            {
                Success = false,
                ErrorMessage = $"No import strategy found for file: {filePath}"
            };
        }

        return await strategy.ImportAsync(filePath, projectPath, assetManager, progress);
    }

    /// <summary>
    /// Check if a file can be imported.
    /// </summary>
    public bool CanImport(string filePath)
    {
        return GetStrategyForFile(filePath) != null;
    }

    /// <summary>
    /// Get all supported file extensions.
    /// </summary>
    public IReadOnlyList<string> GetSupportedExtensions()
    {
        return _strategies.SelectMany(s => s.SupportedExtensions).Distinct().ToList();
    }
}