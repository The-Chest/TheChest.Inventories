using System;
using TheChest.Inventories.Tests.Containers.Interfaces.Factories;
using TheChest.Tests.Common;
using TheChest.Tests.Common.DependencyInjection;
using TheChest.Tests.Common.Items.Interfaces;

namespace TheChest.Inventories.Tests.Containers.Interfaces
{
    public abstract partial class IReadableInventoryTests<T> : BaseTest<T>
    {
        protected readonly IReadableInventoryFactory<T> inventoryFactory;
        protected readonly IItemFactory<T> itemFactory;

        protected const int MIN_SIZE_TEST = 10;
        protected const int MAX_SIZE_TEST = 20;

        protected IReadableInventoryTests(Action<DIContainer> configure) : base(configure)
        {
            this.inventoryFactory = this.configurations.Resolve<IReadableInventoryFactory<T>>();
            this.itemFactory = this.configurations.Resolve<IItemFactory<T>>();
        }

        protected int GenerateRandomSize() => this.random.Next(MIN_SIZE_TEST, MAX_SIZE_TEST);
    }
}
