namespace AnimaRpg.GameSystems;

/// <summary>
/// A single tile in the map grid.
/// </summary>
public class MapTile
{
    public Guid? AssetId { get; set; }
    public TileColor? Color { get; set; }
    public bool IsWalkable { get; set; } = true;
    public int Layer { get; set; } = 0; // 0=ground, 1=objects, 2=overlay
}

/// <summary>
/// Simple color representation (RGB).
/// </summary>
public struct TileColor
{
    public byte R { get; set; }
    public byte G { get; set; }
    public byte B { get; set; }
    public byte A { get; set; }

    public TileColor(byte r, byte g, byte b, byte a = 255)
    {
        R = r;
        G = g;
        B = b;
        A = a;
    }
}

/// <summary>
/// A scrollable tile-based map.
/// </summary>
public class GameMap
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public int Width { get; set; } = 32; // In tiles
    public int Height { get; set; } = 32;
    public int TileSize { get; set; } = 32; // In pixels

    /// <summary>
    /// Tile data stored as a flat array: [y * Width + x]
    /// Each cell contains tile data for multiple layers.
    /// </summary>
    public Dictionary<int, MapTile> Tiles { get; set; } = new();

    /// <summary>
    /// Tracks whether the map has unsaved changes.
    /// </summary>
    public bool IsDirty { get; set; }

    /// <summary>
    /// Get tile at position (x, y). Returns null if out of bounds.
    /// </summary>
    public MapTile? GetTile(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
            return null;
        
        int key = y * Width + x;
        return Tiles.TryGetValue(key, out var tile) ? tile : null;
    }

    /// <summary>
    /// Set tile at position (x, y).
    /// </summary>
    public void SetTile(int x, int y, MapTile tile)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
            return;

        int key = y * Width + x;
        Tiles[key] = tile;
        IsDirty = true;
    }

    /// <summary>
    /// Remove tile at position (x, y).
    /// </summary>
    public void RemoveTile(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
            return;

        int key = y * Width + x;
        if (Tiles.Remove(key))
        {
            IsDirty = true;
        }
    }

    /// <summary>
    /// Check if a position is walkable.
    /// </summary>
    public bool IsWalkable(int x, int y)
    {
        var tile = GetTile(x, y);
        return tile?.IsWalkable ?? true; // Empty tiles are walkable by default
    }
}