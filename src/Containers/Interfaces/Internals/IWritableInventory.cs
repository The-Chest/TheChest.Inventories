using TheChest.Core.Containers.Interfaces;
using TheChest.Inventories.Containers.Events;

namespace TheChest.Inventories.Containers.Interfaces.InventoryInternals
{
    /// <summary>
    /// Defines operations for adding items to an inventory.
    /// </summary>
    /// <typeparam name="T">The type of item stored in the inventory.</typeparam>
    public interface IWritableInventory<T> : IContainer<T>
    {
        /// <summary>
        /// Raised when an amount of item is added to an index
        /// </summary>
        event InventoryAddEventHandler<T> OnAdd;

        #region Add
        /// <summary>
        /// Checks if <paramref name="items"/> can be added to any slot.
        /// </summary>
        /// <param name="items">An array of items to evaluate for addition to the inventory.</param>
        /// <returns><see langword="true"/> if ALL <paramref name="items"/> can be added; otherwise, <see langword="false"/>.</returns>
        bool CanAdd(params T[] items);

        /// <summary>
        /// Attempts to add the specified items to the Inventory.
        /// </summary>
        /// <param name="items">An array of items to add.</param>
        /// <returns><see langword="true"/> if all items were added successfully; otherwise, <see langword="false"/>.</returns>
        bool TryAdd(params T[] items);

        /// <summary>
        /// Adds and array of items in a avaliable slot
        /// </summary>
        /// <param name="items">Array of items to be added to any avaliable slot found</param>
        /// <returns>The items from param that were not possible to add</returns>
        void Add(params T[] items);
        #endregion

        #region AddAt
        /// <summary>
        /// Determines whether the specified item can be added at the given index.
        /// </summary>
        /// <param name="item">The item to evaluate for insertion at the specified index.</param>
        /// <param name="index">The zero-based index at which to check if the item can be added. Must be within the valid range of the collection.</param>
        /// <returns><see langword="true"/> if the item can be added at the specified index; otherwise, <see langword="false"/>.</returns>
        bool CanAddAt(T item, int index);

        /// <summary>
        /// Attempts to add the specified item at the given index in the collection.
        /// </summary>
        /// <remarks>
        /// This method does not throw an exception if the operation fails. Instead, it returns
        /// <see langword="false"/> to indicate failure.
        /// </remarks>
        /// <param name="item">The item to add to the inventory.</param>
        /// <param name="index">The zero-based index at which to insert the item.</param>
        /// <returns><see langword="true"/> if the <paramref name="item"/> was successfully added at the specified <paramref name="index"/>; otherwise, <see langword="false"/></returns>
        bool TryAddAt(T item, int index);

        /// <summary>
        /// <para>Adds an item in a specific slot </para>
        /// <para>This method return will change to void in future versions.</para>
        /// <para>Use <see cref="CanAddAt(T,int)"/> to check if the item can be added before calling this method.</para>
        /// </summary>
        /// <param name="item">Item to be added</param>
        /// <param name="index">Slot where the item will be added</param>
        /// <returns><see langword="true"/> if the <paramref name="item"/> could be added to the <paramref name="index"/></returns>
        void AddAt(T item, int index);
        #endregion
    }
}
