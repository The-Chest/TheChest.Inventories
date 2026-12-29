using System;

using TheChest.Inventories.Containers;
using TheChest.Inventories.Containers.Interfaces;

using TheChest.Inventories.Slots.Interfaces;

using TheChest.Inventories.Tests.Containers.Interfaces.Factories;
using TheChest.Inventories.Tests.Slots.Factories.Interfaces;

using TheChest.Tests.Common.Extensions;
using TheChest.Tests.Common.Extensions.Containers;
using TheChest.Tests.Common.Extensions.Slots;

namespace TheChest.Inventories.Tests.Containers.Factories
{
    public class InventoryFactory<Inventory, Item> : IInventoryFactory<Item>, IReadOnlyInventoryFactory<Item>
        where Inventory : Inventory<Item>
    {
        private readonly IInventorySlotFactory<Item> slotFactory;
        public InventoryFactory(IInventorySlotFactory<Item> slotFactory) 
        {
            this.slotFactory = slotFactory;
        }

        public virtual IInventory<Item> EmptyContainer(int size = 20)
        {
            var inventoryType = typeof(Inventory).GetContainerType(typeof(IInventory<Item>));
            var slotType = inventoryType.GetSlotTypeByConstructor<IInventorySlot<Item>>();

            var slots = slotType.CreateSlots(size, _ => slotFactory.Empty());

            var inventory = Activator.CreateInstance(
                type: inventoryType,
                args: new object[1] { slots }
            );
            
            return (IInventory<Item>)inventory!;
        }

        public virtual IInventory<Item> FullContainer(int size, Item item)
        {
            if (item is null)
                throw new ArgumentException("Item cannot be null");

            var inventoryType = typeof(Inventory).GetContainerType(typeof(IInventory<Item>));
            var slotType = inventoryType.GetSlotTypeByConstructor<IInventorySlot<Item>>();

            var slots = slotType.CreateSlots(size, _ => slotFactory.Full(item));

            var inventory = Activator.CreateInstance(
                type: inventoryType,
                args: new object[1] { slots }
            );
            
            return (IInventory<Item>)inventory!;
        }

        public virtual IInventory<Item> ShuffledItemContainer(int size, Item item)
        {
            if (item is null)
                throw new ArgumentException("Item cannot be null");

            var inventoryType = typeof(Inventory).GetContainerType(typeof(IInventory<Item>));
            var slotType = inventoryType.GetSlotTypeByConstructor<IInventorySlot<Item>>();

            var slots = slotType
                .CreateSlots(
                    size: size,
                    factory:
                        index => index == new Random().Next(0, size - 1)
                            ? slotFactory.Full(item)
                            : slotFactory.Empty(),
                    shuffle: true
                );

            var inventory = Activator.CreateInstance(inventoryType, slots);

            return (IInventory<Item>)inventory!;
        }

        public virtual IInventory<Item> ShuffledItemsContainer(int size, params Item[] items)
        {
            if (items.Length > size)
                throw new ArgumentException($"Item amount ({items.Length}) cannot be bigger than the container size ({size})");

            var inventoryType = typeof(Inventory).GetContainerType(typeof(IInventory<Item>));
            var slotType = inventoryType.GetSlotTypeByConstructor<IInventorySlot<Item>>();

            var slots = slotType
                .CreateSlots(
                    size: size,
                    factory:
                        index => index < items.Length
                            ? slotFactory.Full(items[index])
                            : slotFactory.Empty(),
                    shuffle: true
                );

            var inventory = Activator.CreateInstance(inventoryType, slots);

            return (IInventory<Item>)inventory!;
        }

        IReadOnlyInventory<Item> IReadOnlyInventoryFactory<Item>.EmptyContainer(int size) => this.EmptyContainer(size);

        IReadOnlyInventory<Item> IReadOnlyInventoryFactory<Item>.FullContainer(int size, Item item) => this.FullContainer(size, item);

        IReadOnlyInventory<Item> IReadOnlyInventoryFactory<Item>.ShuffledItemContainer(int size, Item item) => this.ShuffledItemContainer(size, item);

        IReadOnlyInventory<Item> IReadOnlyInventoryFactory<Item>.ShuffledItemsContainer(int size, params Item[] items) => this.ShuffledItemsContainer(size, items);
    }
}
