# Phase 2 Progress: Editor Refactor

**Date:** 2026-12-17  
**Status:** 🟡 In Progress

## What's Done

### ✅ GameSystems Layer (Phase 1 - Complete)
- Created `AnimaRpg.GameSystems` project
- Moved Character, InventoryItem, Quest from GameEngine to GameSystems
- Updated all references and namespaces
- Solution builds successfully

### ✅ Editor DTO Removal (Phase 2 - Partial)
- Removed editor DTOs: CharacterData, ItemData, QuestData, DialogueData
- Updated ProjectData to use real GameSystems types (Character, InventoryItem, Quest)
- Refactored ProjectDatabase to work with real game objects:
  - `SaveCharacter(Character character)` instead of `SaveCharacter(string id, string name, string type, string data)`
  - `SaveItem(InventoryItem item)` instead of old signature
  - `SaveQuest(Quest quest)` instead of old signature
  - Removed dialogue methods (dialogue system not yet implemented in editor)
- Editor project builds successfully

## What Remains

### ❌ EditorViewModel Updates
EditorViewModel.cs still uses old API and needs updates:

**Errors to fix:**
1. References to `.Type` property on Character and InventoryItem (doesn't exist)
2. References to `GetAllDialogues()` (removed)
3. Old Save method signatures: `SaveCharacter(id, name, type, data)` → `SaveCharacter(Character)`
4. UI binding collections (CharacterEntry, ItemEntry, QuestEntry) need to use real game types

**Files to update:**
- `src/AnimaRpg.Editor.Exe/EditorViewModel.cs` — Main refactor needed
- `src/AnimaRpg.Editor.Exe/EditorDataModels.cs` — May need updates or removal
- UI code that binds to these collections

### ❌ Asset Management
Not yet started:
- Update AssetManager to use GUID-based lookup
- Update game types to use `Guid SpriteId`, `Guid IconId`
- Create assets.json manifest loading
- Update editor to generate GUIDs when creating assets

### ❌ Editor UI for Real Types
Editor workspaces are still placeholders. Need to build:
- Character editor UI (stats, inventory, equipment)
- Item editor UI (properties, effects)
- Quest editor UI (objectives, state)

## Current Build Status

**Builds:** ✅ Editor library builds  
**Fails:** ❌ Editor.Exe (EditorViewModel has errors)

## Recommended Next Steps

1. **Fix EditorViewModel errors** — Update to use new ProjectDatabase API
2. **Remove or update EditorDataModels** — Decide if we keep UI wrappers or use game types directly
3. **Add asset management** — GUID-based asset references
4. **Build editor UI** — Replace workspace placeholders with real editors

## Files Changed

**Removed:**
- `src/AnimaRpg.Editor/Models/CharacterData.cs`
- `src/AnimaRpg.Editor/Models/ItemData.cs`
- `src/AnimaRpg.Editor/Models/QuestData.cs`
- `src/AnimaRpg.Editor/Models/DialogueData.cs`

**Modified:**
- `src/AnimaRpg.Editor/Models/ProjectData.cs` — Now uses GameSystems types
- `src/AnimaRpg.Editor/ProjectDatabase.cs` — Updated to use real game objects
- `src/AnimaRpg.Editor/AnimaRpg.Editor.csproj` — Now references GameSystems instead of GameEngine

**Created:**
- `src/AnimaRpg.GameSystems/` — New project with base game types
- `docs/phase1-complete.md` — Phase 1 documentation
- `docs/03-structure-redesign.md` — Full redesign plan