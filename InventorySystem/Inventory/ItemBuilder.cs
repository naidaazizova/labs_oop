using System;
using InventorySystem.Enums;
using InventorySystem.Items;
using InventorySystem.Interfaces;

namespace InventorySystem.Inventory
{
    public class ItemBuilder
    {
        private string _id = "";
        private string _name = "";
        private ItemType _type;
        private ItemRarity _rarity = ItemRarity.Common;
        private int _value;
        
        public ItemBuilder SetId(string id)
        {
            _id = id;
            return this;
        }
        
        public ItemBuilder SetName(string name)
        {
            _name = name;
            return this;
        }
        
        public ItemBuilder SetType(ItemType type)
        {
            _type = type;
            return this;
        }
        
        public ItemBuilder SetRarity(ItemRarity rarity)
        {
            _rarity = rarity;
            return this;
        }
        
        public ItemBuilder SetValue(int value)
        {
            _value = value;
            return this;
        }
        
        public IItem Build()
        {
            return _type switch
            {
                ItemType.Weapon => new Weapon(_id, _name, _value, _rarity),
                ItemType.Armor => new Armor(_id, _name, _value, _rarity),
                ItemType.Potion => new Potion(_id, _name, _value),
                _ => throw new ArgumentException("Unknown item type")
            };
        }
    }
}
