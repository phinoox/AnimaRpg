using System;
using System.IO;
using AnimaRpg.Editor;
using AnimaRpg.Editor.Models;

namespace AnimaRpg.Tools;

/// <summary>
/// Command-line tool for importing assets into a project.
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        if (args.Length < 2)
        {
            Console.WriteLine("Usage: AnimaRpg.AssetsImport <project-path> <asset-folder> [asset-type]");
            Console.WriteLine("Example: AnimaRpg.AssetsImport ./MyGame ./assets Tile");
            return;
        }

        string projectPath = args[0];
        string assetFolder = args[1];
        AssetType assetType = args.Length > 2 ? Enum.Parse<AssetType>(args[2], true) : AssetType.Tile;

        if (!Directory.Exists(projectPath))
        {
            Console.WriteLine($"Error: Project path does not exist: {projectPath}");
            return;
        }

        if (!Directory.Exists(assetFolder))
        {
            Console.WriteLine($"Error: Asset folder does not exist: {assetFolder}");
            return;
        }

        var assetManager = new AssetManager(projectPath);
        int imported = 0;

        Console.WriteLine($"Importing assets from {assetFolder} as {assetType}...");

        // Find all image files
        string[] extensions = { "*.png", "*.jpg", "*.jpeg" };
        var files = extensions.SelectMany(ext => Directory.GetFiles(assetFolder, ext, SearchOption.AllDirectories));

        foreach (var file in files)
        {
            try
            {
                assetManager.ImportAsset(file, assetType);
                Console.WriteLine($"  Imported: {Path.GetFileName(file)}");
                imported++;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Failed: {Path.GetFileName(file)} - {ex.Message}");
            }
        }

        Console.WriteLine($"\nImported {imported} assets.");
        Console.WriteLine($"Manifest saved to: {Path.Combine(projectPath, "assets.json")}");
    }
}