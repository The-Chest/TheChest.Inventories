using System;
using TheChest.Core.Containers.Interfaces;
using TheChest.Inventories.Containers.Events.Stack;

namespace TheChest.Inventories.Containers.Interfaces
{
    /// <summary>
    /// Interface with methods for interaction with the Inventory using stacks
    /// </summary>
    /// <typeparam name="T">An item type</typeparam>
    public interface IStackInventory<T> : IStackContainer<T>
    {
        #region Get
        /// <summary>
        /// Raised when an amount of item is requested from an index of the inventory
        /// </summary>
        event StackInventoryGetEventHandler<T> OnGet;

        /// <summary>
        /// Gets an item from inside a slot index
        /// </summary>
        /// <param name="index">Slot's inventory to be searched</param>
        /// <returns>Returns the item inside <paramref name="index"/> Slot</returns>
        [Obsolete("Use Get(int index, int amount) instead. This method will be removed in future versions.")]
        T Get(int index);
        /// <summary>
        /// Search an Item from inventory
        /// </summary>
        /// <param name="item">The item to be searched</param>
        /// <returns>Returns the first item found</returns>
        [Obsolete("Use Get(T item, int amount) instead. This method will be removed in future versions.")]
        T Get(T item);

        /// <summary>
        /// Search an amount of items in the inventory
        /// </summary>
        /// <param name="item">Item to be found</param>
        /// <param name="amount">Amount to be returned</param>
        /// <returns>An array with amount of items searched (or the max it can)</returns>
        T[] Get(T item, int amount);
        /// <summary>
        /// Gets an amount of items inside the Inventory Slot
        /// </summary>
        /// <param name="index">Index of the slot</param>
        /// <param name="amount">Amount of the item to be returned</param>
        /// <returns>An array with the amount of items inside the slot (or the max it can)</returns>
        T[] Get(int index, int amount);

        /// <summary>
        /// Returns all the items from the selected slot 
        /// </summary>
        /// <param name="index">Index of the slot</param>
        /// <returns>An array with of items</returns>
        T[] GetAll(int index);
        /// <summary>
        /// Get all Items of the selected type from all slots
        /// </summary>
        /// <param name="item">Item to be search</param>
        /// <returns>An array with all items found in the inventory</returns>
        T[] GetAll(T item);

        /// <summary>
        /// Determines whether the specified amount of items can be retrieved from the slot at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index of the slot to check.</param>
        /// <param name="amount">The amount of items to check for retrieval. Defaults to 1.</param>
        /// <returns><see langword="true"/> if the slot contains at least the specified amount; otherwise, <see langword="false"/>.</returns>
        bool CanGet(int index, int amount = 1);

        /// <summary>
        /// Attempts to retrieve items from the slot at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index of the slot to retrieve items from.</param>
        /// <param name="items">When this method returns, contains an array of items retrieved from the specified slot, or an empty array if the retrieval fails.</param>
        /// <returns><see langword="true"/> if items were successfully retrieved from the slot; otherwise, <see langword="false"/>.</returns>
        bool TryGet(int index, out T[] items);

        /// <summary>
        /// Attempts to retrieve a specific amount of items from the slot at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index of the slot to retrieve items from.</param>
        /// <param name="amount">The amount of items to attempt to retrieve. Must be greater than zero.</param>
        /// <param name="items">When this method returns, contains an array of items retrieved from the specified slot, or an empty array if the retrieval fails or no items are available.</param>
        /// <returns><see langword="true"/> if the specified amount of items were successfully retrieved; otherwise, <see langword="false"/>.</returns>
        bool TryGet(int index, int amount, out T[] items);

        /// <summary>
        /// Attempts to retrieve a specific amount of items matching the specified item type from the inventory.
        /// </summary>
        /// <param name="item">The item type to search for in the inventory.</param>
        /// <param name="amount">The amount of items to attempt to retrieve. Must be greater than zero.</param>
        /// <param name="items">When this method returns, contains an array of items matching the specified type, or an empty array if the retrieval fails or not enough items are available.</param>
        /// <returns><see langword="true"/> if the specified amount of matching items were successfully retrieved; otherwise, <see langword="false"/>.</returns>
        bool TryGet(T item, int amount, out T[] items);
        #endregion

        /// <summary>
        /// Raised when an amount of item is added to an index of the inventory
        /// </summary>
        event StackInventoryAddEventHandler<T> OnAdd;

        #region Add
        /// <summary>
        /// Checks if <paramref name="items"/> can be added to any slot on inventory.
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
        /// Adds and array of item in a avaliable slot
        /// </summary>
        /// <param name="items">Array of items to be added to any avaliable slot found</param>
        void Add(params T[] items);
        #endregion

        #region AddAt
        /// <summary>
        /// Determines whether the specified items can be added at the given index.
        /// </summary>
        /// <param name="items">The array of items to evaluate for insertion</param>
        /// <param name="index">The zero-based index at which to check if the items can be added.</param>
        /// <returns><see langword="true"/> if all of the items can be added at the specified index; otherwise, <see langword="false"/>.</returns>
        bool CanAddAt(T[] items, int index);

        /// <summary>
        /// Attempts to add the specified item at the given index in the inventory.
        /// </summary>
        /// <param name="items">The item to add to the inventory.</param>
        /// <param name="index">The zero-based index at which to insert the item.</param>
        /// <returns><see langword="true"/> if all the <paramref name="items"/> were successfully added at the specified <paramref name="index"/>; otherwise, <see langword="false"/>.</returns>
        bool TryAddAt(T[] items, int index);

        /// <summary>
        /// Adds an item in a specific slot
        /// </summary>
        /// <param name="item">item to be added</param>
        /// <param name="index">slot where the item will be added</param>
        [Obsolete("Use AddAt(T[], int) instead. This method will be removed in future versions.")]
        void AddAt(T item, int index);
        /// <summary>
        /// Adds an array of items inside the inventory
        /// </summary>
        /// <param name="items">Array of item of the same type wich will be added to inventory</param>
        /// <param name="index">Wich slot the items will be added</param>
        void AddAt(T[] items, int index);
        #endregion

        #region Replace
        /// <summary>
        /// Raised when an item is removed from an index of the inventory
        /// </summary>
        event StackInventoryReplaceEventHandler<T> OnReplace;
        /// <summary>
        /// Replaces elements in the specified array at the given index and outputs the replaced elements.
        /// </summary>
        /// <param name="items">The array in which elements are to be replaced.</param>
        /// <param name="index">The zero-based index at which to perform the replacement.</param>
        /// <param name="oldItems">When this method returns, contains the elements that were replaced.</param>
        /// <returns><see langword="true"/> if the replacement was successful; otherwise, <see langword="false"/>.</returns>
        bool TryReplace(T[] items, int index, out T[] oldItems);
        /// <summary>
        /// Checks if it's possible to replace the items in a specific slot with the given items
        /// </summary>
        /// <param name="items">The items that will check to be replaced the slot on <paramref name="index"/></param>
        /// <param name="index">The index of the slot to be checked if can be replaced by <paramref name="items"/></param>
        /// <returns><see langword="true"/> if the <paramref name="items"/> can replace the slot on <paramref name="index"/>; otherwise, <see langword="false"/>.</returns>
        bool CanReplace(T[] items, int index);
        /// <summary>
        /// Replaces items in a specific slot
        /// </summary>
        /// <param name="items">The items that will now ocupy the slot on <paramref name="index"/></param>
        /// <param name="index">The index of the <paramref name="items"/> will ocupy</param>
        /// <returns>The old items from the slot on <paramref name="index"/></returns>
        T[] Replace(T[] items, int index);
        #endregion

        #region Move        
        /// <summary>
        /// Raised when one item is moved from an index to other on the inventory
        /// </summary>
        event StackInventoryMoveEventHandler<T> OnMove;
        /// <summary>
        /// Checks if the specified items can be moved from the <paramref name="origin"/> index to the <paramref name="target"/> index.
        /// </summary>
        /// <param name="origin">The zero-based index representing the items current position.</param>
        /// <param name="target">The zero-based index representing the desired target position.</param>
        /// <returns><see langword="true"/> if the item can be moved from <paramref name="origin"/> to <paramref name="target"/> index; otherwise, <see langword="false"/>.</returns>
        bool CanMove(int origin, int target);
        /// <summary>
        /// Tries to move all items from the <paramref name="origin"/> index to the <paramref name="target"/> index.
        /// </summary>
        /// <param name="origin">The zero-based index representing the items current position.</param>
        /// <param name="target">The zero-based index representing the desired target position.</param>
        /// <returns><see langword="true"/> if the item can be moved from <paramref name="origin"/> to <paramref name="target"/> index; otherwise, <see langword="false"/>.</returns>
        bool TryMove(int origin, int target);
        /// <summary>
        /// Moves an item from one index to another in the inventory
        /// </summary>
        /// <param name="origin">The zero-based index representing the items current position.</param>
        /// <param name="target">The zero-based index representing the desired target position.</param>
        void Move(int origin, int target);
        #endregion

        #region Clear
        /// <summary>
        /// Removes all elements from the Inventory and returns the cleared elements as an array.
        /// </summary>
        /// <returns>An array containing the elements that were removed from the Inventory.</returns>
        T[] Clear();
        #endregion

        #region Count
        /// <summary>
        /// Gets the amount of an item inside the inventory
        /// </summary>
        /// <param name="item">The item to de counted</param>
        /// <returns>The current amount of the item in the Inventory</returns>
        [Obsolete("Use the Count() extension method from IEnumerable<T> instead.")]
        int Count(T item);
        #endregion
    }
}
