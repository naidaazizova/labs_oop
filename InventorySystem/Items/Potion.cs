using System;
using InventorySystem.Enums;
using InventorySystem.Interfaces;

namespace InventorySystem.Items
{
    public class Potion : IItem, IUsable
    {
        public string Id { get; }
        public string Name { get; }
        public ItemType Type => ItemType.Potion;
        public ItemRarity Rarity { get; }
        public int Weight { get; }
        public int HealAmount { get; }
        
        public Potion(string id, string name, int healAmount)
        {
            Id = id;
            Name = name;
            HealAmount = healAmount;
            Rarity = ItemRarity.Common;
            Weight = 1;
        }
        
        public void Use()
        {
            Console.WriteLine($"Using {Name} to heal {HealAmount} HP");
        }
        
        public string GetInfo()
        {
            return $"{Name} - Heals: {HealAmount} HP";
        }
    }
}