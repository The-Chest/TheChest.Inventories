using NUnit.Framework;
using System.Linq;
using System;
using TheChest.Tests.Common.Attributes;
﻿
namespace TheChest.Inventories.Tests.Containers.Interfaces
{
    public partial class IReadableInventoryTests<T>
    {
        [TestCase(0)]
        [TestCase(-1)]
        public void GetItems_InvalidAmount_ThrowsArgumentOutOfRangeException(int amount)
        {
            var size = this.GenerateRandomSize();
            var item = this.itemFactory.CreateDefault();
            var inventory = this.inventoryFactory.FullContainer(size, item);

            Assert.That(
                () => inventory.Get(item, amount),
                Throws.Exception.TypeOf<ArgumentOutOfRangeException>()
            );
        }

        [Test]
        [IgnoreIfValueType]
        public void GetItems_NullItem_ThrowsArgumentNullException()
        {
            var size = this.GenerateRandomSize();
            var inventory = this.inventoryFactory.EmptyContainer(size);
            Assert.That(() => inventory.Get(item: default!, amount: 1), Throws.ArgumentNullException);
        }

        [Test]
        public void GetItems_EmptyInventory_DoesNotCallOnGetEvent()
        {
            var size = this.GenerateRandomSize();
            var inventory = this.inventoryFactory.EmptyContainer(size);
            
            inventory.OnGet += (sender, args) => Assert.Fail("OnGet should not be called if no item is found");
            
            inventory.Get(this.itemFactory.CreateRandom(), 10);
        }

        [Test]
        [IgnoreIfValueType]
        public void GetItems_ExistingItemOnSlot_CallsOnGetEvent()
        {
            var inventorySize = this.random.Next(MIN_SIZE_TEST, MAX_SIZE_TEST);
            var expectedAmount = this.random.Next(1, inventorySize / 2);
            var items = this.itemFactory.CreateMany(expectedAmount);
            var inventory = this.inventoryFactory.ShuffledItemsContainer(inventorySize, items);

            var raised = false;
            inventory.OnGet += (sender, args) =>
            {
                Assert.That(args.Data, Has.Count.EqualTo(expectedAmount));
                Assert.That(args.Data.Select(x => x.Item), Is.EqualTo(items));
                raised = true;
            };
            inventory.Get(items[0], expectedAmount);

            Assert.That(raised, Is.True, "OnGet event was not raised");
        }

        [Test]
        public void GetItems_ValidAmountWithItems_ReturnsItemArrayWithMaxAvailable()
        {
            var size = this.GenerateRandomSize();
            var expectedAmount = this.random.Next(1, size / 2);
            var items = this.itemFactory.CreateMany(expectedAmount);
            var inventory = this.inventoryFactory.ShuffledItemsContainer(size, items);

            var amount = this.random.Next(expectedAmount, size);
            var result = inventory.Get(items[0], amount);

            Assert.That(result, Has.Length.EqualTo(expectedAmount));
        }

        [Test]
        public void GetItems_ValidAmountFullInventory_ReturnsItemArrayWithAmountSize()
        {
            var size = this.GenerateRandomSize();
            var item = this.itemFactory.CreateDefault();
            var inventory = this.inventoryFactory.FullContainer(size, item);

            var amount = this.random.Next(1, size);
            var result = inventory.Get(item, amount);

            Assert.That(result, Has.Length.EqualTo(amount));
        }

        [Test]
        public void GetItems_ValidAmountNotFoundItem_ReturnsEmptyArray()
        {
            var size = this.GenerateRandomSize();
            var item = this.itemFactory.CreateDefault();
            var inventory = this.inventoryFactory.FullContainer(size, item);

            var amount = this.random.Next(1, size);
            var result = inventory.Get(this.itemFactory.CreateRandom(), amount);

            Assert.That(result, Has.Length.EqualTo(0));
        }
    }
}
