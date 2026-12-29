using TheChest.Inventories.Containers.Interfaces;

namespace TheChest.Inventories.Tests.Containers.Interfaces.Factories
{
    public interface IReadOnlyInventoryFactory<T>
    {
        IReadOnlyInventory<T> EmptyContainer(int size = 20);
        IReadOnlyInventory<T> FullContainer(int size, T item);
        IReadOnlyInventory<T> ShuffledItemContainer(int size, T item);
        IReadOnlyInventory<T> ShuffledItemsContainer(int size, params T[] items);
    }
}
