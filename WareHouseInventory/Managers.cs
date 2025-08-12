using System;

namespace WarehouseInventory
{
    public class WareHouseManager
    {
        private readonly InventoryRepository<ElectronicItem> _electronics = new();
        private readonly InventoryRepository<GroceryItem> _groceries = new();

        // Seed 2–3 items of each type
        public void SeedData()
        {
            try
            {
                _electronics.AddItem(new ElectronicItem(1, "Laptop", 10, "BrandA", 24));
                _electronics.AddItem(new ElectronicItem(2, "Smartphone", 25, "BrandB", 12));
                _electronics.AddItem(new ElectronicItem(3, "Headphones", 30, "BrandC", 6));
            }
            catch (DuplicateItemException ex)
            {
                // shouldn't occur during seed, but handle gracefully
                Console.WriteLine($"Seed error (electronics): {ex.Message}");
            }

            try
            {
                _groceries.AddItem(new GroceryItem(101, "Milk", 50, DateTime.Now.AddDays(7)));
                _groceries.AddItem(new GroceryItem(102, "Bread", 30, DateTime.Now.AddDays(3)));
                _groceries.AddItem(new GroceryItem(103, "Eggs", 200, DateTime.Now.AddDays(14)));
            }
            catch (DuplicateItemException ex)
            {
                Console.WriteLine($"Seed error (groceries): {ex.Message}");
            }
        }

        // Generic printer for any repository
        public void PrintAllItems<T>(InventoryRepository<T> repo) where T : IInventoryItem
        {
            var items = repo.GetAllItems();
            if (items.Count == 0)
            {
                Console.WriteLine("No items found.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"--- Listing items ({typeof(T).Name}) ---");
            foreach (var item in items)
            {
                Console.WriteLine(item.ToString());
            }
            Console.WriteLine();
        }

        // Generic increase stock method (quantity to add may be negative; repository will guard)
        public void IncreaseStock<T>(InventoryRepository<T> repo, int id, int quantityToAdd) where T : IInventoryItem
        {
            try
            {
                var item = repo.GetItemById(id);
                int newQuantity = item.Quantity + quantityToAdd;
                repo.UpdateQuantity(id, newQuantity);
                Console.WriteLine($"Stock updated for ID {id}: new quantity = {newQuantity}");
            }
            catch (ItemNotFoundException ex)
            {
                Console.WriteLine($"IncreaseStock error: {ex.Message}");
            }
            catch (InvalidQuantityException ex)
            {
                Console.WriteLine($"IncreaseStock error: {ex.Message}");
            }
        }

        // Generic remove item by Id
        public void RemoveItemById<T>(InventoryRepository<T> repo, int id) where T : IInventoryItem
        {
            try
            {
                repo.RemoveItem(id);
                Console.WriteLine($"Item with ID {id} removed successfully.");
            }
            catch (ItemNotFoundException ex)
            {
                Console.WriteLine($"RemoveItem error: {ex.Message}");
            }
        }

        // Generic add wrapper (handles DuplicateItemException)
        public void AddItem<T>(InventoryRepository<T> repo, T item) where T : IInventoryItem
        {
            try
            {
                repo.AddItem(item);
                Console.WriteLine($"Added item ID {item.Id}: {item.Name}");
            }
            catch (DuplicateItemException ex)
            {
                Console.WriteLine($"AddItem error: {ex.Message}");
            }
        }

        // Convenience wrappers for printing both internal repos
        public void PrintAllGroceries() => PrintAllItems(_groceries);
        public void PrintAllElectronics() => PrintAllItems(_electronics);

        // Convenience wrappers for operations on internal repos
        public void AddElectronicItem(ElectronicItem item) => AddItem(_electronics, item);
        public void AddGroceryItem(GroceryItem item) => AddItem(_groceries, item);
        public void IncreaseElectronicStock(int id, int quantity) => IncreaseStock(_electronics, id, quantity);
        public void IncreaseGroceryStock(int id, int quantity) => IncreaseStock(_groceries, id, quantity);
        public void RemoveElectronicById(int id) => RemoveItemById(_electronics, id);
        public void RemoveGroceryById(int id) => RemoveItemById(_groceries, id);
    }
}
