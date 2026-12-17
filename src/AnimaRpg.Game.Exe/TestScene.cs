using AnimaRpg.BaseSystems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace AnimaRpg.Game;

/// <summary>
/// Simple test scene that draws a colored rectangle and responds to input.
/// </summary>
public class TestScene : Scene
{
    private Rectangle _playerRect;
    private int _speed = 5;
    private readonly InputSystem _input = new();

    protected override void OnLoad()
    {
        _playerRect = new Rectangle(100, 100, 32, 32);
    }

    protected override void OnUpdate(GameTime gameTime)
    {
        _input.Update();

        var movement = Vector2.Zero;
        if (_input.IsKeyDown(Keys.Left) || _input.IsKeyDown(Keys.A))
            movement.X = -_speed;
        if (_input.IsKeyDown(Keys.Right) || _input.IsKeyDown(Keys.D))
            movement.X = _speed;
        if (_input.IsKeyDown(Keys.Up) || _input.IsKeyDown(Keys.W))
            movement.Y = -_speed;
        if (_input.IsKeyDown(Keys.Down) || _input.IsKeyDown(Keys.S))
            movement.Y = _speed;

        _playerRect.X += (int)movement.X;
        _playerRect.Y += (int)movement.Y;
    }

    protected override void OnDraw(Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, GameTime gameTime)
    {
        // Draw a white rectangle as placeholder
        spriteBatch.Draw(
            texture: null,
            destinationRectangle: _playerRect,
            sourceRectangle: null,
            color: Color.White,
            rotation: 0f,
            origin: Vector2.Zero,
            effects: Microsoft.Xna.Framework.Graphics.SpriteEffects.None,
            layerDepth: 0f
        );
    }
}