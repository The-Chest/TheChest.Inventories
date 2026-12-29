using TheChest.Core.Containers.Interfaces;
using TheChest.Inventories.Containers.Events;

namespace TheChest.Inventories.Containers.Interfaces.InventoryInternals
{
    /// <summary>
    /// Provides operations for replacing items at specific inventory slots.
    /// </summary>
    /// <remarks>It's not recommended to use this interface directly, use <see cref="IInventory{T}"/> instead</remarks>
    /// <typeparam name="T">The type of items stored in the inventory.</typeparam>
    public interface IReplaceableInventory<T> : IContainer<T>
    {
        /// <summary>
        /// Raised when an item is replaced in a specific slot
        /// </summary>
        event InventoryReplaceEventHandler<T> OnReplace;
        /// <summary>
        /// Checks if an item can be replaced in a specific slot
        /// </summary>
        /// <param name="item">Item to be checked to ocupy the slot on <paramref name="index"/></param>
        /// <param name="index">The index of the slot to be checked for replacement</param>
        /// <returns><see langword="true"/> if the <paramref name="item"/> can be replaced in the <paramref name="index"/> slot; otherwise, <see langword="false"/>.</returns>
        bool CanReplace(T item, int index);
        /// <summary>
        /// Tries to replace an item in a specific slot
        /// </summary>
        /// <param name="item">The item to be placed in the specified slot</param>
        /// <param name="index">The index of the slot where the item will be placed</param>
        /// <param name="oldItem">When this method returns <see langword="true"/>, contains the item that was replaced, if the replacement was successful; otherwise, the default value for the type of the item.</param>
        /// <returns><see langword="true"/> if the item was successfully replaced; otherwise, <see langword="false"/>.</returns>
        bool TryReplace(T item, int index, out T oldItem);
        /// <summary>
        /// Replaces an item in a specific slot
        /// </summary>
        /// <param name="item">The item that will now ocupy the slot on <paramref name="index"/></param>
        /// <param name="index">The index of the <paramref name="item"/> will ocupy</param>
        /// <returns>The old item from the slot on <paramref name="index"/></returns>
        T Replace(T item, int index);
    }
}
