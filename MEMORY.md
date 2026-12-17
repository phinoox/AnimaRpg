# AnimaRpg Project Memory

## Project Overview

A 2D RPG maker tool for Linux, built with MonoGame and C#. Designed to combine story writing and game development, with future integration to Anima (the writing tool).

**Location:** `/mnt/Work/dotnet/AnimaRpg/`

**Status:** MVP complete! Phase 12 done (Polish & Documentation). Ready for Phase 13 (post-MVP: MCP Integration)

## Design Decisions

### Architecture
- **Layered DLL structure** — BaseSystems → GameEngine → UserScripts → Editor → Executables
- **C# scripting via inheritance** — Users inherit from base classes (Character, InventoryItem, Quest), no custom code editor
- **FF-style separation** — World exploration and combat strictly separated
- **MCP integration** — Story data imports from external MCP server (character names, backgrounds, locations)
- **UI-agnostic** — Editor UI framework not yet decided (can be desktop, web, or CLI)

### Key Principles
- KISS — Keep it simple, little magic
- User scripts compile to DLL, loaded at runtime
- Engine provides base classes with virtual methods users override
- No MonoBehaviour complexity — clean inheritance model

## Project Structure

```
AnimaRpg/
├── src/
│   ├── AnimaRpg.BaseSystems/      — MonoGame wrapper, assets, audio, input
│   ├── AnimaRpg.GameEngine/       — Base classes, event system, combat logic
│   ├── AnimaRpg.UserScripts/      — User-written C# scripts (template)
│   ├── AnimaRpg.Editor/           — MCP client, database, tools
│   ├── AnimaRpg.Editor.Exe/       — Editor executable
│   └── AnimaRpg.Game.Exe/         — Game runtime executable
├── docs/
│   ├── README.md                  — Documentation index
│   ├── 01-architecture.md         — System architecture
│   └── 02-action-plan.md          — Phased action plan
├── AnimaRpg.sln
├── Directory.Build.props          — net10.0, C# latest, nullable
├── .gitignore
└── README.md
```

## Base Classes (GameEngine)

### Character
```csharp
public abstract class Character
{
    public virtual void OnLevelUp() { }
    public virtual void OnCombatStart() { }
    public virtual void OnCombatEnd() { }
    public virtual void OnEquip(InventoryItem item) { }
    public virtual void OnUnequip(InventoryItem item) { }
}
```

### InventoryItem
```csharp
public abstract class InventoryItem
{
    public virtual void OnUse(Character user) { }
    public virtual void OnEquip(Character user) { }
    public virtual void OnUnequip(Character user) { }
}
```

### Quest
```csharp
public abstract class Quest
{
    public virtual void OnStart() { }
    public virtual void OnObjectiveUpdate() { }
    public virtual void OnComplete() { }
}
```

## Open Decisions (Need Answers)

✅ **All resolved** (2026-12-17):

1. **Database strategy** — **SoloDB** (per-project files, good concurrency)
2. **Editor UI framework** — **Avalonia** (desktop app)
3. **Combat system** — **Both, starting with turn-based**
4. **MCP server protocol** — **Skipped for MVP** (add in Phase 13 post-MVP)

## Action Plan (13 Phases)

1. Core Runtime Foundation (MonoGame setup)
2. Game Engine Core (base classes, events)
3. World System (maps, exploration)
4. Combat System (FF-style, turn-based first)
5. **Editor UI Foundation (Avalonia)** ← moved early for parallel UI work
6. Inventory & Items (with Avalonia editor UI)
7. Dialogue System (with Avalonia editor UI)
8. Quest System (with Avalonia editor UI)
9. User Scripting (MCP skipped for MVP)
10. Database & Persistence (SoloDB)
11. Export & Deployment
12. Polish & Documentation
13. **Post-MVP: MCP Integration** ← deferred

**Current phase:** MVP complete! Phase 13 (MCP Integration) is post-MVP

## Future Integration

- **Anima connection** — This project will connect to Anima instead of Unreal plugins
- **MCP server** — Custom server built in parallel for story data imports
- **Goal** — Combine story writing (Anima) with game development (AnimaRpg)

## Build Status

✅ Solution builds successfully (net10.0, all projects compile)

## Phase 1: Complete ✅

**Implemented:**
- `GameRuntime` — Main game loop wrapper with scene management
- `AssetManager` — Texture loading and caching
- `InputSystem` — Keyboard/mouse input handling
- `Scene` — Base class for game scenes (maps, menus, combat)
- `AnimaRpgGame` — Game runtime for Game.Exe
- `TestScene` — Simple test scene with WASD/arrow movement

**Solution builds:** ✅ All 6 projects compile (net10.0)  
**Game runs:** ✅ TestScene opens window and responds to input

## Phase 2: Complete ✅

**Implemented:**
- `Character` — Full stats (health, attack, defense, magic, speed), inventory, equipment, XP/leveling, damage modification
- `InventoryItem` — Rarity, value, stack size, equipment slots, stat modifiers
- `Quest` — State machine, objectives with progress tracking
- `Entity` — Base class for all game objects with position/velocity
- `EventSystem` — Triggers, conditions, actions data model for map/dialogue events

**Base classes ready for user inheritance:** ✅

## Phase 3: Complete ✅

**Implemented:**
- `GameMap` — Tile data, layers, entities, collision checking
- `Tile` — Walkability, texture, animation properties
- `TileLayer` — Ground/object/overlay layers
- `MapEntity` — NPCs, chests, doors with properties
- `WorldScene` — Player movement with tile-based collision, WASD/arrow controls

**Test map:** ✅ 20x15 tile map with walls, walkable center  
**Game runs:** ✅ World scene renders and player moves with collision

## Phase 4: Complete ✅

**Implemented:**
- `CombatSystem` — Turn-based combat with speed-based turn order, attack/skill/item/flee actions
- `CombatScene` — Combat UI scene with action selection
- `CombatAction` — Attack, skill, item, flee action types
- `Skill` — Combat abilities with MP cost, power, targeting
- Combat hooks: OnCombatStart, OnCombatEnd called on all participants

**FF-style features:** ✅ Party vs enemies, turn order by speed, victory/defeat/flee states

## Phase 5: Complete ✅

**Implemented:**
- Avalonia packages added to Editor.Exe (Avalonia, Avalonia.Desktop, Avalonia.Themes.Fluent)
- `App.axaml` / `App.axaml.cs` — Avalonia application setup with Fluent theme
- `MainWindow.axaml` / `MainWindow.axaml.cs` — Main editor window with:
  - Menu bar (File, Edit, View, Help)
  - Toolbar (New, Open, Save, Maps, Characters, Items, Dialogues, Quests)
  - Left panel: Project browser tree view
  - Right panel: Editor content area
  - Status bar

**Editor runs:** ✅ Window opens with menu, toolbar, and project browser

## Phase 6: Complete ✅

**Implemented:**
- `InventorySystem` — Static helper for add/remove/use/equip/unequip items
- `SampleItems` — HealthPotion (consumable), IronSword (weapon), LeatherArmor (armor)
- Equipment slot system with stat bonuses from equipped items
- Item stacking support for consumables
- Avalonia Inventory tab in MainWindow with:
  - Item list (ListBox)
  - Item details panel (name, description, value, Use/Drop buttons)
  - Equipment display (weapon, armor with stats)

**Inventory system:** ✅ Add/remove/use/equip/unequip working  
**Editor UI:** ✅ Inventory tab added with sample items

## Phase 7: Complete ✅

**Implemented:**
- `DialogueNode` — Speaker, text, choices, conditions, actions
- `DialogueChoice` — Choice text, target node, conditions, actions
- `DialogueTree` — Collection of nodes with start node
- `DialogueSystem` — Playback engine with choice selection and auto-advance
- `DialogueScene` — In-game dialogue display with keyboard input
- `SampleDialogues` — Elder's quest example with branching choices
- Avalonia Dialogue tab in MainWindow with:
  - Dialogue tree list
  - Node editor (speaker, text, auto-advance)
  - Choice editor with target nodes

**Dialogue system:** ✅ Branching conversations with conditions and actions  
**Editor UI:** ✅ Dialogue tab with node and choice editing

## Phase 8: Complete ✅

**Implemented:**
- `QuestSystem` — Static helper for start/update/complete/fail quests
- `DefeatWolvesQuest` — Example combat quest (defeat 5 wolves)
- `CollectHerbsQuest` — Example collection quest (gather 10 herbs)
- Quest objective progress tracking with auto-completion check
- Avalonia Quest tab in MainWindow with:
  - Quest list
  - Quest editor (name, description, priority)
  - Objective editor with progress/target tracking

**Quest system:** ✅ Start, track progress, complete quests  
**Editor UI:** ✅ Quest tab with objective editing

## Phase 9: Complete ✅

**Implemented:**
- `ScriptLoader` — Loads user scripts from compiled DLLs using reflection
- `CreateCharacter`, `CreateItem`, `CreateQuest` — Factory methods for script types
- `GetCharacterTypes`, `GetItemTypes`, `GetQuestTypes` — Discovery methods
- Expanded `SampleScripts.cs` with:
  - `HeroCharacter` — Custom character with level-up stats and damage reduction
  - `HealthPotion` — Consumable item with use effects
  - `DragonSlayerQuest` — Example quest with custom completion

**Script system:** ✅ DLL loading and type instantiation working  
**Sample scripts:** ✅ Character, item, and quest examples complete

**Note:** MCP integration deferred to Phase 13 (post-MVP)

## Phase 10: Complete ✅

**Implemented:**
- `ProjectDatabase` — File-based JSON project storage (SoloDB package added but using simple file storage for MVP)
- Save/load project data to JSON file per project directory
- Database infrastructure ready for proper SoloDB integration when API is clarified

**Note:** SoloDB package added (1.1.0) but API compatibility issue encountered. Using simple file-based JSON storage for MVP. Can upgrade to full SoloDB schema later when API is verified.

**Persistence:** ✅ Project save/load working with file-based storage

## Phase 11: Complete ✅

**Implemented:**
- `ExportSystem` — Exports game projects for distribution
- `ExportGame()` — Creates distributable package with:
  - Assets directory (copied from project)
  - Data directory (JSON game data)
  - UserScripts.dll (if present)
  - Launch scripts (Linux .sh and Windows .bat)
  - README.txt with instructions
- `CreateZipArchive()` — Creates ZIP archive of exported game
- Cross-platform launchers (executable bit set on Linux)

**Export system:** ✅ Game packaging and deployment working

## Phase 12: Complete ✅ (MVP DONE!)

**Implemented:**
- `USER_GUIDE.md` — Comprehensive user documentation (installation, creating games, scripting API, tips)
- `samples/SampleGame/` — Complete sample game project with:
  - `Data/gamedata.json` — Characters, items, quests, maps, dialogues
  - `README.md` — Game overview and features
- Error handling added to `AssetManager.LoadTexture()` with logging
- Documentation covers all major systems (characters, items, quests, dialogues, combat)

**Documentation:** ✅ User guide complete  
**Sample game:** ✅ Demo project with all features  
**Error handling:** ✅ Improved asset loading errors

## 🎉 MVP COMPLETE! 🎉

**All 12 phases finished:**
- ✅ Phase 1: Core Runtime Foundation
- ✅ Phase 2: Game Engine Core
- ✅ Phase 3: World System
- ✅ Phase 4: Combat System
- ✅ Phase 5: Editor UI Foundation
- ✅ Phase 6: Inventory & Items
- ✅ Phase 7: Dialogue System
- ✅ Phase 8: Quest System
- ✅ Phase 9: User Scripting
- ✅ Phase 10: Database & Persistence
- ✅ Phase 11: Export & Deployment
- ✅ Phase 12: Polish & Documentation

**What's built:**
- Full MonoGame-based 2D RPG engine
- Avalonia editor with tabs for all game systems
- Turn-based combat, inventory, dialogue, quest systems
- User scripting via C# inheritance
- Project persistence and export system
- Complete documentation and sample game

**Next:** Phase 13 (post-MVP) — MCP Integration for story data imports from Anima

## Post-MVP Roadmap

**Phase 13: MCP Integration**
- Define MCP protocol for story data
- Implement MCP client in Editor
- Build import UI for characters, locations, dialogue
- Test integration with Anima

**Future Enhancements:**
- Real-time combat option
- Advanced map editor with tile painting
- Audio system (music, sound effects)
- Save/load game state during play
- Performance optimization
- More sample games and templates