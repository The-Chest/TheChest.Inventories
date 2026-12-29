using TheChest.Inventories.Containers.Interfaces;

namespace TheChest.Inventories.Tests.Containers.Interfaces.Factories
{
    public interface IReadableInventoryFactory<T>
    {
        IReadableInventory<T> EmptyContainer(int size = 20);
        IReadableInventory<T> FullContainer(int size, T item);
        IReadableInventory<T> ShuffledItemContainer(int size, T item);
        IReadableInventory<T> ShuffledItemsContainer(int size, params T[] items);
    }
}
