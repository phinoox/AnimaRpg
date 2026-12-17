using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace AnimaRpg.BaseSystems;

/// <summary>
/// Handles keyboard and mouse input events.
/// </summary>
public class InputSystem
{
    private KeyboardState _previousKeyboardState;
    private MouseState _previousMouseState;

    /// <summary>
    /// Update internal state. Call once per frame before checking input.
    /// </summary>
    public void Update()
    {
        _previousKeyboardState = Keyboard.GetState();
        _previousMouseState = Mouse.GetState();
    }

    /// <summary>
    /// Check if a key was just pressed this frame (not held).
    /// </summary>
    public bool IsKeyPressed(Keys key)
    {
        var current = Keyboard.GetState();
        return current.IsKeyDown(key) && !_previousKeyboardState.IsKeyDown(key);
    }

    /// <summary>
    /// Check if a key is currently held down.
    /// </summary>
    public bool IsKeyDown(Keys key)
    {
        return Keyboard.GetState().IsKeyDown(key);
    }

    /// <summary>
    /// Check if the left mouse button was just clicked this frame.
    /// </summary>
    public bool IsLeftMouseClicked()
    {
        var current = Mouse.GetState();
        return current.LeftButton == ButtonState.Pressed && _previousMouseState.LeftButton == ButtonState.Released;
    }

    /// <summary>
    /// Get the current mouse position.
    /// </summary>
    public Point GetMousePosition()
    {
        return Mouse.GetState().Position;
    }
}