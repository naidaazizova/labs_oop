using System;
using System.Collections.Generic;
using System.Linq;
using InventorySystem.Interfaces;

namespace InventorySystem.Patterns.Strategy
{
    public interface ISortStrategy
    {
        List<IItem> Sort(List<IItem> items);
    }
    
    public class SortByNameStrategy : ISortStrategy
    {
        public List<IItem> Sort(List<IItem> items)
        {
            return items.OrderBy(item => item.Name).ToList();
        }
    }
    
    public class SortByRarityStrategy : ISortStrategy
    {
        public List<IItem> Sort(List<IItem> items)
        {
            return items.OrderByDescending(item => item.Rarity).ToList();
        }
    }
}