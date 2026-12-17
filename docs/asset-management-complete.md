# Asset Management System

**Date:** 2026-12-17  
**Status:** ✅ Complete

## What Was Built

### 1. Asset Manifest (`AssetManifest.cs`)
- `AssetEntry` — Individual asset metadata (Id, Name, FilePath, Type, Width, Height)
- `AssetType` enum — Tile, Sprite, Icon, Background, Portrait
- `AssetManifest` — Container for all assets in a project

### 2. Asset Manager (`AssetManager.cs`)
- Loads/saves `assets.json` manifest per project
- Import assets with automatic GUID generation
- Query assets by type or ID
- Resolve asset paths relative to project root

### 3. CLI Import Tool (`tools/AnimaRpg.AssetsImport/`)
- Batch import assets from folder
- Usage: `dotnet run --project tools/AnimaRpg.AssetsImport -- <project-path> <asset-folder> [asset-type]`
- Supports PNG, JPG, JPEG files
- Recursively imports from subdirectories

## Project Structure

```
MyGame/
├── MyGame.agame          # Project settings + game data
├── assets.json           # Asset manifest (auto-generated)
├── Assets/
│   ├── tiles/
│   ├── sprites/
│   └── icons/
```

## Example: Importing Kenney RPG Pack

```bash
# Create test project
mkdir -p samples/TestGame

# Import all assets as tiles
dotnet run --project tools/AnimaRpg.AssetsImport -- samples/TestGame ./assets Tile

# Output:
# Importing assets from ./assets as Tile...
#   Imported: RPGpack_sheet.png
#   Imported: rpgTile004.png
#   ... (100+ tiles)
# Imported 100+ assets.
# Manifest saved to: samples/TestGame/assets.json
```

## Asset Manifest Format

```json
{
  "Assets": [
    {
      "Id": "550e8400-e29b-41d4-a716-446655440000",
      "Name": "rpgTile004",
      "FilePath": "assets/KenneyRPGpack/PNG/rpgTile004.png",
      "Type": "Tile",
      "Width": null,
      "Height": null
    }
  ]
}
```

## Next Steps

1. **Map Editor UI** — Display imported tiles in palette
2. **Map Canvas** — Paint tiles on grid (32x32)
3. **Tile Properties** — Walkability flags, collision
4. **Character Editor** — Assign sprites from asset manifest
5. **Embedded Assets** — Decide on packing strategy for premade content

## Files Created

- `src/AnimaRpg.Editor/Models/AssetManifest.cs`
- `src/AnimaRpg.Editor/AssetManager.cs`
- `tools/AnimaRpg.AssetsImport/Program.cs`
- `tools/AnimaRpg.AssetsImport/AnimaRpg.AssetsImport.csproj`
- `samples/TestGame/assets.json` (generated)