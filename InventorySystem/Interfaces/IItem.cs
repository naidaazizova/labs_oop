using InventorySystem.Enums;

namespace InventorySystem.Interfaces
{
    public interface IItem
    {
        string Id { get; }
        string Name { get; }
        ItemType Type { get; }
        ItemRarity Rarity { get; }
        int Weight { get; }
        
        string GetInfo();
    }
}