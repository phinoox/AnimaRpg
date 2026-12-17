using AnimaRpg.GameSystems;
namespace AnimaRpg.GameEngine;

/// <summary>
/// A tile in the game world.
/// </summary>
public class Tile
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsWalkable { get; set; } = true;
    public string TextureName { get; set; } = string.Empty;
    public int AnimationSpeed { get; set; } // 0 = static
}

/// <summary>
/// A layer in the tilemap (ground, objects, overlays).
/// </summary>
public class TileLayer
{
    public string Name { get; set; } = string.Empty;
    public int[,] Tiles { get; set; } = new int[0, 0];
    public bool IsVisible { get; set; } = true;
}

/// <summary>
/// A map in the game world.
/// </summary>
public class GameMap
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Width { get; set; }
    public int Height { get; set; }
    public int TileSize { get; set; } = 32; // pixels per tile

    public List<Tile> Tiles { get; } = new();
    public List<TileLayer> Layers { get; } = new();
    public List<MapEntity> Entities { get; } = new();

    /// <summary>
    /// Get the tile at the specified grid position.
    /// </summary>
    public Tile? GetTile(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
            return null;

        // Return first layer's tile for now
        if (Layers.Count > 0 && y < Layers[0].Tiles.GetLength(0) && x < Layers[0].Tiles.GetLength(1))
        {
            int tileId = Layers[0].Tiles[y, x];
            return Tiles.FirstOrDefault(t => t.Id == tileId);
        }

        return null;
    }

    /// <summary>
    /// Check if a world position is walkable.
    /// </summary>
    public bool IsWalkable(float worldX, float worldY)
    {
        int gridX = (int)(worldX / TileSize);
        int gridY = (int)(worldY / TileSize);

        var tile = GetTile(gridX, gridY);
        return tile?.IsWalkable ?? false;
    }
}

/// <summary>
/// An entity placed on a map (NPC, chest, door, etc).
/// </summary>
public class MapEntity
{
    public string Id { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // "npc", "chest", "door", etc
    public int GridX { get; set; }
    public int GridY { get; set; }
    public Dictionary<string, string> Properties { get; } = new();
}