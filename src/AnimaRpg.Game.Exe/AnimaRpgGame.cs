using AnimaRpg.BaseSystems;
using AnimaRpg.GameEngine;
using Microsoft.Xna.Framework;

namespace AnimaRpg.Game;

/// <summary>
/// Main game runtime for AnimaRpg.
/// </summary>
public class AnimaRpgGame : GameRuntime
{
    protected override void InitializeScene()
    {
        // Create a simple test map
        var map = CreateTestMap();
        
        // Start in world scene
        ChangeScene(new WorldScene(map, new Vector2(96, 96)));
    }

    private GameMap CreateTestMap()
    {
        var map = new GameMap
        {
            Id = "test_map",
            Name = "Test Map",
            Width = 20,
            Height = 15,
            TileSize = 32
        };

        // Add some tile types
        map.Tiles.Add(new Tile { Id = 1, Name = "Grass", IsWalkable = true });
        map.Tiles.Add(new Tile { Id = 2, Name = "Wall", IsWalkable = false });

        // Create ground layer
        var groundLayer = new TileLayer { Name = "Ground" };
        groundLayer.Tiles = new int[map.Height, map.Width];
        
        // Fill with grass
        for (int y = 0; y < map.Height; y++)
        {
            for (int x = 0; x < map.Width; x++)
            {
                groundLayer.Tiles[y, x] = 1;
            }
        }

        // Add some walls around the edges
        for (int x = 0; x < map.Width; x++)
        {
            groundLayer.Tiles[0, x] = 2; // top
            groundLayer.Tiles[map.Height - 1, x] = 2; // bottom
        }
        for (int y = 0; y < map.Height; y++)
        {
            groundLayer.Tiles[y, 0] = 2; // left
            groundLayer.Tiles[y, map.Width - 1] = 2; // right
        }

        map.Layers.Add(groundLayer);

        return map;
    }
}