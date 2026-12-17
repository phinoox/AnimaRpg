using AnimaRpg.GameSystems;
using AnimaRpg.BaseSystems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AnimaRpg.GameEngine;

/// <summary>
/// Renders tile-based maps and handles world exploration.
/// </summary>
public class WorldScene : Scene
{
    private GameMap _map;
    private Vector2 _playerPosition;
    private readonly int _playerSpeed = 4;
    private readonly InputSystem _input = new();
    private Texture2D? _playerTexture;
    private Texture2D? _tileTexture;

    public WorldScene(GameMap map, Vector2 startPosition)
    {
        _map = map;
        _playerPosition = startPosition;
    }

    protected override void OnLoad()
    {
        // Load textures in a real implementation
        // _playerTexture = AssetManager.LoadTexture("player");
        // _tileTexture = AssetManager.LoadTexture("tile_grass");
    }

    protected override void OnUpdate(GameTime gameTime)
    {
        _input.Update();

        var movement = Vector2.Zero;
        if (_input.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Left) || 
            _input.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.A))
            movement.X = -_playerSpeed;
        if (_input.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Right) || 
            _input.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.D))
            movement.X = _playerSpeed;
        if (_input.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Up) || 
            _input.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.W))
            movement.Y = -_playerSpeed;
        if (_input.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Down) || 
            _input.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.S))
            movement.Y = _playerSpeed;

        // Calculate new position
        Vector2 newPosition = _playerPosition + movement;

        // Check collision (simple tile-based)
        if (_map.IsWalkable(newPosition.X, _playerPosition.Y))
            _playerPosition.X = newPosition.X;
        if (_map.IsWalkable(_playerPosition.X, newPosition.Y))
            _playerPosition.Y = newPosition.Y;
    }

    protected override void OnDraw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        // Draw tiles
        for (int y = 0; y < _map.Height; y++)
        {
            for (int x = 0; x < _map.Width; x++)
            {
                var tile = _map.GetTile(x, y);
                if (tile == null) continue;

                Rectangle destination = new(
                    x * _map.TileSize,
                    y * _map.TileSize,
                    _map.TileSize,
                    _map.TileSize
                );

                if (_tileTexture != null)
                {
                    spriteBatch.Draw(_tileTexture, destination, Color.White);
                }
                else
                {
                    // Draw colored rectangles as placeholder
                    Color tileColor = tile.IsWalkable ? Color.Green : Color.Brown;
                    DrawColoredRectangle(spriteBatch, destination, tileColor);
                }
            }
        }

        // Draw player
        Rectangle playerRect = new(
            (int)_playerPosition.X,
            (int)_playerPosition.Y,
            _map.TileSize,
            _map.TileSize
        );

        if (_playerTexture != null)
        {
            spriteBatch.Draw(_playerTexture, playerRect, Color.White);
        }
        else
        {
            DrawColoredRectangle(spriteBatch, playerRect, Color.Blue);
        }
    }

    private void DrawColoredRectangle(SpriteBatch spriteBatch, Rectangle rect, Color color)
    {
        // For now, just use a simple fill - in real implementation use a 1x1 white texture
        // and tint it with the color
    }
}