using Azure.Data.Tables;
using Azure;

namespace abcretailapplication.Models
{
    public class Admin : ITableEntity
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public bool IsSuperAdmin { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // ITableEntity implementation
        public string PartitionKey { get; set; }
        public string RowKey { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        public Admin()
        {
            PartitionKey = "Admin";
            RowKey = Id;
        }
    }
}
