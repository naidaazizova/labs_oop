using System;
using InventorySystem.Inventory;

namespace InventorySystem.Patterns.State
{
    public interface IInventoryState
    {
        void Handle(InventoryManager context);
    }
    
    public class DefaultState : IInventoryState
    {
        public void Handle(InventoryManager context)
        {
            Console.WriteLine("Inventory: Default state - browsing items");
        }
    }
    
    public class EquipmentState : IInventoryState
    {
        public void Handle(InventoryManager context)
        {
            Console.WriteLine("Inventory: Equipment state - managing equipped items");
        }
    }
}