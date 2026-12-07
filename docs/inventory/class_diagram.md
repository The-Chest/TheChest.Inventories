# Inventory Diagram
The `Inventory` class is a container that holds and manages items in slots.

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
        class Container~T~ {
        }
	}
	namespace TheChest.Inventories {
        class IInventory~T~ {
	        + ~~event~~ OnGet: InventoryGetEventHandler~T~ 
	        + ~~event~~ OnAdd: InventoryAddEventHandler~T~ 
	        + ~~event~~ OnMove: InventoryMoveEventHandler~T~ 
	        + ~~event~~ OnReplace: InventoryReplaceEventHandler~T~ 

	        + T[] GetAll(T item)
	        + T Get(int index)
	        + T Get(T item)
	        + T[] Get(T item, int amount)
			+ bool TryGet(int index, out T item)
			+ bool TryGet(T item, int amount, out T[] items)
			+ bool CanGet(int index)
			+ bool CanGet(T item, int amount)

	        + T[] Clear()

			+ bool TryAdd(params T[] items)
	        + bool CanAdd(params T[] items)
	        + void Add(params T[] items)

			+ bool TryAddAt(T item, int index)
	        + bool CanAddAt(T item, int index)
	        + void AddAt(T item, int index)

	        + bool CanMove(int origin, int target)
	        + bool TryMove(int origin, int target)
	        + void Move(int origin, int target)

	        + bool CanReplace(T item, int index)
			+ bool TryReplace(T item, int index, out T oldItem)
	        + T Replace(T item, int index)

	        + int Count(T item)
        }
        class IInventorySlot~T~ {
	        + bool CanAdd(T item)
	        + void Add(T item)
			+ bool TryAdd(T item)

			+ bool CanReplace(T item)
	        + T Replace(T item)
			+ bool TryReplace(T item, out T oldItem)

			+ bool CanGet()
	        + T Get()
			+ bool TryGet(out T item)

	        + bool Contains(T item)
        }
        class Inventory~T~ {
	        - IInventorySlot~T~[] slots
	        + IInventorySlot~T~ this[int index]

	        + ~~event~~ OnGet: InventoryGetEventHandler~T~ 
	        + ~~event~~ OnAdd: InventoryAddEventHandler~T~ 
	        + ~~event~~ OnMove: InventoryMoveEventHandler~T~ 
	        + ~~event~~ OnReplace: InventoryReplaceEventHandler~T~ 
	        
			+ Inventory()
			+ Inventory(int size)
			+ Inventory(T[] items)
			+ Inventory(T[] items, int size)
			+ Inventory(IInventorySlot~T~[] slots)
			
            # bool CanAddItems(T[] items)
			# bool AddItems(T[] items)
			+ bool TryAdd(params T[] items)
	        + bool CanAdd(params T[] items)
	        + void Add(params T[] items)

			+ bool TryAddAt(T item, int index)
	        + bool CanAddAt(T item, int index)
	        + void AddAt(T item, int index)

	        + T[] Clear()

			~ T GetItem(int index)
	        + T[] GetAll(T item)
	        + T Get(int index)
	        + T Get(T item)
	        + T[] Get(T item, int amount)
			+ bool TryGet(int index, out T item)
			+ bool TryGet(T item, int amount, out T[] items)
			+ bool CanGet(int index)
			+ bool CanGet(T item, int amount)

	        + int Count(T item)
			- ContainsItem(int index, T item)

	        + bool CanReplace(T item, int index)
			+ bool TryReplace(T item, int index, out T oldItem)
	        + T Replace(T item, int index)

	        + bool CanMove(int origin, int target)
	        + bool TryMove(int origin, int target)
	        + void Move(int origin, int target)
        }
        class IInteractiveContainer~T~{
	        + ~~event~~ OnMove: InventoryMoveEventHandler 
            + void Move(int origin, int target)
            + T[] Clear()
        } 
	}

	<<abstract>> Container
	<<interface>> IInventory
	<<interface>> IInventorySlot
	<<interface>> IInteractiveContainer

    Inventory --|> Container
    Inventory ..|> IInventory
    Inventory ..|> IInteractiveContainer
    IInventorySlot ..* Inventory
```

## InventorySlot Diagram
The `InventorySlot` class can hold and manage a single item inside it.

```mermaid
---
config:
  theme: mc
  look: classic
  class:
    hideEmptyMembersBox: true
---
classDiagram
direction BT

namespace TheChest.Core {
    class Slot~T~ {
    }
}
<<abstract>> Slot

namespace TheChest.Inventories {
    class IInventorySlot~T~ {
	    + bool CanAdd(T item)
	    + void Add(T item)
		+ bool TryAdd(T item)

		+ bool CanReplace(T item)
	    + T Replace(T item)
		+ bool TryReplace(T item, out T oldItem)

		+ bool CanGet()
	    + T Get()
		+ bool TryGet(out T item)

	    + bool Contains(T item)
    }
    class InventorySlot~T~ {
        + InventorySlot()
        + InventorySlot(T currentItem)

	    + bool CanAdd(T item)
	    + void Add(T item)
		+ bool TryAdd(T item)

		+ bool CanReplace(T item)
	    + T Replace(T item)
		+ bool TryReplace(T item, out T oldItem)

		+ bool CanGet()
	    + T Get()
		+ bool TryGet(out T item)

	    + bool Contains(T item)
    }
}

<<interface>> IInventorySlot

InventorySlot~T~ --|> Slot~T~ 
InventorySlot~T~ ..|> IInventorySlot~T~
```
