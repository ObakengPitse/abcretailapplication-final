using Azure;
using Azure.Data.Tables;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace abcretailapplication.Models;

public class Order : ITableEntity
{
    public string CustomerId { get; set; }

    [IgnoreDataMember]
    public List<OrderItem> Items { get; set; } = new List<OrderItem>();

    [Column(TypeName = "decimal(18, 2)")]
    public decimal SubtotalAmount { get; set; } // This will act as the subtotal
    [Column(TypeName = "decimal(18, 2)")]
    public decimal Tax { get; set; }
    [Column(TypeName = "decimal(18, 2)")]
    public decimal DeliveryFee { get; set; }
    [Column(TypeName = "decimal(18, 2)")]
    public decimal GrandTotal { get; set; }

    public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.UtcNow;
    public string Status { get; set; } = "Pending";

    // ITableEntity properties
    public string PartitionKey { get; set; } = "Order";
    public string RowKey { get; set; } = Guid.NewGuid().ToString();
    public DateTimeOffset? Timestamp { get; set; }
    public ETag ETag { get; set; }
    
    public Order() {}
}