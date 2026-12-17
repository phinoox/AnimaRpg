namespace AnimaRpg.GameSystems;

/// <summary>
/// Base class for all inventory items (weapons, armor, consumables, quests).
/// Users inherit from this and override virtual methods to customize behavior.
/// </summary>
public abstract class InventoryItem
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ItemRarity Rarity { get; set; } = ItemRarity.Common;
    public int Value { get; set; }
    public int StackSize { get; set; } = 1;
    public int MaxStackSize { get; set; } = 99;
    public bool IsEquippable { get; set; }
    public EquipmentSlot? EquipSlot { get; set; }

    /// <summary>
    /// Called when the item is used. Override for use effects (heal, buff, etc).
    /// </summary>
    public virtual void OnUse(Character user) { }

    /// <summary>
    /// Called when the item is equipped. Override for equip effects.
    /// </summary>
    public virtual void OnEquip(Character user) { }

    /// <summary>
    /// Called when the item is unequipped. Override for unequip effects.
    /// </summary>
    public virtual void OnUnequip(Character user) { }

    /// <summary>
    /// Get stat modifiers this item provides when equipped.
    /// Override to add equipment bonuses.
    /// </summary>
    public virtual Dictionary<string, int> GetStatModifiers() => new();
}

/// <summary>
/// Item rarity tiers.
/// </summary>
public enum ItemRarity
{
    Common,
    Uncommon,
    Rare,
    Epic,
    Legendary
}

/// <summary>
/// Equipment slot types.
/// </summary>
public enum EquipmentSlot
{
    Weapon,
    Shield,
    Helmet,
    Armor,
    Gloves,
    Boots,
    Accessory1,
    Accessory2
}