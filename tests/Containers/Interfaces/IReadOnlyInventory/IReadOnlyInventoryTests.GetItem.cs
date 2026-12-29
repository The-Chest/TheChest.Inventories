using NUnit.Framework;
using System.Linq;
using System;
using TheChest.Tests.Common.Attributes;
using TheChest.Tests.Common.Extensions.Containers;

namespace TheChest.Inventories.Tests.Containers.Interfaces
{
    public partial class IReadOnlyInventoryTests<T>
    {
        [Test]
        [IgnoreIfValueType]
        public void GetItem_NullItem_ThrowsArgumentNullException()
        {
            var size = this.GenerateRandomSize();
            var inventory = this.inventoryFactory.EmptyContainer(size);
            Assert.That(
                () => inventory.Get(item: default!), 
                Throws.ArgumentNullException.With.Property("ParamName").EqualTo("item")
            );
        }

        [Test]
        [IgnoreIfReferenceType]
        public void GetItem_DefaultValue_FullContainer_ReturnsItem()
        {
            var size = this.GenerateRandomSize();
            var inventory = this.inventoryFactory.FullContainer(size, default!);

            var item = default(T)!;
            var result = inventory.Get(item);

            Assert.That(result, Is.EqualTo(item));
        }

        [Test]
        [IgnoreIfReferenceType]
        public void GetItem_DefaultValue_FullContainer_ReturnsItemFromFirstAvailableSlot()
        {
            var size = this.GenerateRandomSize();
            var inventory = this.inventoryFactory.FullContainer(size, default!);

            inventory.Get(item: default!);

            Assert.That(inventory.GetSlot(0).IsEmpty, Is.True);
        }

        [Test]
        public void GetItem_NotFoundItem_ThrowsInvalidOperationException()
        {
            var size = this.GenerateRandomSize();
            var inventory = this.inventoryFactory.EmptyContainer(size);

            Assert.That(
                () => inventory.Get(this.itemFactory.CreateRandom()),
                Throws.InvalidOperationException.With.Message.EqualTo("The item was not found in the inventory.")
            );
        }

        [Test]
        public void GetItem_NotFoundItem_DoesNotCallOnGetEvent()
        {
            var size = this.GenerateRandomSize();
            var inventory = this.inventoryFactory.EmptyContainer(size);

            inventory.OnGet += (sender, args) => Assert.Fail("Get(T item) should not be called if no item is found");

            Assert.That(
                () => inventory.Get(this.itemFactory.CreateRandom()),
                Throws.InvalidOperationException
            );
        }

        [Test]
        public void GetItem_ExistingItems_RemovesTheFirstFoundItemFromSlot()
        {
            var size = this.GenerateRandomSize();
            var item = this.itemFactory.CreateDefault();
            var inventory = this.inventoryFactory.FullContainer(size, item);

            inventory.Get(item);

            Assert.That(inventory.GetSlot(0).IsEmpty, Is.True);
        }

        [Test]
        public void GetItem_ExistingItems_CallsOnGetEvent()
        {
            var size = this.GenerateRandomSize();
            var items = this.itemFactory.CreateMany(size / 2);
            var sameItems = this.itemFactory.CreateManyRandom(size / 2);
            var inventory = this.inventoryFactory.ShuffledItemsContainer(size, items.Concat(sameItems).ToArray());

            var raised = false;
            var randomItem = sameItems[0];
            inventory.OnGet += (sender, args) =>
            {
                Assert.That(args.Data, Has.Count.EqualTo(1));
                Assert.That(args.Data.Select(x => x.Item), Has.All.EqualTo(randomItem));
                raised = true;
            };

            inventory.Get(sameItems[0]);

            Assert.That(raised, Is.True, "OnGet event was not raised");
        }

        [Test]
        public void GetItem_ExistingItems_ReturnsFirstFoundItem()
        {
            var size = this.GenerateRandomSize();
            var item = this.itemFactory.CreateDefault();
            var inventory = this.inventoryFactory.FullContainer(size, item);

            var result = inventory.Get(item);

            Assert.That(result, Is.Not.Null.And.EqualTo(item));
        }
    }
}
