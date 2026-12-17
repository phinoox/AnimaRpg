using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AnimaRpg.BaseSystems;

/// <summary>
/// Main game loop wrapper. Owns the MonoGame Game instance and manages scene lifecycle.
/// </summary>
public abstract class GameRuntime : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch? _spriteBatch;
    private Scene? _currentScene;
    private Scene? _nextScene;
    private readonly object _sceneLock = new();

    protected SpriteBatch SpriteBatch => _spriteBatch!;
    protected GraphicsDevice Graphics => _graphics.GraphicsDevice;
    protected Scene? CurrentScene => _currentScene;

    protected GameRuntime()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        InitializeScene();
        AssetManager.Initialize(GraphicsDevice, Content);
    }

    /// <summary>
    /// Override to set the initial scene when the game starts.
    /// </summary>
    protected abstract void InitializeScene();

    /// <summary>
    /// Request a scene switch. The switch happens at the start of the next update cycle.
    /// </summary>
    public void ChangeScene(Scene scene)
    {
        lock (_sceneLock)
        {
            _nextScene = scene;
        }
    }

    protected override void Update(GameTime gameTime)
    {
        lock (_sceneLock)
        {
            if (_nextScene != null)
            {
                _currentScene?.Unload();
                _currentScene = _nextScene;
                _nextScene = null;
                _currentScene?.Load(GraphicsDevice, Content);
            }
        }

        _currentScene?.Update(gameTime);
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        if (_spriteBatch != null)
        {
            _spriteBatch.Begin();
            _currentScene?.Draw(_spriteBatch, gameTime);
            _spriteBatch.End();
        }

        base.Draw(gameTime);
    }
}