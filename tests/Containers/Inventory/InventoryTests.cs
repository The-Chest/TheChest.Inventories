using NUnit.Framework;

using TheChest.Inventories.Containers;
using TheChest.Inventories.Slots;

using TheChest.Tests.Common.Items.ReferenceType;
using TheChest.Tests.Common.Items.ValueType;

using TheChest.Inventories.Tests.Containers.Factories;
using TheChest.Inventories.Tests.Containers.Interfaces;
using TheChest.Inventories.Tests.Containers.Interfaces.Factories;
using TheChest.Inventories.Tests.Slots.Factories;
using TheChest.Inventories.Tests.Slots.Factories.Interfaces;

namespace TheChest.Inventories.Tests.Containers.Inventory
{
    [TestFixture(typeof(TestItem))]
    [TestFixture(typeof(TestEnumItem))]
    [TestFixture(typeof(TestStructItem))]
    public partial class InventoryTests<T> : IReadOnlyInventoryTests<T>
    {
        protected readonly IInventoryFactory<T> inventoryFactory;

        public InventoryTests() : base(configure =>
        {
            configure
                .Register<IInventorySlotFactory<T>, InventorySlotFactory<InventorySlot<T>, T>>()
                .Register<IInventoryFactory<T>, InventoryFactory<Inventory<T>, T>>()
                .Register<IReadOnlyInventoryFactory<T>, InventoryFactory<Inventory<T>, T>>();
        })
        {
            this.inventoryFactory = this.configurations.Resolve<IInventoryFactory<T>>();
        }
    }
}
