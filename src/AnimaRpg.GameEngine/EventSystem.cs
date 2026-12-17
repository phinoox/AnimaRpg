using AnimaRpg.GameSystems;
namespace AnimaRpg.GameEngine;

/// <summary>
/// Event system for triggering actions based on conditions.
/// Used for map events, NPC dialogue triggers, quest triggers, etc.
/// </summary>
public class EventSystem
{
    private readonly Dictionary<string, GameEvent> _events = new();

    /// <summary>
    /// Register an event.
    /// </summary>
    public void RegisterEvent(string id, GameEvent gameEvent)
    {
        _events[id] = gameEvent;
    }

    /// <summary>
    /// Trigger an event by ID.
    /// </summary>
    public void TriggerEvent(string eventId, GameContext context)
    {
        if (_events.TryGetValue(eventId, out var gameEvent))
        {
            gameEvent.Execute(context);
        }
    }

    /// <summary>
    /// Check if an event exists.
    /// </summary>
    public bool HasEvent(string eventId)
    {
        return _events.ContainsKey(eventId);
    }
}

/// <summary>
/// A game event with trigger conditions and actions.
/// </summary>
public class GameEvent
{
    public string Id { get; set; } = string.Empty;
    public List<Condition> Conditions { get; } = new();
    public List<Action> Actions { get; } = new();

    /// <summary>
    /// Execute the event: check all conditions, then run all actions.
    /// </summary>
    public void Execute(GameContext context)
    {
        bool conditionsMet = Conditions.All(c => c.Check(context));
        if (conditionsMet)
        {
            foreach (var action in Actions)
            {
                action.Execute(context);
            }
        }
    }
}

/// <summary>
/// Context passed to events and actions.
/// </summary>
public class GameContext
{
    public Dictionary<string, object> Variables { get; } = new();
    public Character? Player { get; set; }
    public Entity? TriggerEntity { get; set; }

    public void SetVariable(string key, object value)
    {
        Variables[key] = value;
    }

    public T? GetVariable<T>(string key)
    {
        if (Variables.TryGetValue(key, out var value) && value is T typed)
            return typed;
        return default;
    }
}

/// <summary>
/// Base condition class. Override Check for custom logic.
/// </summary>
public abstract class Condition
{
    public abstract bool Check(GameContext context);
}

/// <summary>
/// Base action class. Override Execute for custom logic.
/// </summary>
public abstract class Action
{
    public abstract void Execute(GameContext context);
}