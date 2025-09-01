using Azure.Data.Tables;
using Azure;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;
using Microsoft.AspNetCore.Http;

namespace abcretailapplication.Models;

public class Product : ITableEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
    [Column(TypeName = "decimal(18, 2)")]
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    [IgnoreDataMember]
    public IFormFile? ImageFile { get; set; }
    public string? ImageUrl { get; set; }
    public string Category { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; set; }

    // ITableEntity implementation
    public string PartitionKey { get; set; } = "Product";
    public string RowKey { get; set; } = Guid.NewGuid().ToString();
    public DateTimeOffset? Timestamp { get; set; }
    public ETag ETag { get; set; }
    
    public Product() {}
}