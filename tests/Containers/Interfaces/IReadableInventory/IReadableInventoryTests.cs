using TheChest.Inventories.Slots;
using TheChest.Inventories.Containers;

using TheChest.Tests.Common;
using TheChest.Tests.Common.Items.ReferenceType;
using TheChest.Tests.Common.Items.ValueType;

using TheChest.Inventories.Tests.Containers.Factories;
using TheChest.Inventories.Tests.Containers.Interfaces.Factories;
using TheChest.Inventories.Tests.Slots.Factories;
using TheChest.Inventories.Tests.Slots.Factories.Interfaces;

namespace TheChest.Inventories.Tests.Containers.Interfaces
{
    [TestFixture(typeof(TestItem))]
    [TestFixture(typeof(TestEnumItem))]
    [TestFixture(typeof(TestStructItem))]
    public partial class IReadableInventoryTests<T> : BaseTest<T>
    {
        protected readonly IInventoryFactory<T> inventoryFactory;

        protected const int MIN_SIZE_TEST = 10;
        protected const int MAX_SIZE_TEST = 20;

        public IReadableInventoryTests() : base(configure =>
        {
            configure
                .Register<IInventorySlotFactory<T>, InventorySlotFactory<InventorySlot<T>, T>>()
                .Register<IInventoryFactory<T>, InventoryFactory<Inventory<T>, T>>();
        })
        {
            this.inventoryFactory = this.configurations.Resolve<IInventoryFactory<T>>();
        }

        protected int GenerateRandomSize() => this.random.Next(MIN_SIZE_TEST, MAX_SIZE_TEST);
    }
}
