using System.IO.Compression;
using System.Text.Json;

namespace AnimaRpg.Editor;

/// <summary>
/// Exports game projects for distribution.
/// </summary>
public static class ExportSystem
{
    /// <summary>
    /// Export a game project to a distributable package.
    /// </summary>
    public static void ExportGame(string projectPath, string outputPath, string gameName)
    {
        Console.WriteLine($"Exporting game: {gameName}");

        // Create export directory
        string exportDir = Path.Combine(outputPath, gameName);
        Directory.CreateDirectory(exportDir);

        // 1. Copy assets
        string assetsSource = Path.Combine(projectPath, "Assets");
        string assetsDest = Path.Combine(exportDir, "Assets");
        if (Directory.Exists(assetsSource))
        {
            CopyDirectory(assetsSource, assetsDest);
        }

        // 2. Export game data as JSON
        string dataDir = Path.Combine(exportDir, "Data");
        Directory.CreateDirectory(dataDir);
        
        var projectData = LoadProjectData(projectPath);
        string jsonData = JsonSerializer.Serialize(projectData, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(Path.Combine(dataDir, "gamedata.json"), jsonData);

        // 3. Copy user scripts DLL if exists
        string scriptsSource = Path.Combine(projectPath, "UserScripts.dll");
        if (File.Exists(scriptsSource))
        {
            File.Copy(scriptsSource, Path.Combine(exportDir, "UserScripts.dll"), true);
        }

        // 4. Create game launcher script
        string launcherPath = Path.Combine(exportDir, "launch.sh");
        File.WriteAllText(launcherPath, @"#!/bin/bash
cd ""$(dirname ""$0"")""
dotnet AnimaRpg.Game.Exe.dll
");
        
        // Make executable on Linux
        if (!OperatingSystem.IsWindows())
        {
            File.SetUnixFileMode(launcherPath,
                UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute |
                UnixFileMode.GroupRead | UnixFileMode.GroupExecute |
                UnixFileMode.OtherRead | UnixFileMode.OtherExecute);
        }

        // 5. Create Windows launcher
        string windowsLauncherPath = Path.Combine(exportDir, "launch.bat");
        File.WriteAllText(windowsLauncherPath, @"@echo off
cd /d ""%~dp0""
dotnet AnimaRpg.Game.Exe.dll
pause
");

        // 6. Create README
        string readmePath = Path.Combine(exportDir, "README.txt");
        string separator = new string('=', gameName.Length);
        File.WriteAllText(readmePath, $@"{gameName}
{separator}

Thanks for playing!

To launch the game:
- Linux: Run ./launch.sh
- Windows: Run launch.bat

Requirements:
- .NET 10.0 Runtime

Project exported on: {DateTime.Now:yyyy-MM-dd HH:mm:ss}
");

        Console.WriteLine($"Game exported to: {exportDir}");
    }

    private static object LoadProjectData(string projectPath)
    {
        string projectFile = Path.Combine(projectPath, "project.json");
        if (File.Exists(projectFile))
        {
            string json = File.ReadAllText(projectFile);
            return JsonSerializer.Deserialize<Dictionary<string, object>>(json) ?? new Dictionary<string, object>();
        }
        return new Dictionary<string, object>();
    }

    private static void CopyDirectory(string sourceDir, string destDir)
    {
        Directory.CreateDirectory(destDir);

        foreach (string file in Directory.GetFiles(sourceDir))
        {
            string fileName = Path.GetFileName(file);
            string destFile = Path.Combine(destDir, fileName);
            File.Copy(file, destFile, true);
        }

        foreach (string dir in Directory.GetDirectories(sourceDir))
        {
            string dirName = Path.GetFileName(dir);
            string destSubDir = Path.Combine(destDir, dirName);
            CopyDirectory(dir, destSubDir);
        }
    }

    /// <summary>
    /// Create a compressed ZIP archive of the exported game.
    /// </summary>
    public static void CreateZipArchive(string exportPath, string zipPath)
    {
        if (File.Exists(zipPath))
        {
            File.Delete(zipPath);
        }

        ZipFile.CreateFromDirectory(exportPath, zipPath);
        Console.WriteLine($"Created archive: {zipPath}");
    }
}