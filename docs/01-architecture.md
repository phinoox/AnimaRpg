# AnimaRpg System Architecture

## Overview

A 2D RPG maker tool for Linux, built with MonoGame and C#. The architecture separates the engine, user content, and editor into layered DLLs, keeping the system simple and extensible.

## Design Principles

- **KISS** — Keep it simple, little magic
- **FF-style separation** — World exploration and combat strictly separated
- **C# scripting via inheritance** — No custom code editor, users use their IDE
- **MCP integration** — Story data imports from external MCP server
- **Future Anima connection** — This project connects to Anima instead of Unreal plugins

## Layered Architecture

### Base Layer: AnimaRpg.BaseSystems
**Dependencies:** MonoGame.Framework.DesktopGL

**Purpose:** Low-level runtime foundation
- MonoGame integration (graphics, input, audio)
- Asset pipeline (sprite loading, tilemaps)
- Save/load system
- Scene/map management

**Key classes:**
- `GameRuntime` — Main game loop wrapper
- `AssetManager` — Load and cache sprites, audio, tiles
- `InputSystem` — Keyboard/mouse/gamepad handling
- `SaveSystem` — Serialize/deserialize game state

### Engine Layer: AnimaRpg.GameEngine
**Dependencies:** BaseSystems

**Purpose:** Game framework and base classes
- Event system (triggers, conditions, actions)
- Combat system (turn-based or real-time)
- Inventory management
- Character progression
- Quest tracking

**Base classes (users inherit from these):**

```csharp
public abstract class Character
{
    public virtual void OnLevelUp() { }
    public virtual void OnCombatStart() { }
    public virtual void OnCombatEnd() { }
    public virtual void OnEquip(InventoryItem item) { }
    public virtual void OnUnequip(InventoryItem item) { }
}

public abstract class InventoryItem
{
    public virtual void OnUse(Character user) { }
    public virtual void OnEquip(Character user) { }
    public virtual void OnUnequip(Character user) { }
}

public abstract class Quest
{
    public virtual void OnStart() { }
    public virtual void OnObjectiveUpdate() { }
    public virtual void OnComplete() { }
}
```

**Key systems:**
- `EventSystem` — Triggers, conditions, actions
- `CombatSystem` — Battle logic, damage formulas
- `InventorySystem` — Item management
- `QuestSystem` — Quest state tracking
- `DialogueSystem` — NPC conversation trees

### Content Layer: AnimaRpg.UserScripts
**Dependencies:** GameEngine

**Purpose:** User-written C# scripts
- Users inherit from engine base classes
- Override virtual methods to customize behavior
- Compiled by editor, loaded at runtime

**Example:**
```csharp
public class HeroCharacter : GameEngine.Character
{
    public override void OnLevelUp()
    {
        // Custom level-up logic
    }
}
```

### Editor Layer: AnimaRpg.Editor
**Dependencies:** GameEngine

**Purpose:** Editor utilities and tools
- MCP client (story data imports)
- Database management
- Conversion tools (import/export)
- Map editor logic
- Character/item editor logic

**Key components:**
- `McpClient` — Connect to external MCP server
- `ProjectDatabase` — Store game data (SQLite or SoloDB)
- `AssetImporter` — Import sprites, audio, tiles
- `MapEditor` — Map creation and editing logic

### Executables

**AnimaRpg.Editor.Exe**
- References: BaseSystems, GameEngine, UserScripts, Editor
- Purpose: Editor application (UI TBD)
- Can be: Desktop app, Blazor app, or CLI

**AnimaRpg.Game.Exe**
- References: BaseSystems, GameEngine, UserScripts (not Editor)
- Purpose: Game runtime
- Loads user scripts from compiled DLL
- Runs the game

## Data Flow

1. **Editor** creates/imports game data (characters, items, maps, quests)
2. **Editor** compiles user scripts into UserScripts.dll
3. **Editor** exports game project (assets + data + DLL)
4. **Game.exe** loads BaseSystems + GameEngine + UserScripts.dll
5. **Game.exe** runs the game using engine systems

## MCP Integration

The editor connects to an external MCP server to import story-related data:
- Character names, backgrounds, locations
- Quest descriptions, dialogue trees
- World lore, item descriptions

**MCP server:** Custom server built in parallel (separate project)

## Future: Anima Connection

This project will connect to Anima (the writing tool) instead of Unreal plugins:
- Import story data from Anima vault
- Export game data to Anima
- Share character/location databases

## Database Strategy

**Options:**
- **SQLite** — Single file, simple, good for editor
- **SoloDB** — Per-project files, better concurrency
- **Markdown files** — Human-readable, version-control friendly

**Decision:** TBD based on performance and usability testing

## UI Decision

The architecture is UI-agnostic. The editor can be:
- **Desktop app** (Avalonia, WPF)
- **Web app** (Blazor)
- **CLI** (for automation)

**Decision:** Deferred until core systems are stable