using AnimaRpg.GameSystems;
namespace AnimaRpg.UserScripts;

using AnimaRpg.GameSystems;

/// <summary>
/// Example: A custom character class that users would write
/// </summary>
public class HeroCharacter : Character
{
    public HeroCharacter()
    {
        Name = "Hero";
        MaxHealth = 150;
        CurrentHealth = 150;
        Attack = 15;
        Defense = 8;
    }

    public override void OnLevelUp()
    {
        // Custom level-up logic
        Console.WriteLine($"{Name} leveled up to {Level}!");
        MaxHealth += 10;
        CurrentHealth = MaxHealth;
        Attack += 2;
        Defense += 1;
    }

    public override void OnCombatStart()
    {
        // Custom combat start logic
        Console.WriteLine($"{Name} enters combat!");
    }

    public override int ModifyIncomingDamage(int damage)
    {
        // Hero takes 10% less damage
        return (int)(damage * 0.9f);
    }
}

/// <summary>
/// Example: A custom item class
/// </summary>
public class HealthPotion : InventoryItem
{
    public HealthPotion()
    {
        Name = "Health Potion";
        Description = "Restores 50 HP";
        Value = 25;
        MaxStackSize = 99;
    }

    public override void OnUse(Character user)
    {
        user.Heal(50);
        Console.WriteLine($"{user.Name} used {Name} and restored 50 HP!");
    }
}

/// <summary>
/// Example: A custom quest
/// </summary>
public class DragonSlayerQuest : Quest
{
    public DragonSlayerQuest()
    {
        Id = "dragon_slayer";
        Name = "Slay the Dragon";
        Description = "The ancient dragon threatens the kingdom. Defeat it!";
        Priority = 10;

        Objectives.Add(new QuestObjective
        {
            Id = "defeat_dragon",
            Description = "Defeat the ancient dragon",
            TargetProgress = 1
        });
    }

    public override void OnComplete()
    {
        Console.WriteLine("Quest completed! The kingdom is saved!");
        // Give legendary reward
    }
}