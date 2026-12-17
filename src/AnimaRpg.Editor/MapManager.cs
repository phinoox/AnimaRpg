using System.IO;
using System.Text.Json;
using AnimaRpg.GameSystems;

namespace AnimaRpg.Editor;

/// <summary>
/// Manages map files (.amap extension, one per map).
/// </summary>
public class MapManager
{
    private readonly string _projectPath;
    private readonly string _mapsPath;

    public MapManager(string projectPath)
    {
        _projectPath = projectPath;
        _mapsPath = Path.Combine(projectPath, "Maps");
        Directory.CreateDirectory(_mapsPath);
    }

    public string CreateMap(string name, int width = 32, int height = 32)
    {
        var map = new GameMap
        {
            Name = name,
            Width = width,
            Height = height,
            TileSize = 32
        };

        string mapId = map.Id;
        SaveMap(map);
        return mapId;
    }

    public GameMap? LoadMap(string mapId)
    {
        string filePath = GetMapFilePath(mapId);
        if (!File.Exists(filePath))
            return null;

        try
        {
            string json = File.ReadAllText(filePath);
            var map = JsonSerializer.Deserialize<GameMap>(json);
            if (map != null)
            {
                map.IsDirty = false; // Reset dirty flag on load
            }
            return map;
        }
        catch
        {
            return null;
        }
    }

    public void SaveMap(GameMap map)
    {
        string filePath = GetMapFilePath(map.Id);
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(map, options);
        File.WriteAllText(filePath, json);
        map.IsDirty = false; // Clear dirty flag after save
    }

    public void DeleteMap(string mapId)
    {
        string filePath = GetMapFilePath(mapId);
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }

    public List<MapInfo> GetAllMaps()
    {
        var maps = new List<MapInfo>();
        
        foreach (var file in Directory.GetFiles(_mapsPath, "*.amap"))
        {
            try
            {
                string json = File.ReadAllText(file);
                var map = JsonSerializer.Deserialize<GameMap>(json);
                if (map != null)
                {
                    maps.Add(new MapInfo
                    {
                        Id = map.Id,
                        Name = map.Name,
                        Width = map.Width,
                        Height = map.Height,
                        FilePath = file
                    });
                }
            }
            catch
            {
                // Skip invalid files
            }
        }

        return maps;
    }

    private string GetMapFilePath(string mapId)
    {
        return Path.Combine(_mapsPath, $"{mapId}.amap");
    }
}

/// <summary>
/// Lightweight map metadata for listing.
/// </summary>
public class MapInfo
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Width { get; set; }
    public int Height { get; set; }
    public string FilePath { get; set; } = string.Empty;
}