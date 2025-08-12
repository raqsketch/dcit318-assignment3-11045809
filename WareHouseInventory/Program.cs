using System;

namespace WarehouseInventory
{
    class Program
    {
        static void Main(string[] args)
        {
            var manager = new WareHouseManager();

            // 1) Seed data
            manager.SeedData();

            // 2) Print groceries then electronics
            Console.WriteLine("=== Grocery Items ===");
            manager.PrintAllGroceries();

            Console.WriteLine("=== Electronic Items ===");
            manager.PrintAllElectronics();

            // 3) Try error scenarios

            // (a) Add a duplicate item (should trigger DuplicateItemException)
            Console.WriteLine(">>> Attempting to add a duplicate electronic item (ID = 1)...");
            var duplicateElectronic = new ElectronicItem(1, "Laptop", 5, "BrandA", 24);
            manager.AddElectronicItem(duplicateElectronic); // handled inside manager

            // (b) Remove a non-existent item (should trigger ItemNotFoundException)
            Console.WriteLine(">>> Attempting to remove non-existent grocery item (ID = 999)...");
            manager.RemoveGroceryById(999); // handled inside manager

            // (c) Update with invalid quantity (attempt to subtract more than available causing negative)
            Console.WriteLine(">>> Attempting to reduce grocery quantity to invalid (ID = 101, -1000)...");
            manager.IncreaseGroceryStock(101, -1000); // handled inside manager

            // Show state after attempts
            Console.WriteLine("\n=== Final state: Grocery Items ===");
            manager.PrintAllGroceries();

            Console.WriteLine("\n=== Final state: Electronic Items ===");
            manager.PrintAllElectronics();
        }
    }
}

