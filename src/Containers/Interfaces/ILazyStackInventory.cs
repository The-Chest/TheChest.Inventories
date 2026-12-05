using System;
using TheChest.Core.Containers.Interfaces;
using TheChest.Inventories.Containers.Events.Stack.Lazy;

namespace TheChest.Inventories.Containers.Interfaces
{
    /// <summary>
    /// Interface with methods for a basic Inventory Stackable with lazy behavior
    /// </summary>
    /// <typeparam name="T">Item the Inventory accept</typeparam>
    public interface ILazyStackInventory<T> : ILazyStackContainer<T>
    {
        #region Get
        /// <summary>
        /// Raised when an amount of item is requested from an index of the inventory
        /// </summary>
        event LazyStackInventoryGetEventHandler<T> OnGet;
        /// <summary>
        /// Attempts to retrieve all items from the specified slot.
        /// </summary>
        /// <param name="index">The zero-based index of the slot.</param>
        /// <param name="items">When this method returns, contains the items retrieved from the slot.</param>
        /// <returns><see langword="true"/> if the slot contained items; otherwise, <see langword="false"/>.</returns>
        bool TryGet(int index, out T[] items);
        /// <summary>
        /// Attempts to retrieve the requested amount of items from the specified slot.
        /// </summary>
        /// <param name="index">The zero-based index of the slot.</param>
        /// <param name="amount">The desired number of items.</param>
        /// <param name="items">When this method returns, contains the items retrieved from the slot.</param>
        /// <returns><see langword="true"/> if the requested amount was retrieved; otherwise, <see langword="false"/>.</returns>
        bool TryGet(int index, int amount, out T[] items);
        /// <summary>
        /// Attempts to retrieve the requested amount of matching items from the inventory.
        /// </summary>
        /// <param name="item">The item to retrieve.</param>
        /// <param name="amount">The desired number of matching items.</param>
        /// <param name="items">When this method returns, contains the matching items retrieved from the inventory.</param>
        /// <returns><see langword="true"/> if the requested amount was retrieved; otherwise, <see langword="false"/>.</returns>
        bool TryGet(T item, int amount, out T[] items);
        /// <summary>
        /// Gets an item from inside a slot
        /// </summary>
        /// <param name="index">Slot's inventory to be searched</param>
        /// <returns>Returns the item inside <paramref name="index"/> Slot</returns>
        [Obsolete("Use Get(int, int) instead. This method will be removed in future versions.")]
        T Get(int index);
        /// <summary>
        /// Returns an amount of items inside the Inventory Slot
        /// </summary>
        /// <param name="index">Index of the slot</param>
        /// <param name="amount">Amount of the item to be returned</param>
        /// <returns>Returns the amount of items inside the slot (or the max it can)</returns>
        T[] Get(int index, int amount);
        /// <summary>
        /// Search an Item from inventory
        /// </summary>
        /// <param name="item">The item to be searched</param>
        /// <returns>Returns the first item found</returns>
        [Obsolete("Use Get(T, int) instead. This method will be removed in future versions.")]
        T Get(T item);
        /// <summary>
        /// Search an amount of items in the inventory
        /// </summary>
        /// <param name="item">Item to be founded</param>
        /// <param name="amount">Amount to be returned</param>
        /// <returns>Returns the amount of items searched (or the max it can)</returns>
        T[] Get(T item, int amount);
        /// <summary>
        /// Get all Item of the selected type from all slots
        /// </summary>
        /// <param name="item">Item to be search</param>
        /// <returns>Returns a list with all items founded in the inventory</returns>
        T[] GetAll(T item);
        /// <summary>
        /// Returns all the items from the selected slot 
        /// </summary>
        /// <param name="index">Index of the slot</param>
        /// <returns>An array with of items</returns>
        T[] GetAll(int index);

        /// <summary>
        /// Determines whether the slot at the specified index contains the requested amount of items.
        /// </summary>
        /// <param name="index">The zero-based index of the slot.</param>
        /// <param name="amount">The desired amount of items to retrieve. Defaults to 1.</param>
        /// <returns><see langword="true"/> if the slot contains at least the requested amount; otherwise, <see langword="false"/>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="index"/> is outside the inventory or <paramref name="amount"/> is zero or smaller.</exception>
        bool CanGet(int index, int amount = 1);
        /// <summary>
        /// Determines whether the inventory contains the requested amount of the specified item.
        /// </summary>
        /// <param name="item">The item to retrieve.</param>
        /// <param name="amount">The desired amount of items to retrieve. Defaults to 1.</param>
        /// <returns><see langword="true"/> if the inventory contains at least the requested amount; otherwise, <see langword="false"/>.</returns>
        /// <exception cref="ArgumentNullException">When <paramref name="item"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="amount"/> is zero or smaller.</exception>
        bool CanGet(T item, int amount = 1);
        #endregion

        /// <summary>
        /// Raised when an amount of item is added to an index of the inventory
        /// </summary>
        event LazyStackInventoryAddEventHandler<T> OnAdd;

        #region Add
        /// <summary>
        /// Determines whether the specified amount of <paramref name="item"/> can be added to the inventory.
        /// </summary>
        /// <param name="item">The item to evaluate for addition.</param>
        /// <param name="amount">The number of units of the <paramref name="item"/> to check for addability.</param>
        /// <returns>true if the <paramref name="item"/> can be added in the specified <paramref name="amount"/>; otherwise, false.</returns>
        bool CanAdd(T item, int amount = 1);
        /// <summary>
        /// Attempts to add the specified amount of <paramref name="item"/> to the inventory.
        /// </summary>
        /// <param name="item">The item to add.</param>
        /// <param name="amount">The amount to add.</param>
        /// <returns><see langword="true"/> if the requested <paramref name="amount"/> was added; otherwise, <see langword="false"/>.</returns>
        bool TryAdd(T item, int amount = 1);
        /// <summary>
        /// Adds items inside the inventory
        /// </summary>
        /// <param name="item">Array of item of the same type wich will be added to inventory</param>
        /// <param name="amount">Amount of the item to be returned</param>
        void Add(T item, int amount = 1);
        #endregion

        #region AddAt
        /// <summary>
        /// Determines whether the specified <paramref name="item"/> can be added at the given index in the inventory, for the specified <paramref name="amount"/>.
        /// </summary>
        /// <param name="item">The item to evaluate for addition to the inventory.</param>
        /// <param name="index">The zero-based index at which to check if the <paramref name="item"/> can be added.</param>
        /// <param name="amount">The number of times the <paramref name="item"/> is intended to be added at the specified <paramref name="index"/>. Must be greater than zero.</param>
        /// <returns>true if the <paramref name="item"/> can be added at the specified <paramref name="index"/> for the given <paramref name="amount"/>; otherwise, false.</returns>
        bool CanAddAt(T item, int index, int amount = 1);
        /// <summary>
        /// Attempts to add the specified amount of <paramref name="item"/> at the given <paramref name="index"/>.
        /// </summary>
        /// <param name="item">The item to add.</param>
        /// <param name="index">The slot index where the item should be added.</param>
        /// <param name="amount">The amount to add.</param>
        /// <returns><see langword="true"/> if the requested <paramref name="amount"/> was added at <paramref name="index"/>; otherwise, <see langword="false"/>.</returns>
        bool TryAddAt(T item, int index, int amount = 1);
        /// <summary>
        /// Adds an amount of item in a specific slot
        /// </summary>
        /// <param name="item">item to be added</param>
        /// <param name="index">slot where the item will be added</param>
        /// <param name="amount">amount of the item</param>
        void AddAt(T item, int index, int amount = 1);
        #endregion

        #region Move
        /// <summary>
        /// Raised when one item is moved from an index to other on the inventory
        /// </summary>
        event LazyStackInventoryMoveEventHandler<T> OnMove;

        /// <summary>
        /// Checks if the specified items can be moved from the origin index to the target index.
        /// </summary>
        /// <param name="origin">The zero-based index representing the items current position.</param>
        /// <param name="target">The zero-based index representing the desired target position.</param>
        /// <returns><see langword="true"/> if the item can be moved to the target index; otherwise, <see langword="false"/>.</returns>
        bool CanMove(int origin, int target);
        /// <summary>
        /// Tries to move all of the items from one index to another in the inventory
        /// </summary>
        /// <param name="origin">The zero-based index representing the items current position.</param>
        /// <param name="target">The zero-based index representing the desired target position.</param>
        /// <returns><see langword="true"/> if the items has been successfully moved; otherwise, <see langword="false"/>.</returns>
        bool TryMove(int origin, int target);
        /// <summary>
        /// Moves all of the items from one index to another in the inventory
        /// </summary>
        /// <param name="origin">The zero-based index representing the items current position.</param>
        /// <param name="target">The zero-based index representing the desired target position.</param>
        void Move(int origin, int target);
        #endregion

        #region Replace
        /// <summary>
        /// Raised when an amount of item is replaced on an index of the inventory
        /// </summary>
        event LazyStackInventoryReplaceEventHandler<T> OnReplace;

        /// <summary>
        /// Checks if an item can be replaced in a specific slot
        /// </summary>
        /// <param name="item">Item to check to replaced at the index <paramref name="index"/></param>
        /// <param name="index">Index of the slot where the item will be placed</param>
        /// <param name="amount">Amount of the item to be placed</param>
        /// <returns>True if the item can be replaced at the index <paramref name="index"/> for the given <paramref name="amount"/>; otherwise, false.</returns>
        bool CanReplace(T item, int index, int amount = 1);
        /// <summary>
        /// Replaces an amount of items in a specific slot
        /// </summary>
        /// <param name="item">Item to be replaced to the index <paramref name="index"/></param>
        /// <param name="index">Index of the slot where the item will be placed</param>
        /// <param name="amount">Amount of the item to be placed</param>
        /// <returns>The item that was replaced by <paramref name="item"/></returns>
        T[] Replace(T item, int index, int amount);
        /// <summary>
        /// Replaces elements in the specified array at the given index and outputs the replaced elements.
        /// </summary>
        /// <param name="item">The item in which elements are to be replaced.</param>
        /// <param name="index">The zero-based index at which to perform the replacement.</param>
        /// <param name="amount">The amount of items that will be added to the slot.</param>
        /// <param name="oldItems">When this method returns <see langword="true"/>, contains the elements that were replaced.</param>
        /// <returns><see langword="true"/> if the replacement was successful; otherwise, <see langword="false"/>.</returns>
        bool TryReplace(T item, int index, int amount, out T[] oldItems);
        #endregion

        #region Count
        /// <summary>
        /// Returns the amount of an item inside the inventory
        /// </summary>
        /// <param name="item">The item to de counted</param>
        /// <returns>Returns the current amount of the item in the Inventory</returns>
        int Count(T item);
        #endregion

        #region Clear
        /// <summary>
        /// Returns every item from the inventory
        /// </summary>
        /// <returns>Returns an Array of items</returns>
        T[] Clear();
        #endregion
    }
}
