using System;
using System.Collections.Generic;

namespace WarehouseInventory
{
    // Generic repository for items that implement IInventoryItem
    public class InventoryRepository<T> where T : IInventoryItem
    {
        private readonly Dictionary<int, T> _items = new();

        // Add item; throws DuplicateItemException if id already exists
        public void AddItem(T item)
        {
            if (_items.ContainsKey(item.Id))
                throw new DuplicateItemException($"Item with ID {item.Id} already exists.");

            _items.Add(item.Id, item);
        }

        // Get item by id; throws ItemNotFoundException if missing
        public T GetItemById(int id)
        {
            if (!_items.TryGetValue(id, out var item))
                throw new ItemNotFoundException($"Item with ID {id} not found.");

            return item;
        }

        // Remove item; throws ItemNotFoundException if missing
        public void RemoveItem(int id)
        {
            if (!_items.Remove(id))
                throw new ItemNotFoundException($"Item with ID {id} not found. Cannot remove.");
        }

        // Return all items as a list
        public List<T> GetAllItems()
        {
            return new List<T>(_items.Values);
        }

        // Update quantity; throws ItemNotFoundException or InvalidQuantityException
        public void UpdateQuantity(int id, int newQuantity)
        {
            if (newQuantity < 0)
                throw new InvalidQuantityException($"Quantity cannot be negative: {newQuantity}.");

            if (!_items.TryGetValue(id, out var item))
                throw new ItemNotFoundException($"Item with ID {id} not found. Cannot update quantity.");

            item.Quantity = newQuantity;
        }
    }
}
