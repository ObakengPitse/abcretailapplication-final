using Azure.Data.Tables;
using Azure;

namespace abcretailapplication.Models
{
    public class Order : ITableEntity
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string CustomerId { get; set; }
        public string CustomerEmail { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public double TotalAmount { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        // ITableEntity implementation
        public string PartitionKey { get; set; }
        public string RowKey { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        public Order()
        {
            PartitionKey = "Order";
            RowKey = Id;
        }
    }

    public class OrderItem
    {
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; }
    }
}
