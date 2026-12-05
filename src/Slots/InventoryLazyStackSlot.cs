using System;
using System.Linq;
using System.Reflection;
using TheChest.Core.Slots;
using TheChest.Inventories.Extensions;
using TheChest.Inventories.Slots.Exceptions;
using TheChest.Inventories.Slots.Interfaces;

namespace TheChest.Inventories.Slots
{
    /// <summary>
    /// Class with methods for a basic Inventory Stackable Slot with lazy behavior
    /// </summary>    
    /// <remarks>
    /// Warning: this class has some properties that will soon be moved to <see cref="LazyStackSlot{T}"/>.
    /// </remarks>
    /// <typeparam name="T">Item the Slot Accept</typeparam>
    public class InventoryLazyStackSlot<T> : LazyStackSlot<T>, IInventoryLazyStackSlot<T>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InventoryLazyStackSlot{T}"/> class with default values.
        /// </summary>
        /// <remarks>
        /// The slot is initialized with no content, an amount of zero, and a maximum amount of one.
        /// </remarks>
        public InventoryLazyStackSlot() : base() { }
        /// <inheritdoc/>
        /// <summary>
        /// Creates an Inventory Stackable Slot with lazy behavior
        /// </summary>
        /// <param name="content">default item inside the slot</param>
        /// <param name="amount">amount of the <paramref name="content"/></param>
        /// <param name="maxStackAmount">the max accepted amount of this slot</param>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="amount"/> or <paramref name="maxStackAmount"/> is smaller than zero</exception>
        public InventoryLazyStackSlot(T content, int amount = 1, int maxStackAmount = 1) : base(content, amount, maxStackAmount) { }

        /// <summary>
        /// Sets the values of content and <see cref="StackSlot{T}.Amount"/>
        /// </summary>
        /// <param name="item">The value to be set to content</param>
        /// <param name="amount">The value to be set to <see cref="LazyStackSlot{T}.Amount"/></param>
        protected void SetContent(T item, int amount)
        {
            this.Content = item;
            this.Amount = amount;
        }
        /// <summary>
        /// Adds an amount of items to the slot.
        /// <para>
        /// This method doesn't validate the params and should be used only after <see cref="InventoryLazyStackSlot{T}.CanAdd(T, int)"/>
        /// </para>
        /// </summary>
        /// <param name="item">The item to be added </param>
        /// <param name="amount">The amount of items added</param>
        /// <returns>Return zero if all items are fully added to slot, else will return the amount left</returns>
        protected int AddItems(T item, int amount = 1)
        {
            var leftAmount = 0;
            if (this.Amount + amount > this.MaxAmount)
            {
                leftAmount = this.Amount + amount - this.MaxAmount;
                this.SetContent(item, this.MaxAmount);
            }
            else
            {
                this.SetContent(item, this.Amount + amount);
            }

            return leftAmount;
        }

        /// <inheritdoc/>
        /// <exception cref="ArgumentNullException">When <paramref name="item"/> is <see langword="null"/></exception>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="amount"/> is smaller than zero</exception>
        /// <returns>true if <paramref name="item"/> is not <see langword="null"/>, <paramref name="amount"/> is bigger than zero and the slot is not full and either empty or contains the same item as <paramref name="item"/></returns>
        public virtual bool CanAdd(T item, int amount = 1)
        {
            if (item.IsNull())
                throw new ArgumentNullException(nameof(item));
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            if (this.IsFull)
                return false;
            if (amount > this.AvailableAmount)
                return false;
            if (!this.IsEmpty)
                return this.Content.Equals(item);

            return true;
        }
        /// <inheritdoc/>
        /// <exception cref="ArgumentNullException">When <paramref name="item"/> is <see langword="null"/></exception>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="amount"/> is smaller than zero</exception>
        public virtual bool TryAdd(T item, int amount = 1)
        {
            if (item.IsNull())
                throw new ArgumentNullException(nameof(item));
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            if (this.IsFull)
                return false;
            if (amount > this.AvailableAmount)
                return false;
            if (!this.IsEmpty && !this.Content.Equals(item))
                return false;

            this.AddItems(item, amount);
            return true;
        }
        /// <inheritdoc/>
        /// <exception cref="ArgumentNullException">When <paramref name="item"/> is <see langword="null"/></exception>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="amount"/> is smaller than zero or bigger than <see cref="LazyStackSlot{T}.MaxAmount"/></exception>
        public virtual void Add(T item, int amount = 1)
        {
            if (item.IsNull())
                throw new ArgumentNullException(nameof(item));
            if (amount <= 0 || amount > this.MaxAmount)
                throw new ArgumentOutOfRangeException(nameof(amount));

            if (this.IsFull)
                throw new InvalidOperationException(InventoryLazyStackSlotErrors.SlotIsFull);
            if (amount > this.AvailableAmount)
                throw new InvalidOperationException(InventoryLazyStackSlotErrors.AddMoreThanAvailableAmount);
            if (!this.IsEmpty && !this.Content.Equals(item))
                throw new InvalidOperationException(InventoryLazyStackSlotErrors.AddDifferentItemsFromSlot);

            this.AddItems(item, amount);
        }

        /// <inheritdoc/>
        /// <returns><see langword="true"/> if <paramref name="item"/> is not <see langword="null"/>, <paramref name="amount"/> is bigger than zero and smaller than <see cref="LazyStackSlot{T}.MaxAmount"/> and the current slot is not empty</returns>
        public virtual bool CanReplace(T item, int amount = 1)
        {
            if (item.IsNull())
                return false;

            if (amount <= 0 || amount > this.MaxAmount)
                return false;
            
            if(this.IsEmpty)
                return false;

            return true;
        }
        /// <inheritdoc/>
        /// <exception cref="InvalidOperationException">When adding an amount bigger than the slot's capacity</exception>
        /// <exception cref="ArgumentNullException">When <paramref name="item"/> is <see langword="null"/></exception>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="amount"/> is smaller than zero or bigger than <see cref="LazyStackSlot{T}.MaxAmount"/></exception>
        public virtual T[] Replace(T item, int amount = 1)
        {
            if (item.IsNull())
                throw new ArgumentNullException(nameof(item));
            if (amount <= 0 || amount > this.MaxAmount)
                throw new ArgumentOutOfRangeException(nameof(amount));

            if(amount > this.MaxAmount)
                throw new InvalidOperationException(InventoryLazyStackSlotErrors.ReplaceMoreThanStackSize);
            if (this.IsEmpty)
                throw new InvalidOperationException(InventoryLazyStackSlotErrors.ReplaceEmptySlot);

            var slotItems = this.GetContent(this.Amount);
            this.SetContent(item, amount);

            return slotItems;
        }
        /// <inheritdoc/>
        /// <exception cref="ArgumentNullException">When <paramref name="item"/> is <see langword="null"/></exception>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="amount"/> is smaller than zero or bigger than <see cref="LazyStackSlot{T}.MaxAmount"/></exception>
        public virtual bool TryReplace(T item, int amount, out T[] oldItems)
        {
            if (item.IsNull())
                throw new ArgumentNullException(nameof(item));
            if (amount <= 0 || amount > this.MaxAmount)
                throw new ArgumentOutOfRangeException(nameof(amount));

            oldItems = null;
            if (this.IsEmpty)
                return false;
            
            if (amount > this.MaxAmount)
                return false;
            
            oldItems = this.GetContent(this.Amount);
            this.SetContent(item, amount);

            return true;
        }

        /// <summary>
        /// Clears the slot by removing the content and setting the amount to 0
        /// </summary>
        protected void Clear()
        {
            if (!typeof(T).IsValueType)
            {
                this.Content = default;
            }
            else
            {
                var field = typeof(LazyStackSlot<T>).GetField(
                    "content",
                    BindingFlags.NonPublic | BindingFlags.Instance
                );
                field.SetValue(this, null);
            }

            this.Amount = 0;
        }
        /// <summary>
        /// Gets the content of the slot as an array with the amount of items inside the slot
        /// </summary>
        /// <param name="requestedAmount">Amount of items to be returned</param>
        /// <returns>Returns an array of items from the slot</returns>
        protected T[] GetContent(int requestedAmount)
        {
            if (this.IsEmpty)
                return Array.Empty<T>();
            
            if (this.Amount <= requestedAmount)
            {
                var items = Enumerable.Repeat(this.Content, this.Amount).ToArray();
                this.Clear();
                return items;
            }
            
            this.SetContent(this.Content, this.Amount - requestedAmount);

            return Enumerable.Repeat(this.Content, requestedAmount).ToArray();
        }

        /// <summary>
        /// Gets an amount of items from the slot
        /// </summary>
        /// <param name="amount">The choosen amount to be returned</param>
        /// <returns>A list with an array with the max of items or max that the slot could retrieve</returns>
        /// <exception cref="ArgumentOutOfRangeException">When amount is smaller than zero</exception>
        public virtual T[] Get(int amount = 1)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            return this.GetContent(amount);
        }
        /// <inheritdoc/>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="amount"/> is zero or smaller.</exception>
        public virtual bool CanGet(int amount = 1)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            return this.Amount >= amount;
        }
        /// <inheritdoc/>
        public virtual T[] GetAll()
        {
            return this.GetContent(this.Amount);
        }
        /// <inheritdoc/>
        public virtual bool TryGet(out T[] items)
        {
            if (this.IsEmpty)
            {
                items = Array.Empty<T>();
                return false;
            }

            items = this.GetAll();
            return true;
        }
        /// <inheritdoc/>
        /// <exception cref="ArgumentOutOfRangeException">When <paramref name="amount"/> is zero or smaller.</exception>
        public virtual bool TryGet(int amount, out T[] items)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            items = this.Get(amount);
            return items.Length == amount;
        }
    }
}
