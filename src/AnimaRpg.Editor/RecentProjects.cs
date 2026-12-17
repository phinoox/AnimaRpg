using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace AnimaRpg.Editor;

/// <summary>
/// Manages recently opened projects.
/// </summary>
public static class RecentProjects
{
    private const string RecentProjectsFile = ".animarpg_recent.json";
    private const int MaxRecentProjects = 10;

    private static readonly string AppDataPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "AnimaRpg");

    public static List<string> GetRecentProjects()
    {
        try
        {
            string filePath = Path.Combine(AppDataPath, RecentProjectsFile);
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
            }
        }
        catch
        {
            // Ignore errors, return empty list
        }
        return new List<string>();
    }

    public static void AddRecentProject(string projectPath)
    {
        try
        {
            Directory.CreateDirectory(AppDataPath);
            
            var recent = GetRecentProjects();
            recent.Remove(projectPath); // Remove if already exists
            recent.Insert(0, projectPath); // Add to top
            
            // Keep only max entries
            if (recent.Count > MaxRecentProjects)
            {
                recent = recent.GetRange(0, MaxRecentProjects);
            }

            string filePath = Path.Combine(AppDataPath, RecentProjectsFile);
            string json = JsonSerializer.Serialize(recent, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }
        catch
        {
            // Ignore errors
        }
    }

    public static void ClearRecentProjects()
    {
        try
        {
            string filePath = Path.Combine(AppDataPath, RecentProjectsFile);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
        catch
        {
            // Ignore errors
        }
    }
}