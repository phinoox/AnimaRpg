using System.Text.Json.Serialization;

namespace AnimaRpg.GameSystems;

/// <summary>
/// Base class for all characters (player, NPCs, enemies).
/// Users inherit from this and override virtual methods to customize behavior.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(NpcCharacter), "npc")]
public abstract class Character
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Level { get; set; } = 1;
    public int Experience { get; set; }
    public int ExperienceToLevel { get; set; } = 100;

    public int MaxHealth { get; set; } = 100;
    public int CurrentHealth { get; set; } = 100;

    public int Attack { get; set; } = 10;
    public int Defense { get; set; } = 5;
    public int Magic { get; set; } = 5;
    public int Resistance { get; set; } = 3;
    public int Speed { get; set; } = 10;

    public List<InventoryItem> Inventory { get; } = new();
    public Dictionary<string, InventoryItem> Equipment { get; } = new();

    /// <summary>
    /// Called when the character levels up. Override for custom level-up logic.
    /// </summary>
    public virtual void OnLevelUp() { }

    /// <summary>
    /// Called when combat starts (entering battle). Override for battle preparation.
    /// </summary>
    public virtual void OnCombatStart() { }

    /// <summary>
    /// Called when combat ends (battle finished). Override for cleanup.
    /// </summary>
    public virtual void OnCombatEnd() { }

    /// <summary>
    /// Called when an item is equipped. Override for equip effects.
    /// </summary>
    public virtual void OnEquip(InventoryItem item) { }

    /// <summary>
    /// Called when an item is unequipped. Override for unequip effects.
    /// </summary>
    public virtual void OnUnequip(InventoryItem item) { }

    /// <summary>
    /// Called when the character takes damage. Override for damage modifiers.
    /// </summary>
    public virtual int ModifyIncomingDamage(int damage) => damage;

    /// <summary>
    /// Called when the character deals damage. Override for damage modifiers.
    /// </summary>
    public virtual int ModifyOutgoingDamage(int damage) => damage;

    /// <summary>
    /// Add experience points and handle level-ups.
    /// </summary>
    public void AddExperience(int amount)
    {
        Experience += amount;
        while (Experience >= ExperienceToLevel)
        {
            Experience -= ExperienceToLevel;
            Level++;
            ExperienceToLevel = (int)(ExperienceToLevel * 1.5f);
            OnLevelUp();
        }
    }

    /// <summary>
    /// Take damage, applying modifications.
    /// </summary>
    public void TakeDamage(int damage)
    {
        int modified = ModifyIncomingDamage(damage);
        CurrentHealth = Math.Max(0, CurrentHealth - modified);
    }

    /// <summary>
    /// Heal the character.
    /// </summary>
    public void Heal(int amount)
    {
        CurrentHealth = Math.Min(MaxHealth, CurrentHealth + amount);
    }

    /// <summary>
    /// Check if the character is alive.
    /// </summary>
    public bool IsAlive => CurrentHealth > 0;
}