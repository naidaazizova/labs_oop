using System;
using System.Collections.Generic;
using System.Linq;
using InventorySystem.Interfaces;
using InventorySystem.Patterns.Strategy;
using InventorySystem.Patterns.State;

namespace InventorySystem.Inventory
{
    public class InventoryManager
    {
        private List<IItem> _items = new();
        private ISortStrategy _sortStrategy;
        private IInventoryState _state;
        
        public InventoryManager()
        {
            _state = new DefaultState();
            _sortStrategy = new SortByNameStrategy();
        }
        
        public void AddItem(IItem item)
        {
            _items.Add(item);
            Console.WriteLine($"Added: {item.Name}");
        }
        
        public void RemoveItem(string itemId)
        {
            var item = _items.FirstOrDefault(i => i.Id == itemId);
            if (item != null)
            {
                _items.Remove(item);
                Console.WriteLine($"Removed: {item.Name}");
            }
        }
        
        public void UseItem(string itemId)
        {
            var item = _items.FirstOrDefault(i => i.Id == itemId) as IUsable;
            item?.Use();
        }
        
        public void EquipItem(string itemId)
        {
            var item = _items.FirstOrDefault(i => i.Id == itemId) as IEquippable;
            item?.Equip();
        }
        
        public void UpgradeItem(string itemId)
        {
            var item = _items.FirstOrDefault(i => i.Id == itemId) as IUpgradable;
            item?.Upgrade();
        }
        
        public void SetSortStrategy(ISortStrategy strategy)
        {
            _sortStrategy = strategy;
        }
        
        public void SortInventory()
        {
            _items = _sortStrategy.Sort(_items);
        }
        
        public void SetState(IInventoryState state)
        {
            _state = state;
            _state.Handle(this);
        }
        
        public void DisplayInventory()
        {
            Console.WriteLine("\n=== INVENTORY ===");
            foreach (var item in _items)
            {
                Console.WriteLine(item.GetInfo());
            }
            Console.WriteLine($"Total items: {_items.Count}\n");
        }
        
        public List<IItem> GetItems() => _items;
    }
}