using System.ComponentModel.DataAnnotations.Schema;
using Azure;
using Azure.Data.Tables;

namespace abcretailapplication.Models;

public class OrderItem : ITableEntity
{
    public string ProductName { get; set; }
    public int Quantity { get; set; }
    [Column(TypeName = "decimal(18, 2)")]
    public decimal Price { get; set; }

    // ITableEntity implementation
    public string PartitionKey { get; set; } // Will be OrderId
    public string RowKey { get; set; } // Will be ProductId
    public DateTimeOffset? Timestamp { get; set; }
    public ETag ETag { get; set; }
    
    public OrderItem() {}
}