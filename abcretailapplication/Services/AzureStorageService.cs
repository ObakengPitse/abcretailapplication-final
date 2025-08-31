using Azure.Data.Tables;
using Azure.Storage.Blobs;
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

            // Create blob containers if they don't exist
            if (GetBlobContainerClient("imagestorage") == null)
            {
                await _blobServiceClient.CreateBlobContainerAsync("imagestorage");
            }

            if (GetBlobContainerClient("customer-files") == null)
            {
                await _blobServiceClient.CreateBlobContainerAsync("customer-files");
            }


            // Create queues if they don't exist
            await _queueServiceClient.CreateQueueAsync("order-queue");
            await _queueServiceClient.CreateQueueAsync("email-queue");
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
