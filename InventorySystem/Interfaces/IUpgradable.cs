namespace InventorySystem.Interfaces
{
    public interface IUpgradable
    {
        void Upgrade();
        int Level { get; }
    }
}