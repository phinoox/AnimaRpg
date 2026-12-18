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
        
        // Ensure default folders exist
        EnsureDefaultFolders();
    }

    private void EnsureDefaultFolders()
    {
        var defaultFolders = new[] { "Sprites", "Spritesheets", "Atlas" };
        var existingNames = _manifest.Folders.Select(f => f.Name).ToHashSet();
        
        bool changed = false;
        foreach (var folderName in defaultFolders)
        {
            if (!existingNames.Contains(folderName))
            {
                _manifest.Folders.Add(new FolderInfo
                {
                    Id = Guid.NewGuid(),
                    Name = folderName
                });
                changed = true;
            }
        }
        
        if (changed)
        {
            SaveManifest();
        }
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

    public void UpdateAsset(AssetEntry updatedAsset)
    {
        var index = _manifest.Assets.FindIndex(a => a.Id == updatedAsset.Id);
        if (index >= 0)
        {
            _manifest.Assets[index] = updatedAsset;
            SaveManifest();
        }
    }

    // Folder management
    public FolderInfo CreateFolder(string name, string? description = null)
    {
        var folder = new FolderInfo
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = description
        };
        _manifest.Folders.Add(folder);
        SaveManifest();
        return folder;
    }

    public void RenameFolder(Guid folderId, string newName)
    {
        var folder = _manifest.Folders.FirstOrDefault(f => f.Id == folderId);
        if (folder != null)
        {
            folder.Name = newName;
            SaveManifest();
        }
    }

    public void DeleteFolder(Guid folderId)
    {
        _manifest.Folders.RemoveAll(f => f.Id == folderId);
        
        // Unassign assets from this folder
        foreach (var asset in _manifest.Assets.Where(a => a.FolderId == folderId))
        {
            asset.FolderId = null;
        }
        
        SaveManifest();
    }

    public FolderInfo? GetFolder(Guid folderId)
    {
        return _manifest.Folders.FirstOrDefault(f => f.Id == folderId);
    }

    public List<FolderInfo> GetFolders()
    {
        return _manifest.Folders.OrderBy(f => f.Name).ToList();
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