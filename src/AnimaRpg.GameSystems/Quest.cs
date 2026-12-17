namespace AnimaRpg.GameSystems;

/// <summary>
/// Base class for all quests.
/// Users inherit from this and override virtual methods to customize quest logic.
/// </summary>
public abstract class Quest
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public QuestState State { get; set; } = QuestState.NotStarted;
    public int Priority { get; set; }

    public List<QuestObjective> Objectives { get; } = new();

    /// <summary>
    /// Called when the quest starts. Override for start logic.
    /// </summary>
    public virtual void OnStart() { }

    /// <summary>
    /// Called when an objective updates. Override for custom objective tracking.
    /// </summary>
    public virtual void OnObjectiveUpdate(QuestObjective objective) { }

    /// <summary>
    /// Called when the quest completes. Override for completion rewards.
    /// </summary>
    public virtual void OnComplete() { }

    /// <summary>
    /// Called when the quest fails. Override for failure logic.
    /// </summary>
    public virtual void OnFail() { }

    /// <summary>
    /// Check if all objectives are complete.
    /// </summary>
    public bool AreObjectivesComplete()
    {
        return Objectives.Count > 0 && Objectives.All(o => o.IsComplete);
    }
}

/// <summary>
/// Quest state in the quest lifecycle.
/// </summary>
public enum QuestState
{
    NotStarted,
    Active,
    Completed,
    Failed
}

/// <summary>
/// A single objective within a quest.
/// </summary>
public class QuestObjective
{
    public string Id { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CurrentProgress { get; set; }
    public int TargetProgress { get; set; } = 1;
    public bool IsComplete => CurrentProgress >= TargetProgress;
    public bool IsOptional { get; set; }
}