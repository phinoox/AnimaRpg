using AnimaRpg.GameSystems;
namespace AnimaRpg.GameEngine;

/// <summary>
/// Example consumable item: Health Potion.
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
    }
}

/// <summary>
/// Example weapon: Iron Sword.
/// </summary>
public class IronSword : InventoryItem
{
    public IronSword()
    {
        Name = "Iron Sword";
        Description = "A basic iron sword";
        Value = 100;
        IsEquippable = true;
        EquipSlot = EquipmentSlot.Weapon;
    }

    public override Dictionary<string, int> GetStatModifiers()
    {
        return new Dictionary<string, int>
        {
            ["Attack"] = 10
        };
    }
}

/// <summary>
/// Example armor: Leather Armor.
/// </summary>
public class LeatherArmor : InventoryItem
{
    public LeatherArmor()
    {
        Name = "Leather Armor";
        Description = "Basic leather armor";
        Value = 75;
        IsEquippable = true;
        EquipSlot = EquipmentSlot.Armor;
    }

    public override Dictionary<string, int> GetStatModifiers()
    {
        return new Dictionary<string, int>
        {
            ["Defense"] = 5
        };
    }
}