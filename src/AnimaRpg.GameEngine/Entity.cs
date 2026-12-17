using AnimaRpg.GameSystems;
using Microsoft.Xna.Framework;

namespace AnimaRpg.GameEngine;

/// <summary>
/// Base entity class for all game objects (characters, items, NPCs, world objects).
/// Provides common properties and lifecycle hooks.
/// </summary>
public abstract class Entity
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Vector2 Position { get; set; }
    public Vector2 Velocity { get; set; }
    public bool IsVisible { get; set; } = true;
    public float Rotation { get; set; }

    /// <summary>
    /// Called when the entity is created/spawned in the world.
    /// </summary>
    public virtual void OnSpawn() { }

    /// <summary>
    /// Called every frame to update entity logic.
    /// </summary>
    public virtual void Update(float deltaTime) { }

    /// <summary>
    /// Called when the entity is removed from the world.
    /// </summary>
    public virtual void OnDespawn() { }
}