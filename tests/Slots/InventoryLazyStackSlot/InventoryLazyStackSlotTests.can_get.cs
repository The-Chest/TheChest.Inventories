using System;
using NUnit.Framework;

namespace TheChest.Inventories.Tests.Slots.InventoryLazyStackSlot
{
    public partial class InventoryLazyStackSlotTests<T>
    {
        [TestCase(0)]
        [TestCase(-1)]
        public void CanGet_NonPositiveAmount_ThrowsArgumentOutOfRangeException(int amount)
        {
            var stackSize = this.random.Next(MIN_STACK_SIZE_TEST, MAX_STACK_SIZE_TEST);
            var slot = this.slotFactory.Empty(stackSize);

            Assert.That(
                () => slot.CanGet(amount),
                Throws.TypeOf<ArgumentOutOfRangeException>().With.Property("ParamName").EqualTo("amount")
            );
        }

        [Test]
        public void CanGet_EmptySlot_ReturnsFalse()
        {
            var stackSize = this.random.Next(MIN_STACK_SIZE_TEST, MAX_STACK_SIZE_TEST);
            var slot = this.slotFactory.Empty(stackSize);

            var result = slot.CanGet();

            Assert.That(result, Is.False);
        }

        [Test]
        public void CanGet_InsufficientItems_ReturnsFalse()
        {
            var item = this.itemFactory.CreateDefault();
            var stackSize = this.random.Next(MIN_STACK_SIZE_TEST, MAX_STACK_SIZE_TEST);
            var availableAmount = this.random.Next(1, stackSize);
            var slot = this.slotFactory.WithItem(item, availableAmount, stackSize);

            var result = slot.CanGet(availableAmount + 1);

            Assert.That(result, Is.False);
        }

        [Test]
        public void CanGet_SufficientItems_ReturnsTrue()
        {
            var item = this.itemFactory.CreateDefault();
            var stackSize = this.random.Next(MIN_STACK_SIZE_TEST, MAX_STACK_SIZE_TEST);
            var availableAmount = this.random.Next(1, stackSize + 1);
            var slot = this.slotFactory.WithItem(item, availableAmount, stackSize);

            var result = slot.CanGet(availableAmount);

            Assert.That(result, Is.True);
        }

        [Test]
        public void CanGet_SlotWithItems_DefaultAmount_ReturnsTrue()
        {
            var item = this.itemFactory.CreateDefault();
            var stackSize = this.random.Next(MIN_STACK_SIZE_TEST, MAX_STACK_SIZE_TEST);
            var slot = this.slotFactory.WithItem(item, 1, stackSize);

            var result = slot.CanGet();

            Assert.That(result, Is.True);
        }

        [Test]
        public void CanGet_SlotWithItems_DoesNotRemoveItems()
        {
            var item = this.itemFactory.CreateDefault();
            var stackSize = this.random.Next(MIN_STACK_SIZE_TEST, MAX_STACK_SIZE_TEST);
            var slot = this.slotFactory.WithItem(item, stackSize, stackSize);

            slot.CanGet(stackSize);

            Assert.That(slot.Amount, Is.EqualTo(stackSize));
        }
    }
}
