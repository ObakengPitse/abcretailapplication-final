using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Queues;

namespace abcretailapplication.Services
{
    public class AzureStorageService
    {
        private readonly TableServiceClient _tableServiceClient;
        private readonly BlobServiceClient _blobServiceClient;
        private readonly QueueServiceClient _queueServiceClient;
        private readonly IConfiguration _configuration;

        public AzureStorageService(IConfiguration configuration)
        {
            _configuration = configuration;
            var connectionString = _configuration.GetConnectionString("AzureStorage");

            _tableServiceClient = new TableServiceClient(connectionString);
            _blobServiceClient = new BlobServiceClient(connectionString);
            _queueServiceClient = new QueueServiceClient(connectionString);
        }

        // Table operations
        public TableClient GetTableClient(string tableName)
        {
            return _tableServiceClient.GetTableClient(tableName);
        }

        public async Task InitializeStorageAsync()
        {
            // Create tables if they don't exist
            await _tableServiceClient.CreateTableIfNotExistsAsync("Customers");
            await _tableServiceClient.CreateTableIfNotExistsAsync("Admins");
            await _tableServiceClient.CreateTableIfNotExistsAsync("Products");
            await _tableServiceClient.CreateTableIfNotExistsAsync("Orders");
            await _tableServiceClient.CreateTableIfNotExistsAsync("OrderItems");

            // Create blob containers if they don't exist and set public access
            var imageContainerClient = GetBlobContainerClient("imagestorage");
            await imageContainerClient.CreateIfNotExistsAsync();
            await imageContainerClient.SetAccessPolicyAsync(PublicAccessType.BlobContainer);

            await GetBlobContainerClient("customer-files").CreateIfNotExistsAsync();

            // Create queues if they don't exist
            await GetQueueClient("order-queue").CreateIfNotExistsAsync();
            await GetQueueClient("email-queue").CreateIfNotExistsAsync();
        }

        // Blob operations
        public BlobContainerClient GetBlobContainerClient(string containerName)
        {
            return _blobServiceClient.GetBlobContainerClient(containerName);
        }

        // Queue operations
        public QueueClient GetQueueClient(string queueName)
        {
            return _queueServiceClient.GetQueueClient(queueName);
        }

    }
}
