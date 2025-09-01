using Azure;
using Azure.Data.Tables;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace abcretailapplication.Models;

public class Order : ITableEntity
{
    public string CustomerId { get; set; }

    [IgnoreDataMember]
    public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    public double SubtotalAmount { get; set; }
    public double Tax { get; set; }
    public double DeliveryFee { get; set; }
    public double GrandTotal { get; set; }

    public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.UtcNow;
    public string Status { get; set; } = "Pending";

    // ITableEntity properties
    public string PartitionKey { get; set; } = "Order";
    public string RowKey { get; set; }
    public DateTimeOffset? Timestamp { get; set; }
    public ETag ETag { get; set; }
    
    private static readonly Random _random = new Random();

    public Order()
    {
        RowKey = GenerateOrderId();
    }

    private static string GenerateOrderId()
    {
        // Format: O<yyyyMMddHHmmss><5 random letters>
        var timestamp = DateTimeOffset.UtcNow.ToString("yyyyMMddHHmmss");
        return $"O{timestamp}{GenerateRandomLetters(5)}";
    }

    private static string GenerateRandomLetters(int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        lock (_random) // Thread-safe for web applications
        {
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[_random.Next(s.Length)]).ToArray());
        }
    }
}