using System;

namespace InventorySystem
{
    class Program
    {
        static void Main(string[] args)
        {
            string filePath = "inventory.json";

            // First session: Seed and save
            var app = new InventoryApp(filePath);
            app.SeedSampleData();
            app.SaveData();

            // Simulate a new session by creating a fresh instance
            app = new InventoryApp(filePath);
            app.LoadData();
            app.PrintAllItems();
        }
    }
}

