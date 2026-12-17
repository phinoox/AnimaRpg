using AnimaRpg.GameSystems;
using System.Reflection;

namespace AnimaRpg.GameEngine;

/// <summary>
/// Loads and manages user scripts from compiled DLLs.
/// </summary>
public static class ScriptLoader
{
    private static Assembly? _userScriptsAssembly;

    /// <summary>
    /// Load user scripts from a DLL file.
    /// </summary>
    public static void LoadScripts(string dllPath)
    {
        try
        {
            _userScriptsAssembly = Assembly.LoadFrom(dllPath);
            Console.WriteLine($"Loaded user scripts from: {dllPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to load user scripts: {ex.Message}");
        }
    }

    /// <summary>
    /// Create an instance of a character by type name.
    /// </summary>
    public static Character? CreateCharacter(string typeName)
    {
        if (_userScriptsAssembly == null)
        {
            Console.WriteLine("No user scripts loaded. Using default.");
            return null;
        }

        var type = _userScriptsAssembly.GetType($"AnimaRpg.UserScripts.{typeName}");
        if (type == null || !typeof(Character).IsAssignableFrom(type))
        {
            Console.WriteLine($"Character type '{typeName}' not found or invalid.");
            return null;
        }

        return Activator.CreateInstance(type) as Character;
    }

    /// <summary>
    /// Create an instance of an item by type name.
    /// </summary>
    public static InventoryItem? CreateItem(string typeName)
    {
        if (_userScriptsAssembly == null)
        {
            Console.WriteLine("No user scripts loaded. Using default.");
            return null;
        }

        var type = _userScriptsAssembly.GetType($"AnimaRpg.UserScripts.{typeName}");
        if (type == null || !typeof(InventoryItem).IsAssignableFrom(type))
        {
            Console.WriteLine($"Item type '{typeName}' not found or invalid.");
            return null;
        }

        return Activator.CreateInstance(type) as InventoryItem;
    }

    /// <summary>
    /// Create an instance of a quest by type name.
    /// </summary>
    public static Quest? CreateQuest(string typeName)
    {
        if (_userScriptsAssembly == null)
        {
            Console.WriteLine("No user scripts loaded. Using default.");
            return null;
        }

        var type = _userScriptsAssembly.GetType($"AnimaRpg.UserScripts.{typeName}");
        if (type == null || !typeof(Quest).IsAssignableFrom(type))
        {
            Console.WriteLine($"Quest type '{typeName}' not found or invalid.");
            return null;
        }

        return Activator.CreateInstance(type) as Quest;
    }

    /// <summary>
    /// Get all character types from loaded scripts.
    /// </summary>
    public static List<string> GetCharacterTypes()
    {
        if (_userScriptsAssembly == null)
            return new List<string>();

        return _userScriptsAssembly.GetTypes()
            .Where(t => typeof(Character).IsAssignableFrom(t) && !t.IsAbstract)
            .Select(t => t.Name)
            .ToList();
    }

    /// <summary>
    /// Get all item types from loaded scripts.
    /// </summary>
    public static List<string> GetItemTypes()
    {
        if (_userScriptsAssembly == null)
            return new List<string>();

        return _userScriptsAssembly.GetTypes()
            .Where(t => typeof(InventoryItem).IsAssignableFrom(t) && !t.IsAbstract)
            .Select(t => t.Name)
            .ToList();
    }

    /// <summary>
    /// Get all quest types from loaded scripts.
    /// </summary>
    public static List<string> GetQuestTypes()
    {
        if (_userScriptsAssembly == null)
            return new List<string>();

        return _userScriptsAssembly.GetTypes()
            .Where(t => typeof(Quest).IsAssignableFrom(t) && !t.IsAbstract)
            .Select(t => t.Name)
            .ToList();
    }
}