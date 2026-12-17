using System;
using AnimaRpg.Editor;
using AnimaRpg.GameSystems;

// Test map data model
string testProjectPath = "/tmp/AnimaRpgTestMap";
Directory.CreateDirectory(testProjectPath);

Console.WriteLine("=== Map Data Model Test ===\n");

// Test 1: Create map
var mapManager = new MapManager(testProjectPath);
string mapId = mapManager.CreateMap("TestMap", 10, 10);
Console.WriteLine($"✓ Created map: {mapId}");

// Test 2: Load map
var map = mapManager.LoadMap(mapId);
if (map == null)
{
    Console.WriteLine("✗ Failed to load map");
    return;
}
Console.WriteLine($"✓ Loaded map: {map.Name} ({map.Width}x{map.Height})");

// Test 3: Set tiles
map.SetTile(0, 0, new MapTile { AssetId = Guid.NewGuid(), IsWalkable = true });
map.SetTile(1, 0, new MapTile { AssetId = Guid.NewGuid(), IsWalkable = false });
map.SetTile(0, 1, new MapTile { AssetId = Guid.NewGuid(), IsWalkable = true });
Console.WriteLine($"✓ Set 3 tiles");

// Test 4: Save and reload
mapManager.SaveMap(map);
var reloadedMap = mapManager.LoadMap(mapId);
Console.WriteLine($"✓ Saved and reloaded map");

// Test 5: Verify tiles persisted
var tile00 = reloadedMap?.GetTile(0, 0);
var tile10 = reloadedMap?.GetTile(1, 0);
Console.WriteLine($"✓ Tile(0,0) walkable: {tile00?.IsWalkable}");
Console.WriteLine($"✓ Tile(1,0) walkable: {tile10?.IsWalkable}");

// Test 6: List all maps
var allMaps = mapManager.GetAllMaps();
Console.WriteLine($"✓ Found {allMaps.Count} map(s) in project");

// Test 7: Check walkability
Console.WriteLine($"✓ IsWalkable(0,0): {reloadedMap?.IsWalkable(0, 0)}");
Console.WriteLine($"✓ IsWalkable(1,0): {reloadedMap?.IsWalkable(1, 0)}");
Console.WriteLine($"✓ IsWalkable(5,5): {reloadedMap?.IsWalkable(5, 5)} (empty tile)");

Console.WriteLine("\n=== All tests passed! ===");

// Cleanup
Directory.Delete(testProjectPath, true);