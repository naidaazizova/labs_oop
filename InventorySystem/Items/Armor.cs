using System;
using InventorySystem.Enums;
using InventorySystem.Interfaces;

namespace InventorySystem.Items
{
    public class Armor : IItem, IEquippable, IUpgradable
    {
        public string Id { get; }
        public string Name { get; }
        public ItemType Type => ItemType.Armor;
        public ItemRarity Rarity { get; private set; }
        public int Weight { get; }
        public int Defense { get; private set; }
        
        public bool IsEquipped { get; private set; }
        
        public int Level { get; private set; } = 1;
        
        public Armor(string id, string name, int defense, ItemRarity rarity = ItemRarity.Common)
        {
            Id = id;
            Name = name;
            Defense = defense;
            Rarity = rarity;
            Weight = 3;
        }
        
        public void Equip()
        {
            IsEquipped = true;
        }
        
        public void Unequip()
        {
            IsEquipped = false;
        }
        
        public void Upgrade()
        {
            Level++;
            Defense = (int)(Defense * 1.15);
            
            if (Level >= 5) Rarity = ItemRarity.Epic;
            else if (Level >= 3) Rarity = ItemRarity.Rare;
        }
        
        public string GetInfo()
        {
            return $"{Name} (Lvl {Level}) - Defense: {Defense}, Rarity: {Rarity}, Equipped: {IsEquipped}";
        }
    }
}