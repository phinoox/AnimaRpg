using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace AnimaRpg.BaseSystems;

/// <summary>
/// Manages loading and caching of game assets (textures, sprites).
/// </summary>
public static class AssetManager
{
    private static GraphicsDevice? _graphicsDevice;
    private static ContentManager? _content;
    private static readonly Dictionary<string, Texture2D> TextureCache = new();

    internal static void Initialize(GraphicsDevice graphicsDevice, ContentManager content)
    {
        _graphicsDevice = graphicsDevice;
        _content = content;
    }

    /// <summary>
    /// Load a texture by path (relative to Content root). Results are cached.
    /// </summary>
    public static Texture2D LoadTexture(string assetName)
    {
        if (_content == null)
            throw new InvalidOperationException("AssetManager not initialized. Call GameRuntime first.");

        if (!TextureCache.TryGetValue(assetName, out var texture))
        {
            try
            {
                texture = _content.Load<Texture2D>(assetName);
                TextureCache[assetName] = texture;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AssetManager] Failed to load texture '{assetName}': {ex.Message}");
                throw;
            }
        }

        return texture;
    }

    /// <summary>
    /// Get a previously loaded texture. Throws if not yet loaded.
    /// </summary>
    public static Texture2D GetTexture(string assetName)
    {
        if (TextureCache.TryGetValue(assetName, out var texture))
            return texture;

        throw new InvalidOperationException($"Texture '{assetName}' not loaded. Call LoadTexture first.");
    }

    /// <summary>
    /// Unload all cached textures.
    /// </summary>
    public static void Clear()
    {
        foreach (var texture in TextureCache.Values)
            texture.Dispose();
        TextureCache.Clear();
    }
}