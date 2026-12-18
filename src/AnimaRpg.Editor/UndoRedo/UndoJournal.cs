using System.Text.Json;
using System.Text.Json.Serialization;

namespace AnimaRpg.Editor.UndoRedo;

/// <summary>
/// A single entry in the undo journal.
/// </summary>
public class JournalEntry
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("type")]
    public string CommandType { get; set; } = string.Empty;

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("data")]
    public Dictionary<string, object>? Data { get; set; }
}

/// <summary>
/// Manages persistent undo journal for crash recovery.
/// </summary>
public class UndoJournal
{
    private readonly string _journalPath;
    private readonly int _maxEntries;
    private readonly List<JournalEntry> _entries = new();

    public UndoJournal(string projectFolder, int maxEntries = 32)
    {
        _journalPath = Path.Combine(projectFolder, "undo.journal");
        _maxEntries = maxEntries;
    }

    /// <summary>
    /// Add a command to the journal (called after each edit).
    /// </summary>
    public void AddCommand(EditorCommand command)
    {
        var entry = new JournalEntry
        {
            Id = Guid.NewGuid(),
            CommandType = command.GetType().Name,
            Timestamp = DateTime.UtcNow,
            Description = command.Description
        };

        // Store command-specific data
        if (command is Commands.SpriteEditCommand spriteCmd)
        {
            entry.Data = new Dictionary<string, object>
            {
                ["SpriteId"] = spriteCmd.GetBeforeState().Id,
                ["Before"] = spriteCmd.GetBeforeState(),
                ["After"] = spriteCmd.GetAfterState()
            };
        }
        else if (command is Commands.AnimationEditCommand animCmd)
        {
            // For animations, we need the sprite ID - but we don't have direct access
            // Store animation data for now, will need to fix this
            entry.Data = new Dictionary<string, object>
            {
                ["AnimationId"] = animCmd.GetBeforeState().Id,
                ["Before"] = animCmd.GetBeforeState(),
                ["After"] = animCmd.GetAfterState()
            };
        }

        _entries.Add(entry);

        // Keep only the last N entries
        if (_entries.Count > _maxEntries)
        {
            _entries.RemoveAt(0);
        }
    }

    /// <summary>
    /// Save the journal to disk.
    /// </summary>
    public async Task SaveAsync(CancellationToken ct = default)
    {
        try
        {
            var lines = _entries.Select(e => JsonSerializer.Serialize(e));
            await File.WriteAllLinesAsync(_journalPath, lines, ct);
        }
        catch
        {
            // Ignore write errors — journal is best-effort
        }
    }

    /// <summary>
    /// Load the journal from disk.
    /// </summary>
    public async Task LoadAsync(CancellationToken ct = default)
    {
        _entries.Clear();

        if (!File.Exists(_journalPath))
            return;

        try
        {
            var lines = await File.ReadAllLinesAsync(_journalPath, ct);
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var entry = JsonSerializer.Deserialize<JournalEntry>(line);
                if (entry != null)
                {
                    _entries.Add(entry);
                }
            }
        }
        catch
        {
            // If journal is corrupt, start fresh
            _entries.Clear();
        }
    }

    /// <summary>
    /// Check if a journal exists (indicating unsaved changes).
    /// </summary>
    public bool HasJournal => File.Exists(_journalPath);

    /// <summary>
    /// Get the timestamp of the last journal entry.
    /// </summary>
    public DateTime? LastEntryTimestamp => _entries.LastOrDefault()?.Timestamp;

    /// <summary>
    /// Get all journal entries (for replay during crash recovery).
    /// </summary>
    public IReadOnlyList<JournalEntry> GetEntries() => _entries.AsReadOnly();

    /// <summary>
    /// Clear the journal (after successful save or user discard).
    /// </summary>
    public void Clear()
    {
        _entries.Clear();
        if (File.Exists(_journalPath))
        {
            try
            {
                File.Delete(_journalPath);
            }
            catch
            {
                // Ignore delete errors
            }
        }
    }
}