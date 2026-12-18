using AnimaRpg.Editor.Models;

namespace AnimaRpg.Editor.Services;

/// <summary>
/// Strategy for importing texture assets (images, sprites).
/// </summary>
public class TextureImportStrategy : IAssetImportStrategy
{
    private static readonly string[] SupportedFormats = { ".png", ".jpg", ".jpeg", ".bmp", ".gif" };

    public AssetCategory Category => AssetCategory.Texture;
    public IReadOnlyList<string> SupportedExtensions => SupportedFormats;

    public bool CanImport(string filePath)
    {
        var extension = Path.GetExtension(filePath).ToLowerInvariant();
        return SupportedExtensions.Contains(extension);
    }

    public Task<ImportResult> ImportAsync(
        string filePath,
        string projectPath,
        AssetManager assetManager,
        IProgress<double>? progress = null)
    {
        try
        {
            progress?.Report(0.1);

            // Validate file exists
            if (!File.Exists(filePath))
            {
                return Task.FromResult(new ImportResult
                {
                    Success = false,
                    ErrorMessage = $"File not found: {filePath}"
                });
            }

            progress?.Report(0.3);

            // Import as Sprite type
            var assetType = AssetType.Sprite;

            progress?.Report(0.5);

            // Import via asset manager (synchronous)
            assetManager.ImportAsset(filePath, assetType);

            progress?.Report(0.9);

            // Get the last imported asset ID
            var assets = assetManager.GetAssetsByType(assetType);
            var lastAsset = assets.LastOrDefault();

            return Task.FromResult(new ImportResult
            {
                Success = true,
                AssetId = lastAsset?.Id.ToString(),
                TargetPath = lastAsset?.FilePath
            });
        }
        catch (Exception ex)
        {
            return Task.FromResult(new ImportResult
            {
                Success = false,
                ErrorMessage = $"Import failed: {ex.Message}"
            });
        }
        finally
        {
            progress?.Report(1.0);
        }
    }

    public string GetTargetSubdirectory() => "sprites";
}