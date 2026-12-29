using TheChest.Core.Containers.Interfaces;
using TheChest.Inventories.Containers.Events;

namespace TheChest.Inventories.Containers.Interfaces.InventoryInternals
{
    /// <summary>
    /// Defines an inventory whose items can be moved between indices.
    /// </summary>
    /// <typeparam name="T">The type of items in the inventory.</typeparam>
    public interface IMovableInventory<T> : IContainer<T>
    {
        /// <summary>
        /// Raised when one item is moved from an index to other on the inventory
        /// </summary>
        event InventoryMoveEventHandler<T> OnMove;

        /// <summary>
        /// Checks if the specified item can be moved from the origin index to the target index.
        /// </summary>
        /// <param name="origin">The zero-based index representing the item's current position.</param>
        /// <param name="target">The zero-based index representing the desired target position.</param>
        /// <returns><see langword="true"/> if the item can be moved to the target index; otherwise, <see langword="false"/>.</returns>
        bool CanMove(int origin, int target);
        /// <summary>
        /// Tries to move an item from on index to another
        /// </summary>
        /// <param name="origin">The zero-based index representing the item's current position.</param>
        /// <param name="target">The zero-based index representing the desired target position.</param>
        /// <returns><see langword="true"/> if the item is successfully moved to the target index; otherwise, <see langword="false"/>.</returns>
        bool TryMove(int origin, int target);
        /// <summary>
        /// Moves an item from one index to another
        /// </summary>
        /// <param name="origin">Selected item</param>
        /// <param name="target">Where the item will be placed</param>
        void Move(int origin, int target);
    }
}
