# Lazy Stack Inventory Diagram
The `LazyStackInventory` class is a generic container that holds and manages items in slots that can hold more than one amount of the same type, but stores only one entity.

```mermaid
---
config:
  theme: mc
  look: classic
  class:
    hideEmptyMembersBox: true
---
classDiagram
direction TB

namespace TheChest.Core {
    class StackContainer~T~ {
    }
}
<<abstract>> StackContainer

namespace TheChest.Inventories.Containers {
    class LazyStackInventory~T~ {
        - IInventoryLazyStackSlot~T~[] slots
        + IInventoryLazyStackSlot~T~ this[int index]

        + LazyStackInventory()
        + LazyStackInventory(int size, int maxStackSize)
        + LazyStackInventory((T item, int amount)[] items, int maxAmount)
        + LazyStackInventory(IInventoryLazyStackSlot~T~[] slots)

	    + ~~event~~ OnGet: LazyStackInventoryGetEventHandler~T~ 
	    + ~~event~~ OnAdd: LazyStackInventoryAddEventHandler~T~
	    + ~~event~~ OnMove: LazyStackInventoryMoveEventHandler~T~ 
	    + ~~event~~ OnReplace: LazyStackInventoryReplaceEventHandler~T~ 

        ~ bool CanAddItems(T item, int amount = 1)
        + bool CanAdd(T item, int amount = 1)
        + bool CanAddAt(T item, int index, int amount = 1)

        ~ int AddItem(T item, int amount)
        + bool TryAdd(T item, int amount = 1)
        + void Add(T item, int amount = 1)

        ~ void AddItemAt(T item, int index, int amount)
        + bool TryAddAt(T item, int index, int amount = 1)
        + void AddAt(T item, int index, int amount = 1)

        + T[] Clear()

        + T? Get(int index)
        + T? Get(T item)
        + T[] Get(T item, int amount)
        + T[] Get(int index, int amount)
        + T[] GetAll(T item)
        + T[] GetAll(int index)
        + bool TryGet(int index, out T[] items)
        + bool TryGet(int index, int amount, out T[] items)
        + bool TryGet(T item, int amount, out T[] items)
        + bool CanGet(int index, int amount = 1)
        + bool CanGet(T item, int amount = 1)

        + int Count(T item)

        ~ bool CanMoveItems(int origin, int target)
        + bool CanMove(int origin, int target)
        + bool TryMove(int origin, int target)
        
        ~ void MoveItems(int origin, int target)
        + void Move(int origin, int target)

        + bool CanReplace(T item, int index, int amount)
        + bool TryReplace(T item, int index, int amount, out T[] oldItems)
        + T[] Replace(T item, int index, int amount)
    }
}

namespace TheChest.Inventories.Slots.Interfaces {
    class IInventoryLazyStackSlot~T~ {
        + bool Contains(T item)
        
        + bool CanAdd(T item, int amount = 1)
        + void Add(T item, int amount = 1)

        + bool CanReplace(T item, int amount = 1)
        + bool TryReplace(T item, int amount, out T[] oldItems)
        + T[] Replace(T item, int amount = 1)
        
        + bool CanGet(int amount = 1)
        + T[] Get(int amount = 1)
        + T[] GetAll()
        + bool TryGet(out T[] items)
        + bool TryGet(int amount, out T[] items)
    }
}
<<interface>> IInventoryLazyStackSlot

namespace TheChest.Inventories.Containers.Interfaces {
    class ILazyStackInventory~T~ {
	    + ~~event~~ OnGet: LazyStackInventoryGetEventHandler~T~ 
	    + ~~event~~ OnAdd: LazyStackInventoryAddEventHandler~T~ 
	    + ~~event~~ OnMove: LazyStackInventoryMoveEventHandler~T~ 
	    + ~~event~~ OnReplace: LazyStackInventoryReplaceEventHandler~T~ 
        
        + T? Get(int index)
        + T? Get(T item)
        + T[] Get(T item, int amount)
        + T[] GetAll(T item)
        + int Count(T item)
        + bool TryGet(int index, out T[] items)
        + bool TryGet(int index, int amount, out T[] items)
        + bool TryGet(T item, int amount, out T[] items)
        
        + T[] Get(int index, int amount)
        + T[] GetAll(int index)
        + bool CanGet(int index, int amount = 1)
        + bool CanGet(T item, int amount = 1)
        
        + bool CanAdd(T item)
        + bool CanAdd(T item, int amount)
        + bool CanAddAt(T item, int index, int amount)

        + bool TryAdd(T item, int amount = 1)
        + void Add(T item, int amount = 1)
        + bool TryAddAt(T item, int index, int amount = 1)
        + void AddAt(T item, int index, int amount = 1)
        
        + bool CanMove(int origin, int target)
        + bool TryMove(int origin, int target)
        + void Move(int origin, int target)
        
        + T[] Clear()
        
        + bool CanReplace(T item, int index, int amount)
        + bool TryReplace(T item, int index, int amount, out T[] oldItems)
        + T[] Replace(T item, int index, int amount)
    }
}
<<interface>> ILazyStackInventory

LazyStackInventory~T~ --|> StackContainer~T~
LazyStackInventory~T~ ..|> ILazyStackInventory~T~
LazyStackInventory~T~ o-- IInventoryLazyStackSlot~T~
```

## Inventory Lazy Stack Slot Diagram
The `InventoryLazyStackSlot` class can hold and manage a single item inside it, but can also hold more than one amount of the same type.

```mermaid
---
config:
  theme: mc
  look: classic
  class:
    hideEmptyMembersBox: true
---
classDiagram
direction TB

namespace TheChest.Core {
    class LazyStackSlot~T~ {
    }
}
<<abstract>> LazyStackSlot

namespace TheChest.Inventories {
    class IInventoryLazyStackSlot~T~ {
        + bool CanAdd(T item, int amount = 1)
        + void Add(T item, int amount = 1)

        + bool CanReplace(T item, int amount = 1)
        + bool TryReplace(T item, int amount, out T[] oldItems)
        + T[] Replace(T item, int amount = 1)

        + T[] Get(int amount = 1)
        + T[] GetAll()
        + bool TryGet(out T[] items)
        + bool TryGet(int amount, out T[] items)
        + bool Contains(T item)
    }
    class InventoryLazyStackSlot~T~ {
        + InventoryLazyStackSlot()
        + InventoryLazyStackSlot(T content, int amount = 1, int maxStackAmount = 1)
        
        ~ void SetContent(T item, int amount)

        + bool Contains(T item)
        
        ~ int AddItems(T item, int amount = 1)
        + bool CanAdd(T item, int amount = 1)
        + bool TryAdd(T item, int amount = 1)
        + void Add(T item, int amount = 1)
        
        + bool CanReplace(T item, int amount = 1)
        + bool TryReplace(T item, int amount, out T[] oldItems)
        + T[] Replace(T item, int amount = 1)
        
        ~ T[] Clear()
        ~ T[] GetContent(int requestedAmount)
        + T[] Get(int amount = 1)
        + T[] GetAll()
        + bool TryGet(out T[] items)
        + bool TryGet(int amount, out T[] items)
    }
}
<<interface>> IInventoryLazyStackSlot
InventoryLazyStackSlot~T~ --|> LazyStackSlot~T~
InventoryLazyStackSlot~T~ ..|> IInventoryLazyStackSlot~T~
```
