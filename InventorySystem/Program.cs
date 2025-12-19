using System;
using InventorySystem.Inventory;
using InventorySystem.Enums;
using InventorySystem.Items;
using InventorySystem.Patterns.Strategy;
using InventorySystem.Patterns.State;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== RPG INVENTORY SYSTEM DEMO ===\n");
        
        var inventory = new InventoryManager();
        var builder = new ItemBuilder();
        
        // Создаем 3 предмета
        var sword = builder.SetId("1").SetName("Steel Sword")
            .SetType(ItemType.Weapon).SetValue(15).Build();
            
        var armor = builder.SetId("2").SetName("Iron Armor")
            .SetType(ItemType.Armor).SetValue(10).Build();
            
        var potion = builder.SetId("3").SetName("Health Potion")
            .SetType(ItemType.Potion).SetValue(25).Build();
        
        // Добавляем
        inventory.AddItem(sword);
        inventory.AddItem(armor);
        inventory.AddItem(potion);
        
        Console.WriteLine("\n--- Initial Inventory ---");
        inventory.DisplayInventory();
        
        // Демонстрация возможностей
        Console.WriteLine("1. Equipping the sword...");
        inventory.EquipItem("1");
        
        Console.WriteLine("\n2. Using the potion...");
        inventory.UseItem("3");
        
        Console.WriteLine("\n3. Upgrading armor twice...");
        inventory.UpgradeItem("2");
        inventory.UpgradeItem("2");
        
        Console.WriteLine("\n4. Sorting by rarity...");
        inventory.SetSortStrategy(new SortByRarityStrategy());
        inventory.SortInventory();
        
        Console.WriteLine("\n5. Switching to equipment state...");
        inventory.SetState(new EquipmentState());
        
        Console.WriteLine("\n--- Final Inventory ---");
        inventory.DisplayInventory();
        
        Console.WriteLine("=== DEMO COMPLETE ===");
    }
}