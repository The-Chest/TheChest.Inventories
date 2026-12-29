using TheChest.Inventories.Containers.Interfaces.InventoryInternals;

namespace TheChest.Inventories.Containers.Interfaces
{
    /// <summary>
    /// Defines an inventory that supports reading, writing, replacing, and moving items.
    /// </summary>
    /// <typeparam name="T">The type of items stored in the inventory.</typeparam>
    public interface IInventory<T> : 
        IReadableInventory<T>, IWritableInventory<T>, 
        IReplaceableInventory<T>, IMovableInventory<T>
    { }
}
