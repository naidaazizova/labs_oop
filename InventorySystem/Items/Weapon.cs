using System;
using InventorySystem.Enums;
using InventorySystem.Interfaces;

namespace InventorySystem.Items
{
    public class Weapon : IItem, IEquippable, IUpgradable
    {
        public string Id { get; }
        public string Name { get; }
        public ItemType Type => ItemType.Weapon;
        public ItemRarity Rarity { get; private set; }
        public int Weight { get; }
        public int Damage { get; private set; }
        
        public bool IsEquipped { get; private set; }
        
        public int Level { get; private set; } = 1;
        
        public Weapon(string id, string name, int damage, ItemRarity rarity = ItemRarity.Common)
        {
            Id = id;
            Name = name;
            Damage = damage;
            Rarity = rarity;
            Weight = 2;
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
            Damage = (int)(Damage * 1.2);
            
            if (Level >= 5) Rarity = ItemRarity.Epic;
            else if (Level >= 3) Rarity = ItemRarity.Rare;
        }
        
        public string GetInfo()
        {
            return $"{Name} (Lvl {Level}) - Damage: {Damage}, Rarity: {Rarity}, Equipped: {IsEquipped}";
        }
    }
}