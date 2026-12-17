using AnimaRpg.GameSystems;
namespace AnimaRpg.GameEngine;

/// <summary>
/// Manages quest state, objectives, and completion.
/// </summary>
public static class QuestSystem
{
    /// <summary>
    /// Start a quest for the player.
    /// </summary>
    public static void StartQuest(Character player, Quest quest)
    {
        quest.State = QuestState.Active;
        quest.OnStart();
    }

    /// <summary>
    /// Update quest objective progress.
    /// </summary>
    public static void UpdateObjective(Character player, Quest quest, string objectiveId, int amount = 1)
    {
        var objective = quest.Objectives.FirstOrDefault(o => o.Id == objectiveId);
        if (objective == null) return;

        objective.CurrentProgress += amount;
        quest.OnObjectiveUpdate(objective);

        // Check if all objectives are complete
        if (quest.AreObjectivesComplete())
        {
            CompleteQuest(player, quest);
        }
    }

    /// <summary>
    /// Complete a quest and give rewards.
    /// </summary>
    public static void CompleteQuest(Character player, Quest quest)
    {
        quest.State = QuestState.Completed;
        quest.OnComplete();
    }

    /// <summary>
    /// Fail a quest.
    /// </summary>
    public static void FailQuest(Character player, Quest quest)
    {
        quest.State = QuestState.Failed;
        quest.OnFail();
    }

    /// <summary>
    /// Get all active quests for a character.
    /// </summary>
    public static List<Quest> GetActiveQuests(Character player)
    {
        // In a real implementation, this would query a quest log
        // For now, return empty list
        return new List<Quest>();
    }

    /// <summary>
    /// Check if a quest is active.
    /// </summary>
    public static bool IsQuestActive(Quest quest)
    {
        return quest.State == QuestState.Active;
    }

    /// <summary>
    /// Check if a quest is completed.
    /// </summary>
    public static bool IsQuestCompleted(Quest quest)
    {
        return quest.State == QuestState.Completed;
    }
}

/// <summary>
/// Example quest: Defeat the Forest Wolves.
/// </summary>
public class DefeatWolvesQuest : Quest
{
    public DefeatWolvesQuest()
    {
        Id = "defeat_wolves";
        Name = "Defeat the Forest Wolves";
        Description = "The village is under attack from wolves. Defeat 5 of them.";
        Priority = 1;

        Objectives.Add(new QuestObjective
        {
            Id = "kill_wolves",
            Description = "Defeat forest wolves",
            TargetProgress = 5
        });
    }

    public override void OnComplete()
    {
        // Give reward: 100 gold and experience
        // In real implementation, this would add items/money to player
    }
}

/// <summary>
/// Example quest: Collect Herbs.
/// </summary>
public class CollectHerbsQuest : Quest
{
    public CollectHerbsQuest()
    {
        Id = "collect_herbs";
        Name = "Gather Healing Herbs";
        Description = "The healer needs 10 healing herbs from the forest.";
        Priority = 2;

        Objectives.Add(new QuestObjective
        {
            Id = "collect_herbs",
            Description = "Gather healing herbs",
            TargetProgress = 10
        });
    }

    public override void OnComplete()
    {
        // Give reward: 5 Health Potions
    }
}