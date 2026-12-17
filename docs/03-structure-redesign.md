# AnimaRpg Structure Redesign

**Date:** 2026-12-17  
**Status:** Proposed  
**Purpose:** Redesign project structure to separate editor from game logic, use real game types instead of DTOs, and establish clear layer boundaries.

---

## Current Problems

1. **Editor has its own DTOs** (`CharacterData`, `ItemData`, `QuestData`) that don't match game types
2. **GameEngine mixes concerns** — contains both game types (Character, Quest) AND game logic (scenes, systems)
3. **No clear separation** between game data, editor state, and infrastructure
4. **Asset handling undefined** — no abstraction for sprites, sounds, icons

---

## New 4-Layer Structure

### Layer 1: BaseSystems (Infrastructure)

**Responsibility:** MonoGame wrapper, asset loading, input, audio — everything engine-level that's not game-specific.

**Contains:**
- `GameRuntime` — Main game loop wrapper
- `AssetManager` — Texture/audio loading and caching
- `InputSystem` — Keyboard/mouse input
- `Scene` — Base scene class

**Location:** `src/AnimaRpg.BaseSystems/`  
**Depends on:** MonoGame  
**Used by:** GameSystems, GameEngine

---

### Layer 2: GameSystems (Game Logic)

**Responsibility:** Pure game types and systems. No scene code, no infrastructure — just game logic.

**Contains:**
- **Game types:**
  - `Character` — Base class with stats, inventory, equipment
  - `InventoryItem` — Base class with rarity, value, effects
  - `Quest` — Base class with state machine, objectives
  - `DialogueTree`, `DialogueNode`, `DialogueChoice` — Dialogue system types
- **Game systems:**
  - `CombatSystem` — Turn-based combat logic
  - `InventorySystem` — Item management
  - `QuestSystem` — Quest progression
  - `DialogueSystem` — Dialogue playback
- **Script engine:**
  - `ScriptEngine` — Type discovery, instantiation via reflection

**Location:** `src/AnimaRpg.GameSystems/` (NEW)  
**Depends on:** None (pure C#)  
**Used by:** GameEngine, Editor, User scripts

**Key change:** These are the **real game types** that the editor manipulates directly. No parallel DTOs.

---

### Layer 3: GameEngine (Scenes + Loading)

**Responsibility:** Game-specific scenes and runtime loading. Builds on GameSystems.

**Contains:**
- **Scenes:**
  - `WorldScene` — Tile-based exploration
  - `CombatScene` — Combat UI
  - `DialogueScene` — Dialogue display
- **Runtime loading:**
  - `ScriptLoader` — Loads user GameScripts.dll at runtime
  - `GameBootstrap` — Initializes game with project data

**Location:** `src/AnimaRpg.GameEngine/`  
**Depends on:** BaseSystems, GameSystems  
**Used by:** Game.Exe

**Key change:** Only scenes and runtime loading — no game types or systems.

---

### Layer 4: Editor + Game (Executables)

**Responsibility:** User-facing applications.

**Contains:**
- **Editor.Exe** — Avalonia UI for project creation/editing
- **Game.Exe** — Runs the game

**Editor responsibilities:**
- Project creation (generates solution, GameScripts project)
- Editing game data (characters, items, quests) — **uses real GameSystems types**
- Asset management (GUID-based references)
- Building GameScripts (calls `dotnet build`)
- Running game from editor (launches Game.Exe)

**Game.Exe responsibilities:**
- Load project (.agame + assets.json)
- Load GameScripts.dll via ScriptLoader
- Initialize and run game

**Location:** `src/AnimaRpg.Editor.Exe/`, `src/AnimaRpg.Game.Exe/`  
**Depends on:** BaseSystems, GameSystems, GameEngine  
**Used by:** End users

---

## Project File Structure

### User Project Layout

```
MyGame/
├── MyGame.agame              # Project metadata + game data (JSON)
├── assets.json               # Asset manifest (GUID → file path)
├── MyGame.slnx               # Solution file
├── GameScripts/              # User-written C# code
│   ├── GameScripts.csproj    # References GameSystems
│   ├── HeroCharacter.cs
│   ├── DragonSlayerQuest.cs
│   └── obj/, bin/
└── Assets/
    ├── Characters/
    │   ├── hero.png
    │   └── hero_battle.png
    ├── Icons/
    │   └── potion.png
    └── Tiles/
        └── grass.png
```

### .agame File Contents

```json
{
  "Settings": {
    "Name": "MyGame",
    "Version": "1.0.0",
    "Author": "...",
    "Created": "2026-12-17T...",
    "Modified": "2026-12-17T...",
    "EngineVersion": "1.0"
  },
  "Data": {
    "Characters": [...],
    "Items": [...],
    "Quests": [...],
    "Dialogues": [...]
  }
}
```

**Note:** `Data` contains **real game types** from GameSystems, serialized to JSON.

### assets.json Contents

```json
{
  "assets": [
    {
      "id": "550e8400-e29b-41d4-a716-446655440000",
      "name": "Hero Overworld Sprite",
      "filePath": "Assets/Characters/hero.png",
      "type": "Sprite"
    },
    {
      "id": "6ba7b810-9dad-11d1-80b4-00c04fd430c8",
      "name": "Health Potion Icon",
      "filePath": "Assets/Icons/potion.png",
      "type": "Icon"
    }
  ]
}
```

### GameScripts.csproj Template

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="../../src/AnimaRpg.GameSystems/AnimaRpg.GameSystems.csproj" />
  </ItemGroup>
</Project>
```

---

## Asset Management

### AssetManager (in BaseSystems)

```csharp
public class AssetManager
{
    private Dictionary<Guid, Texture2D> _sprites;
    private Dictionary<Guid, Texture2D> _icons;
    
    public void LoadManifest(string manifestPath);
    public Texture2D GetSprite(Guid id);
    public Texture2D GetIcon(Guid id);
}
```

### Game Types Use GUIDs

```csharp
public abstract class Character
{
    public Guid SpriteId { get; set; }      // References assets.json
    public Guid CombatSpriteId { get; set; }
    // No file paths
}

public abstract class InventoryItem
{
    public Guid IconId { get; set; }        // References assets.json
    // ...
}
```

---

## Build and Run Flow

### Project Creation

1. User clicks "New Project" in editor
2. Editor generates:
   - `MyGame/` directory
   - `MyGame.agame` with default settings
   - `assets.json` (empty manifest)
   - `MyGame.slnx` with GameScripts project
   - `GameScripts/GameScripts.csproj`
   - `GameScripts/` folder with example script
   - `Assets/` folder structure

### User Code Workflow

1. User writes C# in `GameScripts/*.cs`
2. User builds: `dotnet build GameScripts/GameScripts.csproj`
   - Or clicks "Build" button in editor (calls dotnet build)
3. Output: `GameScripts/bin/Debug/net10.0/GameScripts.dll`

### Running from Editor

1. User clicks "Run Game" in editor
2. Editor launches: `dotnet run --project Game.Exe -- --project-path MyGame/`
3. Game.Exe:
   - Loads `MyGame.agame` (project data)
   - Loads `assets.json` (asset manifest)
   - Loads `GameScripts.dll` via ScriptLoader
   - Initializes game and runs

---

## Type Discovery

### How Editor Shows User Script Types

1. **Option A (current):** ScriptEngine loads GameScripts.dll, uses reflection to find types
   - Pros: Fast, no compilation needed
   - Cons: Requires GameScripts.dll to exist

2. **Option B (future):** ScriptEngine compiles via Roslyn on-the-fly
   - Pros: Hot reload, no manual build
   - Cons: Adds dependency, startup delay

**For now:** Use Option A — require `dotnet build` before running.

### Example: Editor Character Creation

1. User clicks "New Character"
2. Editor asks: "Which script type?"
   - Dropdown shows: "Base Character", "HeroCharacter" (from GameScripts.dll)
3. User selects "HeroCharacter"
4. Editor creates instance, shows properties for editing
5. Editor saves to .agame file

---

## Migration Plan

### Phase 1: Create GameSystems Project

1. Create `src/AnimaRpg.GameSystems/` project
2. Move game types from GameEngine:
   - `Character.cs`
   - `InventoryItem.cs`
   - `Quest.cs`
   - `DialogueTree.cs`, `DialogueNode.cs`, `DialogueChoice.cs`
   - `EventSystem.cs`
3. Move game systems from GameEngine:
   - `CombatSystem.cs`
   - `InventorySystem.cs`
   - `QuestSystem.cs`
   - `DialogueSystem.cs`
4. Move `ScriptEngine` (if exists) or create it

### Phase 2: Clean Up GameEngine

1. Remove moved types from GameEngine
2. Keep only:
   - `WorldScene.cs`
   - `CombatScene.cs`
   - `DialogueScene.cs`
   - `ScriptLoader.cs`
   - `GameMap.cs`, `Tile.cs`, `MapEntity.cs`
3. Update references to use GameSystems

### Phase 3: Add AssetManager with GUIDs

1. Update `AssetManager` in BaseSystems to use GUID-based lookup
2. Update game types to use `Guid SpriteId`, `Guid IconId`
3. Create `assets.json` loading code
4. Update editor to generate GUIDs when creating assets

### Phase 4: Update Editor

1. Remove `AnimaRpg.Editor/Models/` (CharacterData, ItemData, etc.)
2. Update editor to reference GameSystems directly
3. Editor creates/edits real `Character`, `InventoryItem`, `Quest` instances
4. Serialize/deserialize to .agame file

### Phase 5: Project Structure Generator

1. Create code in Editor to generate:
   - Solution file (.slnx)
   - GameScripts.csproj
   - Folder structure
2. Update "New Project" flow

### Phase 6: Run Game from Editor

1. Add "Run Game" button to editor
2. Launch Game.Exe with project path argument
3. Game.Exe loads project and runs

### Phase 7: Delete Obsolete Code

1. Remove `AnimaRpg.UserScripts/` project (no longer needed as separate project)
2. Remove old export system (deferred to later)
3. Clean up unused editor code

---

## Open Questions

1. **Where does `EventSystem` live?** — GameSystems or GameEngine?
2. **How does Game.Exe find GameScripts.dll?** — Convention (`GameScripts/bin/Debug/net10.0/`) or config in .agame?
3. **Should editor auto-build on save?** — Or require manual `dotnet build`?
4. **Asset thumbnail preview** — Does editor show sprite previews when picking IDs?

---

## Summary

**Before:**
- GameEngine has everything mixed together
- Editor has disconnected DTOs
- No clear asset management

**After:**
- 4 clear layers with single responsibilities
- Editor uses real game types
- GUID-based asset management
- Project structure mirrors Unity/Unreal (solution + user script project)

**Next steps:** Execute migration phases 1-7 in order.