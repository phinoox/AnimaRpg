using AnimaRpg.GameSystems;
namespace AnimaRpg.GameEngine;

/// <summary>
/// Manages character inventories and equipment.
/// </summary>
public static class InventorySystem
{
    /// <summary>
    /// Add an item to a character's inventory.
    /// </summary>
    public static void AddItem(Character character, InventoryItem item, int quantity = 1)
    {
        // Check if item is stackable and already in inventory
        var existingItem = character.Inventory.FirstOrDefault(i => i.Id == item.Id && i.MaxStackSize > 1);
        
        if (existingItem != null && quantity > 0)
        {
            existingItem.StackSize += quantity;
        }
        else
        {
            item.StackSize = quantity;
            character.Inventory.Add(item);
        }
    }

    /// <summary>
    /// Remove an item from a character's inventory.
    /// </summary>
    public static bool RemoveItem(Character character, InventoryItem item, int quantity = 1)
    {
        var inventoryItem = character.Inventory.FirstOrDefault(i => i.Id == item.Id);
        if (inventoryItem == null) return false;

        inventoryItem.StackSize -= quantity;
        if (inventoryItem.StackSize <= 0)
        {
            character.Inventory.Remove(inventoryItem);
        }

        return true;
    }

    /// <summary>
    /// Use an item from inventory.
    /// </summary>
    public static bool UseItem(Character character, InventoryItem item)
    {
        var inventoryItem = character.Inventory.FirstOrDefault(i => i.Id == item.Id);
        if (inventoryItem == null) return false;

        inventoryItem.OnUse(character);

        // Consume if stack size is 1 or item is consumable
        if (inventoryItem.StackSize <= 1 || IsConsumable(inventoryItem))
        {
            RemoveItem(character, item, 1);
        }
        else
        {
            inventoryItem.StackSize--;
        }

        return true;
    }

    /// <summary>
    /// Equip an item to a character.
    /// </summary>
    public static bool EquipItem(Character character, InventoryItem item)
    {
        if (!item.IsEquippable || item.EquipSlot == null) return false;

        var inventoryItem = character.Inventory.FirstOrDefault(i => i.Id == item.Id);
        if (inventoryItem == null) return false;

        // Unequip current item in that slot
        if (character.Equipment.ContainsKey(item.EquipSlot.Value.ToString()))
        {
            var currentEquipped = character.Equipment[item.EquipSlot.Value.ToString()];
            UnequipItem(character, currentEquipped);
        }

        character.Equipment[item.EquipSlot.Value.ToString()] = inventoryItem;
        inventoryItem.OnEquip(character);
        character.OnEquip(inventoryItem);

        return true;
    }

    /// <summary>
    /// Unequip an item from a character.
    /// </summary>
    public static bool UnequipItem(Character character, InventoryItem item)
    {
        if (item.EquipSlot == null) return false;

        string slotKey = item.EquipSlot.Value.ToString();
        if (!character.Equipment.ContainsKey(slotKey)) return false;

        character.Equipment.Remove(slotKey);
        item.OnUnequip(character);
        character.OnUnequip(item);

        return true;
    }

    /// <summary>
    /// Get all stat bonuses from equipped items.
    /// </summary>
    public static Dictionary<string, int> GetEquipmentBonuses(Character character)
    {
        var bonuses = new Dictionary<string, int>();

        foreach (var item in character.Equipment.Values)
        {
            var itemBonuses = item.GetStatModifiers();
            foreach (var bonus in itemBonuses)
            {
                if (bonuses.ContainsKey(bonus.Key))
                    bonuses[bonus.Key] += bonus.Value;
                else
                    bonuses[bonus.Key] = bonus.Value;
            }
        }

        return bonuses;
    }

    private static bool IsConsumable(InventoryItem item)
    {
        // Items with OnUse that don't have equip slot are consumable
        return !item.IsEquippable;
    }
}