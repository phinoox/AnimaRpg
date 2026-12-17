# AnimaRpg

A 2D RPG maker tool for Linux, built with MonoGame and C#.

## Documentation

- **[docs/01-architecture.md](docs/01-architecture.md)** — System architecture and design principles
- **[docs/02-action-plan.md](docs/02-action-plan.md)** — Phased action plan and open decisions

## Architecture

The project is divided into layered DLLs:

### Core Systems
- **AnimaRpg.BaseSystems** - MonoGame wrapper, assets, audio, input, save/load
- **AnimaRpg.GameEngine** - Game framework: base classes, event system, combat logic

### User Content
- **AnimaRpg.UserScripts** - User-written C# scripts that inherit from engine base classes

### Editor
- **AnimaRpg.Editor** - MCP client, database, conversion tools
- **AnimaRpg.Editor.Exe** - Editor executable (references all)

### Runtime
- **AnimaRpg.Game.Exe** - Game executable (references BaseSystems, GameEngine, UserScripts)

## Base Classes

Users inherit from these base classes in GameEngine:

- `Character` - OnLevelUp, OnCombatStart, OnCombatEnd, OnEquip, OnUnequip
- `InventoryItem` - OnUse, OnEquip, OnUnequip
- `Quest` - OnStart, OnObjectiveUpdate, OnComplete

## Building

```bash
dotnet build
```

## Design Principles

- Keep it simple
- C# scripting via inheritance (no custom code editor)
- FF-style: world exploration and combat strictly separated
- MCP integration for story data imports
- Future connection to Anima