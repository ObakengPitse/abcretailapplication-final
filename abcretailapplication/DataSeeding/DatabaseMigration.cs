using Azure;
using Azure.Data.Tables;
using System.Runtime.Serialization;


namespace abcretailapplication.DataSeeding;

public class DatabaseMigration
{
        // --- Configuration ---
    const string connectionString = "YOUR_CONNECTION_STRING_HERE";

    // --- Temporary Models to Read Old 'double' Data ---

    // Old Product model
    public class ProductV1 : ITableEntity
    {
        public double Price { get; set; }
        public string PartitionKey { get; set; }
        public string RowKey { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
    }

    // Old Order model
    public class OrderV1 : ITableEntity
    {
        public double TotalAmount { get; set; }
        public double Tax { get; set; }
        public double DeliveryFee { get; set; }
        public double GrandTotal { get; set; }
        public string PartitionKey { get; set; }
        public string RowKey { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
    }

    // Old OrderItem model
    public class OrderItemV1 : ITableEntity
    {
        public double Price { get; set; }
        public string PartitionKey { get; set; }
        public string RowKey { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
    }


    // --- Migration Logic ---
    async Task Migrate()
    {
        Console.WriteLine("Starting Azure Table Storage data migration from double to decimal...");

        try
        {
            await MigrateProductsTable();
            await MigrateOrdersTable();
            await MigrateOrderItemsTable();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nMigration completed successfully!");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nAn error occurred during migration: {ex.Message}");
            Console.WriteLine(ex.StackTrace);
            Console.ResetColor();
        }

        Console.WriteLine("Press any key to exit.");
        Console.ReadKey();
    }


    async Task MigrateProductsTable()
    {
        Console.WriteLine("\n--- Migrating 'Products' Table ---");
        var tableClient = new TableClient(connectionString, "Products");
        int count = 0;

        await foreach (DatabaseMigration.ProductV1 oldProduct in tableClient.QueryAsync<DatabaseMigration.ProductV1>())
        {
            var updatedEntity = new TableEntity(oldProduct.PartitionKey, oldProduct.RowKey)
            {
                // Convert the double to decimal for storage.
                // The SDK will store this as a string to preserve precision.
                { "Price", Convert.ToDecimal(oldProduct.Price) }
            };

            await tableClient.UpdateEntityAsync(updatedEntity, ETag.All, TableUpdateMode.Merge);
            count++;
            Console.WriteLine($"Updated Product: {oldProduct.RowKey}");
        }
        Console.WriteLine($"Finished 'Products' table. {count} entities updated.");
    }

    async Task MigrateOrdersTable()
    {
        Console.WriteLine("\n--- Migrating 'Orders' Table ---");
        var tableClient = new TableClient(connectionString, "Orders");
        int count = 0;

        await foreach (DatabaseMigration.OrderV1 oldOrder in tableClient.QueryAsync<DatabaseMigration.OrderV1>())
        {
            var updatedEntity = new TableEntity(oldOrder.PartitionKey, oldOrder.RowKey)
            {
                { "TotalAmount", Convert.ToDecimal(oldOrder.TotalAmount) },
                { "Tax", Convert.ToDecimal(oldOrder.Tax) },
                { "DeliveryFee", Convert.ToDecimal(oldOrder.DeliveryFee) },
                { "GrandTotal", Convert.ToDecimal(oldOrder.GrandTotal) }
            };

            await tableClient.UpdateEntityAsync(updatedEntity, ETag.All, TableUpdateMode.Merge);
            count++;
            Console.WriteLine($"Updated Order: {oldOrder.RowKey}");
        }
        Console.WriteLine($"Finished 'Orders' table. {count} entities updated.");
    }

    async Task MigrateOrderItemsTable()
    {
        Console.WriteLine("\n--- Migrating 'OrderItems' Table ---");
        var tableClient = new TableClient(connectionString, "OrderItems");
        int count = 0;

        await foreach (DatabaseMigration.OrderItemV1 oldItem in tableClient.QueryAsync<DatabaseMigration.OrderItemV1>())
        {
            var updatedEntity = new TableEntity(oldItem.PartitionKey, oldItem.RowKey)
            {
                { "Price", Convert.ToDecimal(oldItem.Price) }
            };

            await tableClient.UpdateEntityAsync(updatedEntity, ETag.All, TableUpdateMode.Merge);
            count++;
            Console.WriteLine($"Updated OrderItem: PK={oldItem.PartitionKey}, RK={oldItem.RowKey}");
        }
        Console.WriteLine($"Finished 'OrderItems' table. {count} entities updated.");
    }
}


