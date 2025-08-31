using Azure.Data.Tables;
using Azure;
using System.Runtime.Serialization;

namespace abcretailapplication.Models
{
    public class Order : ITableEntity
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string CustomerId { get; set; }
        public string CustomerEmail { get; set; }
        [IgnoreDataMember]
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

    public class OrderItem : ITableEntity
    {
        public string OrderId { get; set; }
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; }

        // ITableEntity implementation
        public string PartitionKey { get; set; } // Will be OrderId
        public string RowKey { get; set; } // Will be ProductId
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
    }
}
