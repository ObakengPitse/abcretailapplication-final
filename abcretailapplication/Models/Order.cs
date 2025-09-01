using Azure;
using Azure.Data.Tables;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace abcretailapplication.Models
{
    public class Order : ITableEntity
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string CustomerId { get; set; }
        
        [IgnoreDataMember]
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        public decimal TotalAmount { get; set; } // This will act as the subtotal
        public decimal Tax { get; set; }
        public decimal DeliveryFee { get; set; }
        public decimal GrandTotal { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Pending";

        // ITableEntity properties
        public string PartitionKey { get; set; } = "Order";
        public string RowKey { get => Id; set => Id = value; }
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
    }
}