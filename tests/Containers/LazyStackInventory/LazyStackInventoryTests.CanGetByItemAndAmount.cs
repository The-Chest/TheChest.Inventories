using System;
using System.Linq;
using NUnit.Framework;

namespace TheChest.Inventories.Tests.Containers.LazyStackInventory
{
    public partial class LazyStackInventoryTests<T>
    {
        [Test]
        public void CanGetByItemAndAmount_NullItem_ThrowsArgumentNullException()
        {
            var (size, stackSize) = this.GenerateRandomSizeAndStackSize();
            var inventory = this.inventoryFactory.EmptyContainer(size, stackSize);

            Assert.That(
                () => inventory.CanGet((T)default!, 1),
                Throws.ArgumentNullException.With.Property("ParamName").EqualTo("item")
            );
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void CanGetByItemAndAmount_NonPositiveAmount_ThrowsArgumentOutOfRangeException(int amount)
        {
            var (size, stackSize) = this.GenerateRandomSizeAndStackSize();
            var inventory = this.inventoryFactory.EmptyContainer(size, stackSize);
            var item = this.itemFactory.CreateDefault();

            Assert.That(
                () => inventory.CanGet(item, amount),
                Throws.TypeOf<ArgumentOutOfRangeException>().With.Property("ParamName").EqualTo("amount")
            );
        }

        [Test]
        public void CanGetByItemAndAmount_ItemNotFound_ReturnsFalse()
        {
            var (size, stackSize) = this.GenerateRandomSizeAndStackSize();
            var inventory = this.inventoryFactory.EmptyContainer(size, stackSize);
            var item = this.itemFactory.CreateDefault();

            var result = inventory.CanGet(item);

            Assert.That(result, Is.False);
        }

        [Test]
        public void CanGetByItemAndAmount_InsufficientItems_ReturnsFalse()
        {
            var (size, stackSize) = this.GenerateRandomSizeAndStackSize();
            var item = this.itemFactory.CreateDefault();
            var inventory = this.inventoryFactory.FullContainer(size, stackSize, item);

            var result = inventory.CanGet(item, size * stackSize + 1);

            Assert.That(result, Is.False);
        }

        [Test]
        public void CanGetByItemAndAmount_EnoughItemsAcrossSlots_ReturnsTrue()
        {
            var (size, stackSize) = this.GenerateRandomSizeAndStackSize();
            var item = this.itemFactory.CreateDefault();
            var inventory = this.inventoryFactory.FullContainer(size, stackSize, item);

            var result = inventory.CanGet(item, stackSize + 1);

            Assert.That(result, Is.True);
        }

        [Test]
        public void CanGetByItemAndAmount_EnoughItemsAcrossSlots_DoesNotRemoveItems()
        {
            var (size, stackSize) = this.GenerateRandomSizeAndStackSize();
            var item = this.itemFactory.CreateDefault();
            var inventory = this.inventoryFactory.FullContainer(size, stackSize, item);

            inventory.CanGet(item, stackSize + 1);

            Assert.That(inventory.Count(slot => slot.Contains(item)), Is.EqualTo(size * stackSize));
        }
    }
}
