# AnimaRpg Action Plan

## Resolved Decisions

1. **Database strategy** — ✅ **SoloDB** (per-project files, good concurrency)
2. **Editor UI framework** — ✅ **Avalonia** (desktop app)
3. **Combat system** — ✅ **Both, starting with turn-based**
4. **MCP server protocol** — ⏸️ **Skipped for MVP** (add later)

---

## Phase 1: Core Runtime Foundation
*Goal: Get MonoGame running and rendering a simple scene*

1.1. **Set up BaseSystems project with MonoGame** — Initialize GameRuntime, create a basic game window  
1.2. **Implement AssetManager** — Load sprites from files, cache textures  
1.3. **Create InputSystem** — Handle keyboard/mouse input events  
1.4. **Build basic scene system** — Scene loading, scene switching  
1.5. **Test rendering** — Display a sprite on screen, handle input  

---

## Phase 2: Game Engine Core
*Goal: Implement the base event and entity systems*

2.1. **Design EventSystem** — Triggers, conditions, actions data model  
2.2. **Implement base Character class** — Properties, virtual methods, event hooks  
2.3. **Implement InventoryItem class** — Properties, virtual methods  
2.4. **Implement Quest class** — Properties, virtual methods  
2.5. **Create Entity base class** — Common properties for all game entities  
2.6. **Test base classes** — Write sample scripts, verify inheritance works  

---

## Phase 3: World System
*Goal: Map editor and world exploration*

3.1. **Design map data structure** — Tiles, layers, events, spawn points  
3.2. **Implement TileMap renderer** — Draw tile grid, handle tile layers  
3.3. **Create collision system** — Walkable tiles, barriers  
3.4. **Implement NPC spawning** — Place NPCs on map, handle interaction  
3.5. **Build map editor logic** — Add/remove tiles, place events  
3.6. **Test world exploration** — Walk around a map, talk to NPCs  

---

## Phase 4: Combat System
*Goal: FF-style separated combat*

4.1. **Design combat data model** — Parties, enemies, actions, damage formulas  
4.2. **Implement CombatSystem** — Turn order, action execution, damage calculation  
4.3. **Create combat UI** — HP bars, action menu, enemy sprites  
4.4. **Implement combat events** — OnCombatStart, OnCombatEnd hooks  
4.5. **Test combat flow** — Enter combat from world, fight, exit  

---

## Phase 5: Editor UI Foundation
*Goal: Set up Avalonia editor framework early so UI can be built alongside game systems*

5.1. **Add Avalonia packages** — Install Avalonia.Desktop, Avalonia.Controls to Editor.Exe
5.2. **Create main editor window** — Menu, toolbar, panels layout
5.3. **Build project browser** — File tree, project settings panel
5.4. **Add SoloDB integration** — Wire up SoloDB for project persistence
5.5. **Test editor startup** — Launch editor, create new project, save/load

---

## Phase 6: Inventory & Items
*Goal: Item management and equipment*

6.1. **Implement InventorySystem** — Add/remove items, stack management
6.2. **Create equipment system** — Equip/unequip slots, stat modifiers
6.3. **Implement item usage** — Consume items, apply effects
6.4. **Build inventory editor UI** — Item list, equip screen, item details (Avalonia)
6.5. **Test inventory flow** — Collect items, equip gear, use consumables

---

## Phase 7: Dialogue System
*Goal: NPC conversations and story flow*

7.1. **Design dialogue data model** — Nodes, choices, conditions, effects
7.2. **Implement DialogueSystem** — Parse dialogue trees, handle branching
7.3. **Build dialogue editor UI** — Tree view, node editing (Avalonia)
7.4. **Implement dialogue effects** — Change variables, start quests, give items
7.5. **Test dialogue flow** — Talk to NPC, make choices, see effects

---

## Phase 8: Quest System
*Goal: Quest tracking and objectives*

8.1. **Implement QuestSystem** — Track quest state, objectives, completion
8.2. **Build quest editor UI** — Objectives, rewards, triggers (Avalonia)
8.3. **Implement quest triggers** — Start quests from dialogue/events
8.4. **Test quest flow** — Accept quest, complete objectives, turn in

---

## Phase 9: User Scripting
*Goal: User-written C# scripts (MCP skipped for MVP)*

9.1. **Design script compilation** — How editor compiles user scripts
9.2. **Implement script loader** — Load UserScripts.dll at runtime
9.3. **Test script integration** — User scripts override base class methods
9.4. **Build script manager UI** — Script templates, compilation status (Avalonia)

**Note:** MCP integration deferred to post-MVP. Add MCP client and data import when ready.

---

## Phase 10: Database & Persistence
*Goal: Store and load game projects*

10.1. **Design schema** — Tables/collections for all game data
10.2. **Implement SaveSystem** — Serialize/deserialize game state
10.3. **Implement project save/load** — Save editor project, load in game
10.4. **Test persistence** — Create project, save, load, continue

---

## Phase 11: Export & Deployment
*Goal: Package games for distribution*

11.1. **Design export format** — What files get packaged
11.2. **Implement export system** — Bundle assets, data, scripts
11.3. **Create Game.exe launcher** — Load exported game project
11.4. **Test export flow** — Export game, run standalone
11.5. **Optimize build** — Strip debug data, compress assets

---

## Phase 12: Polish & Documentation
*Goal: Make it usable and document the system*

12.1. **Write user documentation** — How to create games
12.2. **Create sample game** — Demonstrate all features
12.3. **Add error handling** — Graceful failures, validation
12.4. **Performance optimization** — Profile and optimize hot paths
12.5. **Write API documentation** — For users writing scripts

---

## Phase 13: Post-MVP — MCP Integration
*Goal: Import story data from Anima via MCP server*

13.1. **Define MCP protocol** — What tools/data the MCP server exposes
13.2. **Implement MCP client** — Connect to external MCP server in Editor
13.3. **Build import UI** — Import characters, locations, dialogue from MCP
13.4. **Test MCP import** — Import story data from Anima

---

## Verification

After each phase, verify:
- Code compiles without errors
- Unit tests pass
- Manual testing confirms feature works
- No regressions in previous phases

---

## Next Steps

1. Start with Phase 1 (Core Runtime Foundation)
2. Build incrementally, testing each phase before moving on
3. Phase 5 (Editor UI) comes early so Avalonia can be built alongside game systems
4. MCP integration deferred to Phase 13 (post-MVP)