using TheChest.Core.Containers.Interfaces;
using TheChest.Inventories.Containers.Events;

namespace TheChest.Inventories.Containers.Interfaces.InventoryInternals
{
    /// <summary>
    /// Defines read operations for an inventory container.
    /// </summary>
    /// <typeparam name="T">The type of items stored in the inventory.</typeparam>
    public interface IReadableInventory<T> : IContainer<T>
    {
        /// <summary>
        /// Raised when an amount of item is requested from an index of the inventory
        /// </summary>
        event InventoryGetEventHandler<T> OnGet;

        /// <summary>
        /// Attempts to retrieve the item from the specified slot.
        /// </summary>
        /// <param name="index">The zero-based index of the slot to retrieve the item from.</param>
        /// <param name="item">When this method returns <see langword="true"/>, contains the retrieved item; otherwise, the default value for <typeparamref name="T"/>.</param>
        /// <returns><see langword="true"/> if an item was retrieved; otherwise, <see langword="false"/>.</returns>
        bool TryGet(int index, out T item);
        /// <summary>
        /// Attempts to retrieve the specified amount of matching items from the inventory.
        /// </summary>
        /// <param name="item">The item to retrieve.</param>
        /// <param name="amount">The number of matching items to retrieve.</param>
        /// <param name="items">When this method returns <see langword="true"/>, contains the retrieved items; otherwise, the default value for the type.</param>
        /// <returns><see langword="true"/> if the requested items were retrieved; otherwise, <see langword="false"/>.</returns>
        bool TryGet(T item, int amount, out T[] items);

        /// <summary>
        /// Checks whether an item can be retrieved from the specified slot.
        /// </summary>
        /// <param name="index">The zero-based index of the slot to check.</param>
        /// <returns><see langword="true"/> if an item can be retrieved from the slot; otherwise, <see langword="false"/>.</returns>
        bool CanGet(int index);
        /// <summary>
        /// Checks whether the specified amount of the item can be retrieved from the inventory at the specified index.
        /// </summary>
        /// <param name="item">The item to retrieve.</param>
        /// <param name="amount">The number of matching items to retrieve.</param>
        /// <returns><see langword="true"/> if the requested items can be retrieved; otherwise, <see langword="false"/>.</returns>
        bool CanGet(T item, int amount);

        /// <summary>
        /// Gets an item inside a slot
        /// </summary>
        /// <param name="index">Slot's inventory to be searched</param>
        /// <returns>An item inside of the <paramref name="index"/> Slot</returns>
        T Get(int index);
        /// <summary>
        /// Gets an item inside the inventory
        /// </summary>
        /// <param name="item">The item to be searched</param>
        /// <returns>First item found that is equal <paramref name="item"/></returns>
        T Get(T item);
        /// <summary>
        /// Gets an amount of items in the inventory
        /// </summary>
        /// <param name="item">Item to be found</param>
        /// <param name="amount">Amount to be returned</param>
        /// <returns>An array with the <paramref name="amount"/> of items equal to <paramref name="item"/></returns>
        T[] Get(T item, int amount);
        /// <summary>
        /// Get all Item of the selected type from all slots
        /// </summary>
        /// <param name="item">Item to be search</param>
        /// <returns>An array with all items that are equal to <paramref name="item"/> in the inventory</returns>
        T[] GetAll(T item);

        /// <summary>
        /// Gets every item from inventory
        /// </summary>
        /// <returns>Returns an Array of items</returns>
        T[] Clear();
    }
}
