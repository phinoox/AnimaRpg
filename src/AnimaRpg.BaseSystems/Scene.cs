using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace AnimaRpg.BaseSystems;

/// <summary>
/// Base class for all game scenes (maps, menus, combat screens).
/// </summary>
public abstract class Scene
{
    protected GraphicsDevice GraphicsDevice { get; private set; } = null!;
    protected ContentManager Content { get; private set; } = null!;

    /// <summary>
    /// Called when the scene is loaded (after ChangeScene or at startup).
    /// </summary>
    public virtual void Load(GraphicsDevice graphicsDevice, ContentManager content)
    {
        GraphicsDevice = graphicsDevice;
        Content = content;
        OnLoad();
    }

    /// <summary>
    /// Called when the scene is unloaded (before switching to another scene).
    /// </summary>
    public virtual void Unload()
    {
        OnUnload();
    }

    /// <summary>
    /// Update scene logic. Called every frame.
    /// </summary>
    public virtual void Update(GameTime gameTime)
    {
        OnUpdate(gameTime);
    }

    /// <summary>
    /// Draw the scene. Called every frame after Update.
    /// SpriteBatch is already begun — draw directly to it.
    /// </summary>
    public virtual void Draw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        OnDraw(spriteBatch, gameTime);
    }

    /// <summary>
    /// Override for custom load logic.
    /// </summary>
    protected abstract void OnLoad();

    /// <summary>
    /// Override for custom unload logic.
    /// </summary>
    protected virtual void OnUnload() { }

    /// <summary>
    /// Override for custom update logic.
    /// </summary>
    protected abstract void OnUpdate(GameTime gameTime);

    /// <summary>
    /// Override for custom draw logic.
    /// </summary>
    protected abstract void OnDraw(SpriteBatch spriteBatch, GameTime gameTime);
}