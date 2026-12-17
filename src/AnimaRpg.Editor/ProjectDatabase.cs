using System;
using System.Collections.Generic;
using System.IO;

namespace AnimaRpg.Editor;

/// <summary>
/// Simple JSON-based project database for storing game data.
/// (SoloDB API compatibility issue - using simple file-based storage for MVP)
/// </summary>
public class ProjectDatabase : IDisposable
{
    private readonly string _projectPath;
    private readonly string _dataFilePath;

    public ProjectDatabase(string projectPath)
    {
        _projectPath = projectPath;
        Directory.CreateDirectory(projectPath);
        _dataFilePath = Path.Combine(projectPath, "project.json");
    }

    // Simple save/load for MVP - will enhance with proper DB later
    public void SaveProject(string jsonData)
    {
        File.WriteAllText(_dataFilePath, jsonData);
    }

    public string? LoadProject()
    {
        if (File.Exists(_dataFilePath))
            return File.ReadAllText(_dataFilePath);
        return null;
    }

    public void Dispose()
    {
        // Cleanup if needed
    }
}