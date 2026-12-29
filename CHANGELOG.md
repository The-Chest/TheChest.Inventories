# v0.23.0

## What's New
* Inventories
  * `IReadableInventory<T>` provides inventory retrieval operations
    * `OnGet` - Event raised when items are retrieved
    * `TryGet(int index, out T item)` - Tries to retrieve the item at an index without throwing when unavailable
    * `TryGet(T item, int amount, out T[] items)` - Tries to retrieve the requested matching items without throwing when unavailable
    * `CanGet(int index)` - Checks whether an item can be retrieved from an index
    * `CanGet(T item, int amount)` - Checks whether the requested amount of a matching item can be retrieved
    * `Get(int index)` - Retrieves the item at an index
    * `Get(T item)` - Retrieves the first matching item
    * `Get(T item, int amount)` - Retrieves up to the requested amount of matching items
    * `GetAll(T item)` - Retrieves all matching items
    * `Clear()` - Retrieves and removes every item

## What's Changed
* `IInventory<T>` inherits `IReadableInventory<T>` for retrieval operations and declares inventory add, move, and replace operations

## Known Issues
* **The Current Architecture is still not stable for the final version yet**
  * The namespaces will be refactored
* **Event system will need an improvement on creation/dispatch**
  * The new Event API is being planned
* `Exception`s when an Array is null are being repeated in multiple methods, it might be good to have a validation method
* Project size is increasing and the library is not "lightweight" anymore 
  * The project might be separated into multiple packages in the future
  * Internal extension methods are increasing the complexity of the code and might need a refactor or be removed
  * `StackInventory<T>` class is too complex and needs some refactors 
* `Move` methods implementation are a bit unstable but it is working 
  * It needs a rework
* Slot removing methods using `System.Reflection` for value type checking and setting content to null
 * Changes in `TheChest.Core` are needed to improve a way to set the content
* No idea about how is the code performance...
* TryGet for `StackInventory` and `LazyStackInventory` seems not be necessary due to the fact that the methods `Get` returns an empty array when the slot is empty, but it might be good to have a `CanGet` method to check whether items can be retrieved
* Replace methods can throw `InvalidOperationException` when the slot is empty; the project needs a `TryReplace` method to avoid throwing exceptions in some cases
* Some validations are duplicated through slots and inventories classes
  * The public methods from slots will still have the validations while new methods with no validations will be added (internal only)

## What's Next
* Add `TryReplace` methods to avoid throwing exceptions in some cases
* Remove obsolete `Get` methods
* Remove methods without index reference (`Add` and `Get`) from Inventory classes
* Interface Improvements
* Event Handling Improvements

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.22.0...v0.23.0

# v0.22.0

## What's Changed
* Project is now using `TheChest.Core` v0.24.0
  * Now Inventory clases can use `Linq` extension methods since they implement the `IEnumerable<T>` interface

## What's Removed
* `Count(T item)` from `IInventory<T>`, `IStackInventory<T>`, `ILazyStackInventory<T>` and their implementations.
* `Get()` from `IInventoryStackSlot<T>` and `InventoryStackSlot<T>`; use `Get(1)` or `GetAll()` instead.
* `CanReplace(T item)` from `IInventoryStackSlot<T>` and `InventoryStackSlot<T>`; use `CanReplace(T[] items)` instead.
* `Replace(T item)` from `IInventoryStackSlot<T>` and `InventoryStackSlot<T>`; use `Replace(T[] items)` instead.

### `IStackInventory<T>` and `StackInventory<T>`
* `AddAt(T item, int index)`; use `AddAt(T[] items, int index)` instead.
* `Get(int index)`; use `Get(int index, int amount = 1)` instead.
* `Get(T item)`; use `Get(T item, int amount = 1)` instead.

### `ILazyStackInventory<T>` and `LazyStackInventory<T>`
* `Get(int index)`; use `Get(int index, int amount)` instead.
* `Get(T item)`; use `Get(T item, int amount)` instead.

## Known Issues
* **The Current Architecture is not stable for the final version yet**
* **Event system will need an improvement on creation/dispatch**
  * The new Event API is being planned
* `Exception`s when an Array is null are being repeated in multiple methods, it might be good to have a validation method
* Project size is increasing and the library is not "lightweight" anymore 
  * The project might be separated into multiple packages in the future
  * Inventory classes have too many methods
    * Multiple interfaces for different use cases ([#67](https://github.com/The-Chest/TheChest.Inventories/issues/67)) will be created
    * Some methods might be removed/moved to extension methods if they are not essential for the inventory's main features 
    * The Container classes are separated files in partial classes temporarily, they'll go back to a one file class when the refactor is done
  * Internal extension methods are increasing the complexity of the code and might need a refactor or be removed
  * `StackInventory<T>` class is too complex and needs some refactors 
* `Move` methods implementation are a bit unstable but it is working 
    * It needs a rework
* Slot removing methods using `System.Reflection` for value type checking and setting content to null
  * Changes in `TheChest.Core` are needed to improve a way to set the content
* No idea about how is the code performance...
* TryGet for `StackInventory` and `LazyStackInventory` seems not be necessary due to the fact that the methods `Get` returns an empty array when the slot is empty, but it might be good to have a `CanGet` method to check whether items can be retrieved
* Replace methods can throw `InvalidOperationException` when the slot is empty; the project needs a `TryReplace` method to avoid throwing exceptions in some cases
* Some validations are duplicated through slots and inventories classes
    * The public methods from slots will still have the validations while new methods with no validations will be added (internal only)

## What's Next
* Add `TryReplace` methods to avoid throwing exceptions in some cases
* Remove obsolete `Get` methods
* Remove methods without index reference (`Add` and `Get`) from Inventory classes
* Interface Improvements
* Event Handling Improvements

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.21.0...v0.22.0

# v0.21.0

## What's Added

### Inventories
* `IInventory<T>` and `Inventory<T>`
  * `TryGet(int index, out T item)` and `TryGet(T item, int amount, out T[] items)` to retrieve items without throwing when the requested item is unavailable
  * `CanGet(int index)` and `CanGet(T item, int amount)` to check whether items can be retrieved
* `IStackInventory<T>` and `StackInventory<T>`
  * `CanGet(int index, int amount = 1)` to check whether items can be retrieved from a stack; `amount` defaults to 1
  * `TryGet(int index, out T[] items)`, `TryGet(int index, int amount, out T[] items)`, and `TryGet(T item, int amount, out T[] items)` to retrieve items without throwing when the requested items are unavailable
* `ILazyStackInventory<T>` and `LazyStackInventory<T>`
  * `TryGet(int index, out T[] items)`, `TryGet(int index, int amount, out T[] items)` and `TryGet(T item, int amount, out T[] items)` to retrieve items without throwing when the requested items are unavailable
  * `CanGet(int index, int amount = 1)` and `CanGet(T item, int amount = 1)` to check whether items can be retrieved;

### Slots
* `IInventorySlot<T>` and `InventorySlot<T>`
  * `TryGet(out T item)` to retrieve the item without throwing when the slot is empty
  * `CanGet()` to check whether the slot has an item to retrieve
* `IInventoryStackSlot<T>` and `InventoryStackSlot<T>`
  * `TryGet(out T[] items)` to retrieve all items without throwing when the slot is empty
  * `CanGet(int amount)` to check whether the slot contains enough items to retrieve
* `IInventoryLazyStackSlot<T>` and `InventoryLazyStackSlot<T>`
  * `TryGet(out T[] items)` to retrieve all items without throwing when the slot is empty
  * `TryGet(int amount, out T[] items)` to retrieve an amount of items without throwing when the slot contains fewer items than requested
  * `CanGet(int amount = 1)` to check whether the slot contains enough items to retrieve

## What's Changed
* Improve `Inventory<T>` retrieval methods to consider only matching, retrievable slots and centralize retrieval processing

## Known Issues
* **The Current Architecture is not stable for the final version yet**
* **Event system will need an improvement on creation/dispatch**
  * The new Event API is being planned
* `Exception`s when an Array is null are being repeated in multiple methods, it might be good to have a validation method
* Project size is increasing and the library is not "lightweight" anymore 
  * The project might be separated into multiple packages in the future
  * Inventory classes have too many methods
    * Multiple interfaces for different use cases ([#67](https://github.com/The-Chest/TheChest.Inventories/issues/67)) will be created
    * Some methods might be removed/moved to extension methods if they are not essential for the inventory's main features 
    * The Container classes are separated files in partial classes temporarily, they'll go back to a one file class when the refactor is done
  * Internal extension methods are increasing the complexity of the code and might need a refactor or be removed
  * `StackInventory<T>` class is too complex and needs some refactors 
* `Move` methods implementation are a bit unstable but it is working 
    * It needs a rework
* Slot removing methods using `System.Reflection` for value type checking and setting content to null
  * Changes in `TheChest.Core` are needed to improve a way to set the content
* No idea about how is the code performance...
* TryGet for `StackInventory` and `LazyStackInventory` seems not be necessary due to the fact that the methods `Get` returns an empty array when the slot is empty, but it might be good to have a `CanGet` method to check whether items can be retrieved
* Replace methods can throw `InvalidOperationException` when the slot is empty; the project needs a `TryReplace` method to avoid throwing exceptions in some cases
* Some validations are duplicated through slots and inventories classes
    * The public methods from slots will still have the validations while new methods with no validations will be added (internal only)

## What's Next
* Add `TryReplace` methods to avoid throwing exceptions in some cases
* Remove obsolete `Get` methods
* Event Handling Improvements

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.20.0...v0.21.0

# v0.20.0

## What's Added
* `.NET 6`, `.NET 7`, `.NET 8` and `.NET 9` to the officially tested runtime matrix.

## What's Changed
* Add method return types
  * `IInventory<T>` and `Inventory<T>`
    * `Add(params T[] items)` - Returns `void` instead of `T[]` and throws an exception when all items cannot be added
    * `AddAt(T item, int index)` - Returns `void` instead of `bool` and throws an exception when the item cannot be added
  * `IStackInventory<T>` and `StackInventory<T>`
    * `Add(params T[] items)` - Returns `void` instead of `T[]` and throws an exception when all items cannot be added
    * `AddAt(T item, int index)` - Returns `void` instead of `bool` and throws an exception when the item cannot be added
    * `AddAt(T[] items, int index)` - Returns `void` instead of `T[]` and throws an exception when all items cannot be added
  * `ILazyStackInventory<T>` and `LazyStackInventory<T>`
    * `TryAdd(T item, int amount = 1)` - Makes `amount` optional with a default value of `1`
    * `Add(T item, int amount = 1)` - Returns `void` instead of `int` and throws an exception when all items cannot be added
    * `TryAddAt(T item, int index, int amount = 1)` - Makes `amount` optional with a default value of `1`
    * `AddAt(T item, int index, int amount = 1)` - Returns `void` instead of `int`, makes `amount` optional with a default value of `1`, and throws an exception when all items cannot be added
* Slot Add method return types
  * `IInventorySlot<T>` and `InventorySlot<T>`
    * `Add(T item)` - Returns `void` instead of `bool` and throws an exception when the item cannot be added
  * `IInventoryStackSlot<T>` and `InventoryStackSlot<T>`
    * `Add(T[] items)` - Returns `void` instead of `T[]` and throws an exception when all items cannot be added
  * `IInventoryLazyStackSlot<T>` and `InventoryLazyStackSlot<T>`
    * `Add(T item, int amount = 1)` - Returns `void` instead of `int` and throws an exception when all items cannot be added

## What's Removed
### Inventories
* `IInventory<T>` and `Inventory<T>`
  * `CanAdd(T item)` - Use `CanAdd(params T[] items)` instead
  * `Add(T item)` - Use `Add(params T[] items)` instead
* `IStackInventory<T>` and `StackInventory<T>`
  * `CanAdd(T item)` - Use `CanAdd(params T[] items)` instead
  * `CanAddAt(T item, int index)` - Use `CanAddAt(T[] items, int index)` instead
  * `Add(T item)` - Use `Add(params T[] items)` instead
* `ILazyStackInventory<T>` and `LazyStackInventory<T>`
  * `Add(T item)` - Use `Add(T item, int amount)` instead
### Slots
* `IInventoryStackSlot<T>` and `InventoryStackSlot<T>`
  * `CanAdd(T item)` - Use `CanAdd(params T[] items)` instead
  * `Add(T item)` - Use `Add(T[] items)` instead

## Known Issues
* **The Current Architecture is not stable for the final version yet**
* **Event system will need an improvement on creation/dispatch**
  * The new Event API is being planned
* `Exception`s when an Array is null are being repeated in multiple methods, it might be good to have a validation method
* Project size is increasing and the library is not "lightweight" anymore 
  * The project might be separated into multiple packages in the future
  * Inventory classes have too many methods
    * Multiple interfaces for different use cases ([#67](https://github.com/The-Chest/TheChest.Inventories/issues/67)) will be created
    * Some methods might be removed/moved to extension methods if they are not essential for the inventory's main features 
    * The Container classes are separated files in partial classes temporarily, they'll go back to a one file class when the refactor is done
  * Internal extension methods are increasing the complexity of the code and might need a refactor or be removed
  * `StackInventory<T>` class is too complex and needs some refactors 
* `Move` methods implementation are a bit unstable but it is working 
    * It needs a rework
* Slot removing methods using `System.Reflection` for value type checking and setting content to null
  * Changes in `TheChest.Core` are needed to improve a way to set the content
* No idea about how is the code performance...
* Now that Get/Replace Methods can throw `InvalidOperationException` when the slot is empty, the project needs a `TryGet`/`TryReplace` method to avoid throwing exceptions in some cases 
* Some validations are duplicated through slots and inventories classes
    * The public methods from slots will still have the validations while new methods with no validations will be added (internal only)

## What's Next
* Add `TryGet`/`TryReplace` methods to avoid throwing exceptions in some cases
* Remove obsolete `Get` methods
* Event Handling Improvements

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.19.0...v0.20.0

---
# v0.19.0

## What's Added
* Constructors
  * `StackInventory<T>`
    * `StackInventory(T[] items, int maxStackSize, int size)` - Creates an inventory with the provided items, maximum stack size, and number of slots

## What's changed
* Project is now using `TheChest.Core` [v0.19.0](https://github.com/The-Chest/TheChest.Core/releases/tag/v0.19.0)
    * Since `Content` is an `IEnumerable<T>`, it is now assigned new values using `Append` and `Concat`.
* Inventory count methods
  * `IInventory<T>` and `Inventory<T>`
    * Count
      * `Count(T item)` - Replaces `GetCount(T item)` and returns the amount of the item in the inventory
  * `IStackInventory<T>` and `StackInventory<T>`
    * Count
      * `Count(T item)` - Replaces `GetCount(T item)` and returns the amount of the item in the inventory
  * `ILazyStackInventory<T>` and `LazyStackInventory<T>`
    * Count
      * `Count(T item)` - Replaces `GetCount(T item)` and returns the amount of the item in the inventory

## Known Issues
* **The Current Architecture is not stable for the final version yet**
* **Event system will need an improvement on creation/dispatch**
  * The new Event API is being planned
* `Exception`s when an Array is null are being repeated in multiple methods, it might be good to have a validation method
* Project size is increasing and the library is not "lightweight" anymore 
  * The project might be separated into multiple packages in the future
  * Inventory classes have too many methods
    * Multiple interfaces for different use cases ([#67](https://github.com/The-Chest/TheChest.Inventories/issues/67)) will be created
    * Some methods might be removed/moved to extension methods if they are not essential for the inventory's main features 
    * The Container classes are separated files in partial classes temporarily, they'll go back to a one file class when the refactor is done
  * Internal extension methods are increasing the complexity of the code and might need a refactor or be removed
  * `StackInventory<T>` class is too complex and needs some refactors 
* Interface unit tests will be removed soon and the implementation unit tests will be refactored to be more simple and easier to understand 
* `Move` methods implementation are a bit unstable but it is working 
    * It needs a rework
* Slot removing methods using `System.Reflection` for value type checking and setting content to null
  * Changes in `TheChest.Core` are needed to improve a way to set the content
* No idea about how is the code performance...
* Now that Get/Replace Methods can throw `InvalidOperationException` when the slot is empty, the project needs a `TryGet`/`TryReplace` method to avoid throwing exceptions in some cases 
* Some validations are duplicated through slots and inventories classes
    * The public methods from slots will still have the validations while new methods with no validations will be added (internal only)

## What's Next
* A refactor in multiple slots and inventories methods to make them more simple and easier to understand and removing the Obsolete methods
* Changes in `Add` method contracts by changing the return type to `void`

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.18.1...v0.19.0

---
# v0.18.1

## What's changed
* `StackInventory<T>` and `LazyStackInventory<T>` has validations for adding items more than the Maximum Available amount
  * `StackInventory<T>`
    * `AddAt(T item, int index)`
     * Throws `InvalidOperationException` if the slot at `index` is full.
    * `AddAt(T[] items, int index)`
     * Throws `InvalidOperationException` if the slot at `index` is full or has no space for all of the `items`.
    * `Add(params T[] items)`
     * Throws `ArgumentException` if `items` has different items inside
     * Throws `InvalidOperationException` if the inventory is full or if there are not enough free slots to add all the items (the error message is different for both)
  * `LazyStackInventory<T>`
    * `Add(T item, int amount)`
     * Throws `InvalidOperationException` if the inventory is full or if there are not enough free slots to add all the items (the error message is different for both)
    * `AddAt(T item, int index, int amount)`
     * Throws `ArgumentOutOfRangeException` when `amount` is bigger than the `MaxAmount` of the slot at `index`
     * Throws `InvalidOperationException` if the slot at `index` is full or has no space for the specified `amount`
* All of `Add` methods in `StackInventory<T>` and `LazyStackInventory<T>` should return zero or true (The return value will be changed to void), otherwie, throw an exception (except the `TryAdd` ones) 

## What's Fixed
* Wrong return message for `LazyStackInventory<T>.Add(T item, int amount)` stating that it returns an `Array<T>` type instead of an `int` type.

## Known Issues
* **The Current Architecture is not stable for the final version yet**
* **Event system will need an improvement on creation/dispatch**
  * The new Event API is being planned
* `Exception`s when an Array is null are being repeated in multiple methods, it might be good to have a validation method
* Project size is increasing and the library is not "lightweight" anymore 
  * The project might be separated into multiple packages in the future
  * Inventory classes have too many methods
    * Multiple interfaces for different use cases ([#67](https://github.com/The-Chest/TheChest.Inventories/issues/67)) will be created
    * Some methods might be removed/moved to extension methods if they are not essential for the inventory's main features 
    * The Container classes are separated files in partial classes temporarily, they'll go back to a one file class when the refactor is done
  * Internal extension methods are increasing the complexity of the code and might need a refactor or be removed
  * `StackInventory<T>` class is too complex and needs some refactors 
* Interface unit tests will be removed soon and the implementation unit tests will be refactored to be more simple and easier to understand 
* `Move` methods implementation are a bit unstable but it is working 
    * It might have a basic rework
* Slot removing methods using `System.Reflection` for value type checking and setting content to null
  * Changes in `TheChest.Core` are needed to improve a way to set the content
* No idea about how is the code performance...
* Now that Get/Replace Methods can throw `InvalidOperationException` when the slot is empty, the project might need a `TryGet`/`TryReplace` method to avoid throwing exceptions in some cases 
* Some validations are duplicated through slots and inventories classes
    * The public methods from slots will still have the validations while new methods with no validations will be added (internal only)

## What's Next
* A refactor in multiple slots and inventories methods to make them more simple and easier to understand and removing the Obsolete methods
* [#253](https://github.com/The-Chest/TheChest.Inventories/issues/253) | [#262](https://github.com/The-Chest/TheChest.Inventories/issues/262) - Remove `CanAdd(T item)` and `Add(T item)` from Inventories
* [#294](https://github.com/The-Chest/TheChest.Inventories/issues/294) - Update to Use `TheChest.Core v0.19.0`

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.18.0...v0.18.1

---
# v0.18.0

## What's Added
* Value Type for all of Inventory and Slot classes
  * *It is using `System.Reflection` in the `Inventory` class for value type checking so performance might be an issue* 
* `Inventory<T>` and `StackInventory<T>` now has the protected method `GetItem` and `GetItems`
    * It returns the item from the inventory with no validation, it is used internally by the `Get`
    * It also fires the `OnGet` event when the item is successfully retrieved from the inventory

## What's Changed
* Project is now using `TheChest.Core` v0.18.1

### Inventory
* `Inventory`
  * `Get(int index)` 
    * Now it throws `InvalidOperationException` when the slot is empty instead of returning the default value of `T`
  * `Get(T item)` 
    * Now it throws `InvalidOperationException` when the item is not found instead of returning the default value of `T`
  * `TryAdd(params T[] items)` 
    * Now it throws `ArgumentNullException` when the param `items` is null instead of returning false
  * `Clear()` 
    * Now it checks if the slot is empty before trying to clear it
    * It now allocates internally an `List<T>` with the size of a quarter of the inventory's size to store the cleared items
  * `Move(int origin, int target)`
    * Now it throws `InvalidOperationException` when the origin and target slots are both empty
* `InventorySlot` 
  * `Get()` 
    * Now it throws `InvalidOperationException` when the slot is empty instead of returning the default value of `T`
  * `CanReplace`
    * Now it checks if the current slot is empty, if it is empty it returns false
  * `TryReplace`
    * Now it checks if the current slot is empty, if it is empty it returns false
  * `Replace`
    * Now it throws `InvalidOperationException` when the slot is empty instead of returning the default value of `T`

### Stack
* `StackInventory`
  * Removed validations for event trigger and return
  * `Get(int index)`
    * Now it throws `InvalidOperationException` when the slot is empty instead of returning the default value of `T`
    * It is marked as `Obsolete` and will be removed in the future, use `Get(int index, int amount)` instead
  * `Get(T item)`
    * Now it throws `InvalidOperationException` when the item is not found instead of returning the default value of `T`
    * It is marked as `Obsolete` and will be removed in the future, use `Get(T item, int amount)` instead
  * `CanAddAt(T item, int index)`
    * It is marked as `Obsolete` and will be removed in the future, use `CanAddAt(T[] items, int index)` instead 
  * `AddAt(T item, int index)`
    * It is marked as `Obsolete` and will be removed in the future, use `AddAt(T[] items, int index)` instead 
* `InventoryStackSlot` 
  * `Get()`
    * Now it throws `InvalidOperationException` when the slot is empty instead of returning the default value of `T[]`
    * It is marked as `Obsolete` and will be removed in the future, use `Get(int amount)` instead
  * `Get(int amount)`
    * Will soon have the default value of `amount` as 1, so it can be used as a replacement for the `Get()` method
  * `CanReplace`
    * Now it checks if the current slot is empty, if it is empty it returns false
  * `Replace`
    * Now it throws `InvalidOperationException` when the slot is empty

### LazyStack
* `LazyStackInventory`
  * `Get(int index)`
    * Now it throws `InvalidOperationException` when the slot is empty instead of returning the default value of `T`
    * It is marked as `Obsolete` and will be removed in the future, use `Get(int index, int amount)` instead
  * `Get(T item)`
    * Now it throws `InvalidOperationException` when the item is not found instead of returning the default value of `T`
    * It is marked as `Obsolete` and will be removed in the future, use `Get(T item, int amount)` instead
  * `GetAll(int index)`
    * Now it throws `InvalidOperationException` when the slot is empty instead of returning the default value of `T`
* `InventoryLazyStackSlot` 
  * protected method `Clear` now checks using `System.Reflection` if the `contente` inside the slot is value-type
  * `CanReplace`
    * Now it checks if the current slot is empty, if it is empty it returns false
    * It also checks if the amount replaced is bigger than the `MaxAmount`, if it is empty it returns false
  * `Replace`
    * Now it throws `InvalidOperationException` when the slot is empty or the amount exceeds `MaxAmount`

## What's Removed
* `Add` method call on protected `InventoryStackSlot<T>.ReplaceItems` method

## What's Fixed
* Typos in `LazyStackInventory.Add` return method XML docs
* `InventorySlot.TryReplace` is now marked as `virtual`

## Known Issues
* **The Current Architecture is not stable for the final version yet**
* **Event system will need an improvement on creation/dispatch**
  * The new Event API is being planned
* `Exception`s when an Array is null are being repeated in multiple methods, it might be good to have a validation method
* Project size is increasing and the library is not "lightweight" anymore 
  * The project might be separated into multiple packages in the future
  * Inventory classes have too many methods
    * Multiple interfaces for different use cases ([#67](https://github.com/The-Chest/TheChest.Inventories/issues/67)) will be created
    * Some methods might be removed/moved to extension methods if they are not essential for the inventory's main features 
    * The Container classes are separated files in partial classes temporarily, they'll go back to a one file class when the refactor is done
  * Internal extension methods are increasing the complexity of the code and might need a refactor or be removed
  * `StackInventory<T>` class is too complex and needs some refactors 
* Interface unit tests will be removed soon and the implementation unit tests will be refactored to be more simple and easier to understand 
* `StackInventory<T>` and `LazyStackInventory<T>` Add methods doesn't throw `InvalidOperationException` when has no available space to add the items
    * it just returns the amount of items that couldn't be added, this will be changed in the future to throw an exception instead. 
* `Move` methods implementation are a bit unstable but it is working 
    * It might have a basic rework
* Slot removing methods using `System.Reflection` for value type checking and setting content to null
  * Changes in `TheChest.Core` are needed to improve a way to set the content
* No idea about how is the code performance...
* Now that Get/Replace Methods can throw `InvalidOperationException` when the slot is empty, the project might need a `TryGet`/`TryReplace` method to avoid throwing exceptions in some cases 
* Some validations are duplicated through slots and inventories classes
    * The public methods from slots will still have the validations while new methods with no validations will be added (internal only)

## What's Next
* A refactor in multiple slots and inventories methods to make them more simple and easier to understand and removing the Obsolete methods
* [#253](https://github.com/The-Chest/TheChest.Inventories/issues/253) | [#262](https://github.com/The-Chest/TheChest.Inventories/issues/262) - Remove `CanAdd(T item)` and `Add(T item)` from Inventories
* [#294](https://github.com/The-Chest/TheChest.Inventories/issues/294) - Update to Use `TheChest.Core v0.19.0`

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.17.0...v0.18.0

---
# v0.17.0

## What's Added
* New add methods with attempting to do an action without throwing exceptions when the action is not possible to be done because of the inventory state. 
  * These methods return a boolean or the items that couldn't be added instead of throwing an exception.
  * `Inventory`
    * `TryAdd(T[] items)` - Tries to add all the items in the array to the inventory, returns the items that couldn't be added
    * `TryAddAt(T item, int index)` - Tries to add an item to a specific index, returns the item if it couldn't be added
    * `TryReplace(T item, int index, out T oldItem)` - Tries to replace an item in a specific index, returns `true` on success and outputs the replaced item; otherwise `false` and default value of `T` as the output
    * `TryMove(int origin, int target)` - Tries to move an item from one index to another,  returns `true` on success
  * `StackInventory`
    * `TryAdd(params T[] items)` - Tries to add all items to the inventory and returns `true` when all items are added; otherwise `false`
    * `TryAddAt(T item, int index)` - Tries to add an item to a specific stack slot and returns `true` on success; otherwise `false`
    * `TryReplace(T[] items, int index, out T[] oldItems)` - Tries to replace items in a specific index, returns `true` on success and outputs the replaced items; otherwise `false` and default value of `T[]` as the output
    * `TryMove(int origin, int target)` - Tries to move all items from one index to another, returns `true` on success
  * `LazyStackInventory`
    * `TryAdd(T item, int amount)` - Tries to add the requested amount to the inventory and returns `true` only when all requested items are added
    * `TryAddAt(T item, int index, int amount)` - Tries to add the requested amount to a specific slot and returns `true` only when all requested items are added
    * `TryReplace(T item, int index, int amount, out T[] oldItems)` - Tries to replace the requested amount to a specific slot and returns `true` only when the item is successfully replaced
    * `TryMove(int origin, int target)` - Tries to move all items from on index to another,  returns `true` on success and outputs the replaced item
* New add methods with attempting to do an action without throwing exceptions when the action is not possible to be done because of the slot state. 
  * `InventorySlot`
    * `TryAdd(T item)` - Tries to add an item to the slot and returns `true` on success; otherwise `false`
    * `TryReplace(T item, out T oldItem)` - Tries to replace the item in the slot and returns `true` on success; otherwise `false`
  * `InventoryStackSlot`
    * `TryAdd(T[] items)` - Tries to add all items to the slot and returns `true` when all items are added; otherwise `false` 
    * `TryReplace(T[] items, out T[] oldItems)` - Tries to replace the items in the slot and returns `true` on success and outputs the replaced items; otherwise `false` and default value of `T[]` as the output
  * `InventoryLazyStackSlot`
    * `TryAdd(T item, int amount)` - Tries to add the requested amount to the slot and returns `true` only when all requested items are added
    * `TryReplace(T item, int amount, out T[] oldItems)` - Tries to replace the requested amount to a specific slot and returns `true` only when the item is successfully replaced 

## What's Changed
* `InventorySlot<T>.Add` method now throws `ArgumentNullException` when the param `item` is null instead of just returning false`
* `LazyStackInventory<T>` add implementation refactor
  * Added protected helper `AddItem(T item, int amount)` to centralize inventory-wide add behavior and `OnAdd` event dispatch for successful additions
  * Added protected helper `AddItemAt(T item, int index, int amount)` to centralize add-at-index behavior and `OnAdd` event dispatch for successful additions
  * `Add(T item, int amount)`, `TryAdd(T item, int amount)`, `AddAt(T item, int index, int amount)`, and `TryAddAt(T item, int index, int amount)` now share the centralized add helpers

## What's Removed
* `IInteractiveContainer<T>` - The methods that were in this interface were moved to `IContainer<T>`.

## What's Fixed
* `CanAddItems` and `AddItems` from `LazyStackInventory<T>` now checks if the AvailableAmount in the slot is bigger than zero before trying to add items to it.
* `StackInventory` methods that have `index` params doesn't throw `ArgumentOutOfException` anymore when searched index was equal to `Size`

## Known Issues
* **No support for structs or value types** 
* **The Current Architecture is not stable for the final version yet**
* **Event system will need an improvement on creation/dispatch**
  * The new Event API is being planned
* `ArgumentNullException`s when an Array is null are being repeated in multiple methods, it might be good to have a validation method or a custom attribute to validate the parameters
* Project size is increasing. The library is not "lightweight" anymore and might need to be separated into multiple packages in the future.
  * Inventory classes have too many methods
    * Multiple interfaces for different use cases ([#67](https://github.com/The-Chest/TheChest.Inventories/issues/67)) will be created
    * Some methods might be removed/moved to extension methods if they are not essential for the inventory's main features 
    * The Container classes are separated files in partial classes temporarily, they'll go back to a one file class when the refactor is done
  * Internal extension methods are increasing the complexity of the code and might need a refactor or be removed
  * `StackInventory<T>` class is too complex and needs some refactors 
* Interface unit tests will be removed soon and the implementation unit tests will be refactored to be more simple and easier to understand 
* `StackInventory<T>` and `LazyStackInventory<T>` Add methods doesnt throw `InvalidOperationException` when has no available space to add the items
    * it just returns the amount of items that couldn't be added, this will be changed in the future to throw an exception instead. 
* `Move` methods implementation are a bit unstable but it is working 
    * It might have a basic rework

## What's Next
* [#250](https://github.com/The-Chest/TheChest.Inventories/issues/250) - Support for Struct and Value Types
* [#252](https://github.com/The-Chest/TheChest.Inventories/issues/252) - Changes in Add method contracts
* [#253](https://github.com/The-Chest/TheChest.Inventories/issues/253) | [#262](https://github.com/The-Chest/TheChest.Inventories/issues/262) - Remove `CanAdd(T item)` and `Add(T item)` from Inventories

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.16.0...v0.17.0

---
# v0.16.0

> This Changelog is going to be separated into subsections for each Inventory Type to make it more organized

## What's Added

### Inventory\<T\>
* New protected methods to `Inventory<T>`
  * `CanAddItems(T[] items)` - Checks if an array of items can be added to the inventory
  * `AddItems` - Adds an array of items to the inventory
* New empty constructor to `InventorySlot<T>`

### StackInventory\<T\>
* New protected methods to `StackInventory<T>`
  * `CanAddItems(T[] items)` - Checks if an array of items can be added to the inventory

### LazyStackInventory\<T\>
* New protected methods to `LazyStackInventory<T>`
  * `CanAddItems(T item, int amount)` - Checks if an amount of an item can be added to the inventory

## What's Changed

### Global (These changes applies to the whole project)
* Project's c# version is now 7.3 to increase compatibility
* Exception messages are normalized now.
* Inventories' classes are now partial and divided in four files with the following organization:
  * `Add` 
  * `Replace`
  * `Move`
  * The default file has no extra extension and contains the main class declaration

### Inventory\<T\>
* `Add(params T[] items)` now throws `ArgumentNullException` when the param `items` contains a null item.
* Validation methods now throw Exceptions when the params are invalid
  * `CanAdd(T item)` - When the param `item` is null
  * `CanAddAt(T item, int index)` - When the param `item` is null or the index is bigger than the inventory size or smaller than zero
  * `CanReplace(T item, int index)` - When the param `item` is null or the index is bigger than the inventory size or smaller than zero
  * `CanMove(int origin, int target)` - When origin and target indexes are bigger than the inventory size or smaller than zero
* The Action methods in now throws `InvalidOperationException` when the params are valid but the it couldn't add because of state validation.
  * `Add(T item)`- When the container is full
  * `Add(T[] items)` - When the container is full or there is no available slots to add the items
  * `AddAt(T item, int index)` - When the selected slot rejects the item
  * `Move(int origin, int target)` - When origin and target slots are both empty
* Some methods are now Obsolete and are going to be removed in the future
  * `CanAdd(T item)` -> Use `CanAdd(params T[] items)` instead
  * `Add(T item)` -> Use `Add(params T[] items)` instead

#### InventorySlot\<T\>
* `Add(T item)` now throws `InvalidOperationException` when the param `item` is valid but the slot is full
* `Replace(T item)` now throws `ArgumentNullException` when the param `item` is null

### StackInventory\<T\>
* Validation methods now have extra validations
  * `CanAdd(T item)` - Checks if the Inventory is full or if there is no available slot to add the item
  * `CanAdd(T[] items)` - Check if it is possible to add all the items in the array to the inventory
  * `CanAddAt(T[] items, int index)` - Checks if the param `items` is empty
* The Action methods now throws `InvalidOperationException` when the params are valid but the it couldn't add because of state validation.
  * `Add(T item)` - When the container is full or there is no available slots to add the item
  * `Add(T[] items)` - When the container is full or there is no available slots to add the items
  * `AddAt(T item, int index)` - When the slot is full or the item is different from the slot's content
  * `AddAt(T[] items, int index)` - When the slot is full or the items are different from the slot's content
  * `Move(int origin, int target)` - When origin and target slots are both empty or have different size
* Obsolete methods
  * `CanAdd(T item)` -> Use `CanAdd(params T[] items)` instead
  * `Add(T item)` -> Use `Add(params T[] items)` instead

#### InventoryStackSlot\<T\>
* Changes in some methods
  * `Add(T item)` now throws `InvalidOperationException` when the param `item` is valid but the slot is full or the item is different from the slot's content.
  * `Add(T[] items)` now throws `InvalidOperationException` when the param `items` is valid but the slot is full or the items are different from the slot's content.
* Obsolete methods
  * `CanAdd(T item)` -> Use `CanAdd(T[] items)` instead
  * `Add(T item)` -> Use `Add(T[] items)` instead
  * `CanReplace(T item)` -> Use `CanReplace(T[] items)` instead
  * `Replace(T item)` -> Use `Replace(T[] items)` instead

### LazyStackInventory\<T\>
* The Action methods now throws `InvalidOperationException` when the params are valid but the it couldn't add because of state validation.
  * `Add(T item, int amount = 1)` - When the container is full or there is no available slots to add the item
  * `AddAt(T item, int index, int amount = 1)` - When the slot is full or the item is different from the slot's content
  * `Move(int origin, int target)` - When origin and target slots are both empty or have different size
* Some methods are now Obsolete and are going to be removed in the future
  * `CanAdd(T item)` -> Use `CanAdd(T item, int amount)` instead
  * `Add(T item)` -> Use `Add(T item, int amount)` instead.

#### LazyInventoryStackSlot\<T\>
* `Add(T item, int amount = 1)` now throws `InvalidOperationException` when the param `item` is valid but the slot is full or the item is different from the slot's content.

## What's Removed
* `AvailableAmount` property from `IInventoryStackSlot<T>` and `IInventoryLazyStackSlot<T>` (it belongs now to `IStackSlot<T>` and `ILazyStackSlot<T>`)
* Extra validations from `Inventory<T>.Replace` and `InventorySlot<T>.Add` usage when `Content` is null

## What's Fixed
* `LazyStackInventory` and `StackInventory` validation throwing `ArgumentOutOfRangeException` when the index was bigger than the inventory size or smaller than zero instead of throwing when the index was bigger than the inventory size - 1 or smaller than zero

## Known Issues
* **No support for structs or value types** 
* **The Current Architecture is not stable for the final version yet**
* **Event system will need an improvement on creation/dispatch**
  * The new Event API is being planned
* `ArgumentNullException`s when an Array is null are being repeated in multiple methods, it might be good to have a validation method or a custom attribute to validate the parameters
* Project size is increasing. The library is not "lightweight" anymore and might need to be separated into multiple packages in the future.
  * Inventory classes have too many methods
    * Multiple interfaces for different use cases ([#67](https://github.com/The-Chest/TheChest.Inventories/issues/67)) will be created
    * Some methods might be removed/moved to extension methods if they are not essential for the inventory's main features 
    * The Container classes are separated files in partial classes temporarily, they'll go back to a one file class when the refactor is done
  * Internal extension methods are increasing the complexity of the code and might need a refactor or be removed
  * `StackInventory<T>` class is too complex and needs some refactors 
* Interface unit tests will be removed soon and the implementation unit tests will be refactored to be more simple and easier to understand 
* `StackInventory<T>` and `LazyStackInventory<T>` Add methods doesnt throw `InvalidOperationException` when has no available space to add the items
    * it just returns the amount of items that couldn't be added, this will be changed in the future to throw an exception instead. 

## What's Next
* [#169](https://github.com/The-Chest/TheChest.Inventories/issues/169) | [#241](https://github.com/The-Chest/TheChest.Inventories/issues/241) | [#242](https://github.com/The-Chest/TheChest.Inventories/issues/242) - Try methods to avoid throwing exceptions in some cases
* [#250](https://github.com/The-Chest/TheChest.Inventories/issues/250) - Support for Struct and Value Types

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.15.0...v0.16.0

---
# v0.15.0

## What's Added
* New Constructors to Stack Slot Classes
  * `InventoryStackSlot<T>`
    * `InventoryStackSlot()` - Creates a new instance of `InventoryStackSlot<T>` with default values
    * `InventoryStackSlot(int maxStackAmount)` - Creates a new instance of `InventoryStackSlot<T>` with the specified `maxStackAmount` and default value of `T` as content
    * `InventoryStackSlot(T[] items)` - Creates a new instance of `InventoryStackSlot<T>` with the specified items
    * `InventoryStackSlot(T[] items, int maxStackAmount)` - Creates a new instance of `InventoryStackSlot<T>` with the specified items and `maxStackAmount`
  * `InventoryLazyStackSlot<T>`
    * `InventoryLazyStackSlot()` - Creates a new instance of `InventoryLazyStackSlot<T>` with default values
    * `InventoryLazyStackSlot(T content, int amount = 1, int maxStackAmount = 1)` - Creates a new instance of `InventoryLazyStackSlot<T>` with the specified content, amount, and maxStackAmount
* New Constructors to Inventory Classes
  * `Inventory<T>`
    * `Inventory()` - Creates a new instance of `Inventory<T>` with default values
    * `Inventory(int size)` - Creates a new instance of `Inventory<T>` with the specified size
    * `Inventory(T[] items)` - Creates a new instance of `Inventory<T>` with the specified items
    * `Inventory(T[] items, int size)` - Creates a new instance of `Inventory<T>` with the specified items and size
  * `StackInventory<T>`
    * `StackInventory()` - Creates a new instance of `StackInventory<T>` with default values
    * `StackInventory(int size, int maxStackAmount)` - Creates a new instance of `StackInventory<T>` with the specified size and maxStackAmount
    * `StackInventory(T[] items, int maxStackAmount)` - Creates a new instance of `StackInventory<T>` with items inside, specified items and maxStackAmount
  * `LazyStackInventory<T>`
    * `LazyStackInventory()` - Creates a new instance of `LazyStackInventory<T>` with default values
    * `LazyStackInventory(int size, int maxStackAmount)` - Creates a new instance of `LazyStackInventory<T>` with the specified size and maxStackAmount
    * `LazyStackInventory((T item, int amount)[] items, int maxStackAmount)` - Creates a new instance of `LazyStackInventory<T>` with items inside, specified items and maxStackAmount

## What's Changed
* Project is now using `TheChest.Core v0.17.4`

## What's Removed
* Example project from the repository.

## Known Issues
* The Current Architecture is not stable for the final version yet
* No support for structs or value types 
* `StackInventory<T>` class is too complex and needs some refactors 
* Inventory classes have too many methods
  * Multiple interfaces for different use cases ([#67](https://github.com/The-Chest/TheChest.Inventories/issues/67)) will be created
  * Some methods might be removed/moved to extension methods if they are not essential for the inventory's main features 
* Event system will need an improvement on creation/dispatch
  * The new Event API is being planned
* `ArgumentNullException`s when an Array is null are being repeated in multiple methods, it might be good to have a validation method or a custom attribute to validate the parameters

## What's Next
* [#163](https://github.com/The-Chest/TheChest.Inventories/issues/163) | [#164](https://github.com/The-Chest/TheChest.Inventories/issues/164) | [#153](https://github.com/The-Chest/TheChest.Inventories/issues/153) | - Changes in methods on inventories to throw InvalidOperationException
* [#169](https://github.com/The-Chest/TheChest.Inventories/issues/169) | [#241](https://github.com/The-Chest/TheChest.Inventories/issues/241) | [#242](https://github.com/The-Chest/TheChest.Inventories/issues/242) - Try methods to avoid throwing exceptions in some cases

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.14.0...v0.15.0

---
# v0.14.0

## What's added
* Validation methods to Inventories
  * `Inventory<T>` 
    * Can Add 
      * `CanAdd(T item)` - Checks if an item can be added
      * `CanAdd(T[] items)` - Checks if multiple items can be added
      * `CanAddAt(T item, int index)` - Checks if an item can be added to a specific index
    * Can Replace
      * `CanReplace(T item, int index)` - Checks if an item can replace the item in a specific index
    * Can Move
      * `CanMove(int origin, int target)` - Checks if an item can be moved from an index to another
  * `StackInventory<T>` 
    * Can Add 
      * `CanAdd(T item)` - Checks if an item can be added
      * `CanAdd(T[] items)` - Checks if multiple items can be added
      * `CanAddAt(T item, int index)` - Checks if an item can be added to a specific index
      * `CanAddAt(T[] items, int index)` - Checks if multiple items can be added to a specific index
    * Can Replace
      * `CanReplace(T[] items, int index)` - Checks if multiple items can replace the items in a specific index
    * Can Move
      * `CanMove(int origin, int target)` - Checks if all items can be moved from an index to another
  * `LazyStackInventory<T>` 
    * Can Add 
      * `CanAdd(T item, int amount = 1)` - Checks if an amount of item can be added
      * `CanAddAt(T item, int index, int amount = 1)` - Checks if an amount of item can be added to a specific index
    * Can Replace
      * `CanReplace(T item, int index, int amount)` - Checks if an amount of item can replace the items in a specific index
    * Can Move
      * `CanMove(int origin, int target)` - Checks if all items can be moved from an index to another
* Property `AvailableAmount` to `IInventoryStackSlot<T>` and `ILazyInventoryStackSlot`
  * On `InventoryStackSlot<T>` it returns the available space in the slot according to its `MaxStackAmount` and current `Amount`
* Internal extension methods for `IInventoryStackSlot<T>` and `ILazyInventoryStackSlot` to `GetAddOrderIndexes` 
  * `GetAddOrderIndexes(T item)` - Returns the indexes of the slots in the order that they should be added to according to the stacking behavior of the slot array.
  * It is used in the `Add` methods of the Inventories

## What's changed
* `ILazyStackInventory` Add and Can Add Behavior
  * `Add(T item)` now just calls `Add(T item, int amount)` with the amount of 1
  * `Add(T item, int amount)` now tries to add only the amount of items that can be added to the slot instead of adding the whole amount or nothing
  * `AddAt(T item, int index, int amount)` now doesn't add items if the `amount` is bigger than the slot's `MaxStackAmount`

## What's fixed
* Added more checks to `InventoryStackSlot<T>.CanAdd(T[] items)` 
  * if the param `items` + current amount in the slot is bigger than the slot's `MaxStackAmount`

## What's removed
* `Inventory<T>[int index]` and `StackInventory<T>[int index]` are no longer available
  * Property overrides of `IsFull` and `IsEmpty` on `InventoryLazyStackSlot`  

## Known issues
* The Current Architecture is not stable for the final version yet
* [#110](https://github.com/The-Chest/TheChest.Inventories/issues/110) - Interface unit tests are in the same class as implementation unit tests
* Unit tests are getting too complex and need a refactor 
* `StackInventory<T>` class is too complex and needs some refactors 
* Inventory classes have too many methods
  * Multiple interfaces for different use cases ([#67](https://github.com/The-Chest/TheChest.Inventories/issues/67)) will be created
  * Some methods might be removed/moved to extension methods if they are not essential for the inventory's main features 
* Event system will need an improvement on creation/dispatch
  * The new Event API is being planned

## What's next
* [#113](https://github.com/The-Chest/TheChest.Inventories/issues/113) - Remove example project
* [#147](https://github.com/The-Chest/TheChest.Inventories/issues/147) - Improve Repository's docs 
* [#174](https://github.com/The-Chest/TheChest.Inventories/issues/174) - Update to use `TheChest.Core v0.15.2`

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.13.0...v0.14.0

---
# v0.13.0

## What's Changed
* Project is now using `TheChest.Core v0.14.0`
* Improvements in library's nuget packing

## Known issues
* [#110](https://github.com/The-Chest/TheChest.Inventories/issues/110) - Interface unit tests are in the same class as implementation unit tests
* Unit tests are getting complex and need a refactor
* `Index` in Inventory/Container properties might be removed
* `StackInventory<T>.Move` method is too complex and needs a refactor
* Event system will need an improvement on creation/dispatch
  * The new Event API is being planned

## What's next
* [#129](https://github.com/The-Chest/TheChest.Inventories/issues/129) - Add `CanAdd`, `CanReplace` and `CanMove` methods on Containers
* [#153](https://github.com/The-Chest/TheChest.Inventories/issues/153) - Change Move methods to throw exceptions for state validation 
* [#163](https://github.com/The-Chest/TheChest.Inventories/issues/163) - Change Add methods to throw exceptions for state validation 
* [#164](https://github.com/The-Chest/TheChest.Inventories/issues/164) - Change Replace methods to throw exceptions for state validation 

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.12.4...v0.13.0

---
# v0.12.4

## What's Fixed
* `LazyStackInventory.Add` methods now have fallback feature to add items to empty slots when no slots with the same item are found

## Known issues
* [#110](https://github.com/The-Chest/TheChest.Inventories/issues/110) - Interface unit tests are in the same class as implementation unit tests
* [#129](https://github.com/The-Chest/TheChest.Inventories/issues/129) - No Add/Replace/Move validations on Containers
* [#153](https://github.com/The-Chest/TheChest.Inventories/issues/153) - Move methods are not throwing exceptions for state validation 
* Unit tests are getting complex and need a refactor
* `Index` in Inventory/Container properties might be removed
* `StackInventory<T>.Move` method is too complex and needs a refactor
* Event system will need an improvement on creation/dispatch
  * The new Event API is being planned

## What's next
* [#136](https://github.com/The-Chest/TheChest.Inventories/issues/136) - Improve library's packing
* [#141](https://github.com/The-Chest/TheChest.Inventories/issues/141) - Update to use `TheChest.Core v0.14.0`

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.12.3...v0.12.4

# v0.12.3

## What's Fixed
* `StackInventory.Replace` and `LazyStackInventory.Replace` now throws 
  * `InvalidOperationException` when trying to replace items with a bigger amount than the slot's `MaxStackAmount`

## Known issues
* [#110](https://github.com/The-Chest/TheChest.Inventories/issues/110) - Interface unit tests are in the same class as implementation unit tests
* [#129](https://github.com/The-Chest/TheChest.Inventories/issues/129) - No Add/Replace/Move validations on Containers
* [#153](https://github.com/The-Chest/TheChest.Inventories/issues/153) - Move methods are not throwing exceptions for state validation 
* Unit tests are getting complex and need a refactor
* `Index` in Inventory/Container properties might be removed
* `StackInventory<T>.Move` method is too complex and needs a refactor
* Event system will need an improvement on creation/dispatch
  * The new Event API is being planned

## What's next
* [#136](https://github.com/The-Chest/TheChest.Inventories/issues/136) - Improve library's packing
* [#141](https://github.com/The-Chest/TheChest.Inventories/issues/141) - Update to use `TheChest.Core v0.14.0`

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.12.2...v0.12.3

---
# v0.12.2

## What's Fixed
* `StackInventory.Move` 
  * Improvements
    * Now it doesn't try to move items when the source and destination index are the same
    * The amount of items from the source slot needs to be equal to the slot target amount and vice versa
  * Unit tests fixed to use the correct parameters

## Known issues
* [#110](https://github.com/The-Chest/TheChest.Inventories/issues/110) - Interface unit tests are in the same class as implementation unit tests
* [#129](https://github.com/The-Chest/TheChest.Inventories/issues/129) - No Add/Replace/Move validations on Containers
* Unit tests are getting complex and need a refactor
* Index in Inventory/Container properties might be removed or become obsolete
* `StackInventory<T>.Move` method is too complex and needs a refactor
* Event system will need an improvement on creation/dispatch
  * The new Event API is being planned

## What's next
* [#136](https://github.com/The-Chest/TheChest.Inventories/issues/136) - Improve library's packing
* [#141](https://github.com/The-Chest/TheChest.Inventories/issues/141) - Update to use `TheChest.Core v0.14.0`

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.12.1...v0.12.2

---
# v0.12.1

## What's Fixed
* `StackInventory.Replace(T[] items, int index)` now throws 
  * `ArgumentNullException` when `items` is null
  * `ArgumentException` when `items` length is zero
  * `ArgumentOutOfRangeException` when `index` is bigger than the Inventory size or smaller than zero

## Known issues
* [#110](https://github.com/The-Chest/TheChest.Inventories/issues/110) - Interface unit tests are in the same class as implementation unit tests
* [#129](https://github.com/The-Chest/TheChest.Inventories/issues/129) - No Add/Replace/Move validations
* Index in Inventory/Container properties might be removed or become obsolete
* Event system may need an improvement on creation/dispatch
  * No changes to the Event API is being planned yet

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.12.0...v0.12.1

---
# v0.12.0

## What's Changed
* Project now using `TheChest.Core v0.12.1`
* `InventoryLazyStackSlot` now implements `ILazyStackSlot`
* `LazyStackInventory` now implements `ILazyStackContainer`

## Known issues
* [#110](https://github.com/The-Chest/TheChest.Inventories/issues/110) - Interface unit tests are in the same class as implementation unit tests
* [#129](https://github.com/The-Chest/TheChest.Inventories/issues/129) - No Add/Replace/Move validations
* Index in Inventory properties might be removed or become obsolete
* Event system may need an improvement on creation/dispatch
  * No changes to the Event API is being planned

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.11.1...v0.12.0

---
# v0.11.1

## What's Changed
* `AddAt` methods are now `virtual`
  * `Inventory`
  * `StackInventory`
  * `LazyStackInventory`

## Known issues
* [#110](https://github.com/The-Chest/TheChest.Inventories/issues/110) - Interface unit tests are in the same class as implementation unit tests
* [#129](https://github.com/The-Chest/TheChest.Inventories/issues/129) - No Add/Replace/Move validations
* Index in Inventory properties might be removed or become obsolete
* Event system may need an improvement on creation/dispatch
  * No changes to the Event API is being planned

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.11.0...v0.11.1

---
# v0.11.0

## What's Added
* Replace method to every Inventory Type class
   * `Inventory` : `Replace(T item, int index): T?` 
     * Throws `ArgumentNullException` when the param `item` is null
     * Throws `ArgumentOutOfRangeException` when the param `index` is invalid
     * Replaces an item in a specific slot
     * Dispatch `OnReplace` event if successful
  * `StackInventory` : `Replace(T[] items, int index): T[]` 
     * Does nothing the param `items` is empty
     * Throws `ArgumentOutOfRangeException` when the param `index` is invalid
     * Replaces one or more items in a specific slot
     * Dispatch `OnReplace` event if successful
  * `LazyStackInventory` : `Replace(T item, int index, int amount): T[]` 
     * Throws `ArgumentNullException` when the param `item` is null
     * Throws `ArgumentOutOfRangeException` when the param `index` is invalid
     * Throws `ArgumentOutOfRangeException` when the param `amount` is invalid
     * Replaces one or more items in a specific slot
     * Dispatch `OnReplace` event if successful

## What's Removed
* Obsolete method `AddAt` with "replace" param from every Slot type class

## Known issues
* [#37](https://github.com/The-Chest/TheChest.Inventories/issues/37) - `InventoryLazyStackSlot.Replace` needs to receive an array of item instead of an item and the amount number
* [#110](https://github.com/The-Chest/TheChest.Inventories/issues/110) - Interface unit tests are in the same class as implementation unit tests
* [#129](https://github.com/The-Chest/TheChest.Inventories/issues/129) - No Add/Replace/Move validations
* Index in Inventory properties might be removed or become obsolete
* Event system may need an improvement on creation/dispatch
  * No changes to the Event API is being planned

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.10.1...v0.11.0

---
# v0.10.0

## What's Added
* New `protected` methods to get from the `content` field while decreasing the field `amount` value.
  * `GetItem<T>()`
  * `GetItems<T[]>()`
* The protected methods `AddItem` and `AddItems` now increases the value of the field `amount`

## What's Changed
* The project is now using `TheChest.Core v0.10.0` so it uses its new resources like
  * `StackAmount` is now `Amount`
  * `MaxStackAmount` is now `MaxAmount`
  * `protected` fields added for the properties `Amount` and `MaxAmount`
  * More info on : https://github.com/The-Chest/TheChest.Core/releases/tag/v0.10.0

## Known issues
* [#38](https://github.com/The-Chest/TheChest.Inventories/issues/38) - Inventories doesn't have `Replace` methods
* [#37](https://github.com/The-Chest/TheChest.Inventories/issues/37) - `InventoryLazyStackSlot.Replace` needs to receive an array of item instead of an item and the amount number
* [#110](https://github.com/The-Chest/TheChest.Inventories/issues/110) - Interface unit tests are in the same class as implementation unit tests
* Index in Inventory properties might be removed or become obsolete
* The project technical debt is increasing... (#87, #88)
* `InventoryStackSlot` might have a BBC (big breaking changes) in the future (not a issue, more of a disclaimer)

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.9.0...v0.10.0

---
# v0.9.0

## What's Added
* `ISlotsExtensions` to get the protected field `content` using 
  * `GetContent<T>()` - if it is stored as T
  * `GetContents<T>()` - if it is stored as an array of T
* `IInventoryExtensions` to get the protected field `content` using 
  * `GetSlots<T>()` - for each Inventory Type

## What's Changed
* The project is now using `TheChest.Core`[v0.9.1](https://github.com/The-Chest/TheChest.Core/releases/tag/v0.9.1)

## What's Fixed
* Fixes in summary docs when had `<inheritdocs />` but with a different return description

## What's Removed
* Property `Content` override removed from
  * `InventorySlot<T>`
  * `InventoryStackSlot<T>`
  * `InventoryLazyStackSlot<T>`
* Property `Slots` removed from 
  * `Inventory`
  * `StackInventory`
  * `LazyStackInventory`

## Known issues
* [#38](https://github.com/The-Chest/TheChest.Inventories/issues/38) - Inventories doesn't have `Replace` methods
* [#37](https://github.com/The-Chest/TheChest.Inventories/issues/37) - `InventoryLazyStackSlot.Replace` needs to receive an array of item instead of an item and the amount number
* [#110](https://github.com/The-Chest/TheChest.Inventories/issues/110) - Interface unit tests are in the same class as implementation unit tests
* Index in Inventory properties might be removed or become obsolete
* The project technical debt is increasing... ([#87](https://github.com/The-Chest/TheChest.Inventories/issues/87), [#88](https://github.com/The-Chest/TheChest.Inventories/issues/88))

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.8.1...v0.9.0

---
# v0.8.1

## What's Fixed
* Remove `IInventoryStackSlot` methods using ref parameters 
  * `Add(ref T item);`
  * `Add(ref T[] items);`
  * `Replace(ref T[] items);`
  * `Replace(ref T item);`
* Fixes `StackInventoryAddEventArgs` and `StackInventoryGetEventArgs` constructor instantiation

## Known issues
* [#38](https://github.com/The-Chest/TheChest.Inventories/issues/38) - Inventories doesn't have `Replace` methods
* [#37](https://github.com/The-Chest/TheChest.Inventories/issues/37) - `InventoryLazyStackSlot.Replace` needs to receive an array of item instead of an item and the amount number
* Index in Inventory properties might be removed or become obsolete

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.8.0...v0.8.1

---
# v0.8.0

## What's Changed
* The project framework target is now `.net standard 2.1` meaning that it increased its compatibility over .net versions at the cost of not being compatible with any other version of `TheChest.Core` over `v0.8.0`
* `T` is not nullable on the interface's contract 

## Known issues
* [#42](https://github.com/The-Chest/TheChest.Inventories/issues/42) - `StackInventory.Add(T[] items)` does not support adding distinct items
* [#38](https://github.com/The-Chest/TheChest.Inventories/issues/38) - Inventories doesn't have `Replace` methods
* [#37](https://github.com/The-Chest/TheChest.Inventories/issues/37) - `InventoryLazyStackSlot.Replace` needs to receive an array of item instead of an item and the amount number
* Index in Inventory properties might be removed or become obsolete

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.7.1...v0.8.0

---
# v0.7.1

## What's Added
* Now the project has summary docs when used as a NuGet package

## What's Changed
* `AddAt` Methods using the `replace` parameter are now `Obsolete` and requires the `replace` parameter value to be set, otherwise it'll use the newer version that doesn't have the replace feature. Methods affected:
  * `IInventory<T>.AddAt(T item, int index, bool replace)`
  * `IStackInventory<T>.AddAt(T item, int index, bool replace)`
  * `IStackInventory<T>.AddAt(T[] items, int index, bool replace)`
  * It also applies to each implementation of its interfaces

## What's fixed
* `IStackInventory<T>.AddAt(T[] items, int index)` does not throw `ArgumentException` when items are empty 

## Known issues
* [#42](https://github.com/The-Chest/TheChest.Inventories/issues/42) - `StackInventory.Add(T[] items)` does not support adding distinct items
* [#38](https://github.com/The-Chest/TheChest.Inventories/issues/38) - Inventories doesn't have `Replace` methods
* [#37](https://github.com/The-Chest/TheChest.Inventories/issues/37) - `InventoryLazyStackSlot.Replace` needs to receive an array of item instead of an item and the amount number

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.7.0...v0.7.1

---
# v0.7.0

## What's Added
* Events published in the classes `Inventory<T>`, `StackInventory<T>` and `LazyStackInventory<T>`:
  * `OnGet` : When an item or items are returned from an index
  * `OnAdd` : When an item or items are added to an index
  * `OnReplace` : When an item or items is moved from an index to other

## What's Changed
* Documentation improvements
  * Now the folder are organized in
    * `Inventory<T>`, `StackInventory<T>` and `LazyStackInventory<T>`
      * `class_diagram.md` - The class diagrams of the class type
      * `event.md` - The events that the class type fires
      * `extending.md` - Examples how to extend the built-in class
      * `implementing` - Examples how to implement the interface type
  * Readme.md how have reference for the new docs added
* `LazyStackInventory.AddAtAddAt(T item, int index, int amount, bool replace)` is now Obsolete 
* `InventoryStackSlot` methods with ref now have Obsolete in it and a version without ref
  * `Add(ref T item)`
  * `Add(ref T[] items)`
  * `Replace(ref T[] items)`
  * `Replace(ref T item)`

## What's Fixed
* Flaky Tests in `StackInventoryTests.AddItem`
* Flaky Tests in `InventoryTests.AddItems`

## Known issues
* [#89](https://github.com/The-Chest/TheChest.Inventories/issues/89) - `AddAt` method does not fire `OnReplace` event
* [#42](https://github.com/The-Chest/TheChest.Inventories/issues/42) - `StackInventory.Add(T[] items)` does not support adding distinct items
* [#38](https://github.com/The-Chest/TheChest.Inventories/issues/38) - Inventories doesn't have `Replace` methods
* [#37](https://github.com/The-Chest/TheChest.Inventories/issues/37) - `InventoryLazyStackSlot.Replace` needs to receive an array of item instead of an item and the amount number
* [#74](https://github.com/The-Chest/TheChest.Inventories/issues/74) - `StackInventory<T>.AddAt(T[] items)` throws `ArgumentException` instead of returning an empty array

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.6.0...v0.7.0

---
# v0.6.0

## What's Changed
* The project is now using `TheChest.Core` [v0.7.0](https://www.nuget.org/packages/TheChest.Core/0.7.0) dependency
* Now, `Inventory<T>.Slots` is a `ReadOnlyArray`, avoid using indexing on it, use `this[int index]` 
* Now, `StackSlots<T>.Content` is a `ReadOnlyArray`, avoid using indexing on it, use `this[int index]`  

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.5.0...v0.6.0

---
# v0.5.0

## What's Changed
* The `Contains` method now comes from `TheChest.Core`
* The project is now using the version [0.5.0](https://github.com/The-Chest/TheChest.Core/releases/tag/v0.5.0) from `TheChest.Core`

## What's Removed
* `Contains` method removed from
  * `InventoryLazyStackSlot<T>`
  * `InventorySlot<T>`
  * `InventoryStackSlot<T>` 

## What's Fixed
* Flaky test in `InventoryLazyStackSlot.Add` fixed

## Known Issues
* [#42](https://github.com/The-Chest/TheChest.Inventories/issues/42) - `StackInventory.Add(T[] items)` does not support adding distinct items
* [#62](https://github.com/The-Chest/TheChest.Inventories/issues/62) - Flaky test in `InventoryTests.Add`
* The project does not support the version [0.6.0](https://github.com/The-Chest/TheChest.Core/releases/tag/v0.6.0) of `TheChest.Core`
* The project does not have a support chart

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.4.5...v0.5.0

---
# v0.4.5

## What's Changed
* `Inventory<T>` methods using the parameter `index` now throws `ArgumentOutOfRangeException` instead of `IndexOutOfRangeException`
  * `AddAt(T item, int index, bool replace = true)`
  * `Get(int index)` 
* `StackInventory<T>` methods using the parameter `index` now throws `ArgumentOutOfRangeException` instead of `IndexOutOfRangeException`
  * `AddAt(T item, int index, bool replace = true)`
  * `AddAt(T[] items, int index, bool replace = true)`
  * `GetAll(int index)`
  * `Get(int index)`
  * `Get(int index, int amount)`

## Known Issues
* [#42](https://github.com/The-Chest/TheChest.Inventories/issues/42) - `StackInventory.Add(T[] items)` does not support adding distinct items
* [#52](https://github.com/The-Chest/TheChest.Inventories/issues/52) - Flaky test in `InventoryLazyStackSlot.Add`
* `LazyStackInventory` and `InventoryLazyStackSlot` is using Stack Behavior (Will be fixed in the Core project first: [#58](https://github.com/The-Chest/TheChest.Core/issues/58))

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.4.4...v0.4.5

---
# v0.4.4

## What's Changed
* `Inventory.Add(T item)` now checks if the param `item` is null
* `Inventory.AddAt(T item, int index, bool replace = true)` now checks if the param `item` is null
* `Inventory.Add(params T[] items)` now adds only not null items to its slots

## Known Issues
* [#42](https://github.com/The-Chest/TheChest.Inventories/issues/42) - `StackInventory.Add(T[] items)` does not support adding distinct items
* [#52](https://github.com/The-Chest/TheChest.Inventories/issues/52) - Flaky test in `InventoryLazyStackSlot.Add`
* `LazyStackInventory` and `InventoryLazyStackSlot` is using Stack Behavior (Will be fixed in the Core project first: [#58](https://github.com/The-Chest/TheChest.Core/issues/58))

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.4.3...v0.4.4

---
# v0.4.3

## What's Changed
* The methods `Get(T item)` , `Get(T item, int amount)`, `GetAll(T item)` and `GetCount(T item)`  from the class `Inventory<T>` now throws `ArgumentNullException` when the parameter item is null

## Known Issues
* [#42](https://github.com/The-Chest/TheChest.Inventories/issues/42) - `StackInventory.Add(T[] items)` does not support adding distinct items
* [#52](https://github.com/The-Chest/TheChest.Inventories/issues/52) - Flaky test in `InventoryLazyStackSlot.Add`
* [#54](https://github.com/The-Chest/TheChest.Inventories/issues/54) - No validation to `item` param in `Inventory.Add` methods
* `LazyStackInventory` and `InventoryLazyStackSlot` is using Stack Behavior (Will be fixed in the Core project first: [#58](https://github.com/The-Chest/TheChest.Core/issues/58))

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.4.2...v0.4.3

---
# v0.4.2

## What's Changed
* `ArgumentException` removed from `Inventory.Add(params T[] items)`
* `ArgumentException` removed from `StackInventory.Add(params T[] items)`

## Known Issues
* [#11](https://github.com/The-Chest/TheChest.Inventories/issues/11) - No validation to item param in `Inventory.Get` methods
* [#42](https://github.com/The-Chest/TheChest.Inventories/issues/42) - `StackInventory.Add(T[] items)` does not support adding distinct items
* [#52](https://github.com/The-Chest/TheChest.Inventories/issues/52) - Flaky test in `InventoryLazyStackSlot.Add`
* `LazyStackInventory` and `InventoryLazyStackSlot` is using Stack Behavior (Will be fixed in the Core project first: [#58](https://github.com/The-Chest/TheChest.Core/issues/58))

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.4.1...v0.4.2

---
# v0.4.1

## What's Changed
* `StackInventory.Add` now prioritizes adding to slots that already contains the same item type as the item to be added

## What's Fixed
* `StackInventory.Replace` now returns an Empty array instead of null

## Known Issues
* [#10](https://github.com/The-Chest/TheChest.Inventories/issues/10) - `InventorySlot.Add(T[] items)` throwing `ArgumentException` when items param is empty
* [#11](https://github.com/The-Chest/TheChest.Inventories/issues/11) - No validation to item param in `Inventory.Get` methods
* [#42](https://github.com/The-Chest/TheChest.Inventories/issues/42) - `StackInventory.Add(T[] items)` does not support adding distinct items
* [#52](https://github.com/The-Chest/TheChest.Inventories/issues/52) - Flaky test in `InventoryLazyStackSlot.Add`
* `LazyStackInventory` and `InventoryLazyStackSlot` is using Stack Behavior (Will be fixed in the Core project first: [#58](https://github.com/The-Chest/TheChest.Core/issues/58))

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.4.0...v0.4.1

---
# v0.4.0

## What's Added
* Abstract classes
  * `LazyStackInventory<T>` - Generic Inventory with `ILazyStackInventory<T>` implementation
  * `InventoryLazyStackSlot<T>` - Generic Slot Inventory with `IInventoryLazyStackSlot<T>` implementation
* Interfaces 
  * `InventoryLazyStackSlot<T>` - Interface with methods for a basic Inventory Stackable Slot with only one copy of the item
  * `ILazyStackInventory<T>` - Interface with methods for interaction with a Stack Container

## Known Issues
* [#10](https://github.com/The-Chest/TheChest.Inventories/issues/10) - `InventorySlot.Add(T[] items)` throwing `ArgumentException` when items param is empty
* [#11](https://github.com/The-Chest/TheChest.Inventories/issues/11) - No validation to item param in `Inventory.Get` methods
* [#12](https://github.com/The-Chest/TheChest.Inventories/issues/12) - `StackInventory.Replace` is returning default when slot is empty 
* [#28](https://github.com/The-Chest/TheChest.Inventories/issues/28) - `StackInventory.Add` is adding item to the first available/empty slot instead of searching for slots with items to stack
* Lazy Stack Inventory and InventoryLazyStackSlot is using Stack Behavior

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.3.0...v0.4.0

---
# v0.3.0

## What's Added
* Basic documentation to the project 

## What's Changed
* `Base` name removed from Base classes
* Base classes are not abstract anymore
* `TheChest.Core.Inventory` namespaces are now `TheChest.Inventory`

## What's Removed
* `TheChest.Core` code from the solution

## Known Issue
* [#10](https://github.com/The-Chest/TheChest.Inventories/issues/10) - `InventorySlot.Add(T[] items)` throwing `ArgumentException` when items param is empty
* [#11](https://github.com/The-Chest/TheChest.Inventories/issues/11) - No validation to item param in `Inventory.Get` methods
* [#12](https://github.com/The-Chest/TheChest.Inventories/issues/12) - `StackInventory.Replace` is returning default when slot is empty 
* [#28](https://github.com/The-Chest/TheChest.Inventories/issues/28) - `StackInventory.Add` is adding item to the first available/empty slot instead of searching for slots with items to stack

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.2.0...v0.3.0

---
# v0.2.0

## What's Added
* Summary documentation to Inventories and Slots
* Unit test project
 
## What's Changed
* `Slot<T>` is now called `InventorySlot<T>`
* `InventorySlots` methods are now virtual

## Known Issues
* `StackInventorySlot<T>` has no methods 
* `IStackInventory<T>` interface has no implementation and all its methods are not guaranteed to have the correct contract

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/compare/v0.1.0...v0.2.0

---
# v0.1.0

## What's Added
* Base project architecture migrated from [TheChest.Core](https://github.com/The-Chest/TheChest.Core)
  * Base classes
    * `BaseInventory<T>` - Generic Inventory with `IInventory<T>` implementation
    * `BaseStackInventory<T>` - Generic Inventory with `IStackInventory<T>` implementation
    * `BaseInventorySlot<T>` - Generic Slot Inventory with `IInventorySlot<T>` implementation
    * `BaseInventoryStackSlot<T>` - Generic Slot Inventory with `IStackInventorySlot<T>` implementation
  * Interfaces 
    * `IInteractiveContainer<T>` - Interface with methods for interaction with the Container
    * `IInventory<T>` - Interface with methods for interaction with the Inventory with `IInventorySlot<T>` slots
    * `IStackInventory<T>` - Interface with methods for interaction with the Inventory using `IInventoryStackSlot<T>` slots
    * `IInventorySlot<T>` - Interface with methods for a basic Inventory Slot
    * `IInventoryStackSlot<T>` - Interface with methods for a basic Inventory Stackable Slot 

## Known Issues
* No documentation yet
* InventorySlots interfaces and abstract classes are in the wrong namespaces/folder
* No unit tests yet

**Full Changelog**: https://github.com/The-Chest/TheChest.Inventories/commits/v0.1.0
