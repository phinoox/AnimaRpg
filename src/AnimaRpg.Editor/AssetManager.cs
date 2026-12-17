using System.IO;
using System.Text.Json;
using AnimaRpg.Editor.Models;

namespace AnimaRpg.Editor;

/// <summary>
/// Manages asset manifest and imports.
/// </summary>
public class AssetManager
{
    private readonly string _projectPath;
    private readonly string _manifestPath;
    private AssetManifest _manifest;

    public AssetManifest Manifest => _manifest;

    public AssetManager(string projectPath)
    {
        _projectPath = projectPath;
        _manifestPath = Path.Combine(projectPath, "assets.json");
        _manifest = LoadManifest();
    }

    public void ImportAsset(string filePath, AssetType type, string? name = null)
    {
        // Get absolute path relative to project
        string relativePath = Path.GetRelativePath(_projectPath, filePath);
        
        var entry = new AssetEntry
        {
            Id = Guid.NewGuid(),
            Name = name ?? Path.GetFileNameWithoutExtension(filePath),
            FilePath = relativePath,
            Type = type
        };

        _manifest.Assets.Add(entry);
        SaveManifest();
    }

    public void RemoveAsset(Guid id)
    {
        _manifest.Assets.RemoveAll(a => a.Id == id);
        SaveManifest();
    }

    public AssetEntry? GetAsset(Guid id)
    {
        return _manifest.Assets.FirstOrDefault(a => a.Id == id);
    }

    public List<AssetEntry> GetAssetsByType(AssetType type)
    {
        return _manifest.Assets.Where(a => a.Type == type).ToList();
    }

    public string GetAssetFullPath(Guid id)
    {
        var asset = GetAsset(id);
        if (asset == null) throw new ArgumentException($"Asset {id} not found");
        return Path.Combine(_projectPath, asset.FilePath);
    }

    private void SaveManifest()
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(_manifest, options);
        File.WriteAllText(_manifestPath, json);
    }

    private AssetManifest LoadManifest()
    {
        if (File.Exists(_manifestPath))
        {
            try
            {
                string json = File.ReadAllText(_manifestPath);
                return JsonSerializer.Deserialize<AssetManifest>(json) ?? new AssetManifest();
            }
            catch
            {
                return new AssetManifest();
            }
        }
        return new AssetManifest();
    }
}