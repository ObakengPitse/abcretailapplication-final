using abcretailapplication.Models;
using Azure;
using Azure.Storage.Blobs;

namespace abcretailapplication.Services
{
    public class ProductService
    {
        private readonly AzureStorageService _storageService;
      

        public ProductService(AzureStorageService storageService)
        {
            _storageService = storageService;
            
        }

        public async Task<Product> AddProductAsync(Product product, IFormFile imageFile)
        {
            var tableClient = _storageService.GetTableClient("Products");

            // Upload image if provided
            if (imageFile != null && imageFile.Length > 0)
            {
                var blobContainer = _storageService.GetBlobContainerClient("imagestorage");
                var fileName = $"{product.Id}_{imageFile.FileName}";
                var blobClient = blobContainer.GetBlobClient(fileName);

                using (var stream = imageFile.OpenReadStream())
                {
                    await blobClient.UploadAsync(stream, true);
                }

                product.ImageUrl = blobClient.Uri.ToString();
            }

            await tableClient.AddEntityAsync(product);
            return product;
        }

        public async Task<Product> UpdateProductAsync(Product product, IFormFile imageFile = null)
        {
            var tableClient = _storageService.GetTableClient("Products");

            // Upload new image if provided
            if (imageFile != null && imageFile.Length > 0)
            {
                var blobContainer = _storageService.GetBlobContainerClient("imagestorage");
                var fileName = $"{product.Id}_{imageFile.FileName}";
                var blobClient = blobContainer.GetBlobClient(fileName);

                using (var stream = imageFile.OpenReadStream())
                {
                    await blobClient.UploadAsync(stream, true);
                }

                product.ImageUrl = blobClient.Uri.ToString();
            }

            product.UpdatedAt = DateTime.UtcNow;
            await tableClient.UpdateEntityAsync(product, ETag.All);
            return product;
        }

        public async Task DeleteProductAsync(string productId)
        {
            var tableClient = _storageService.GetTableClient("Products");
            await tableClient.DeleteEntityAsync("Product", productId);
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            var tableClient = _storageService.GetTableClient("Products");
            return await tableClient.QueryAsync<Product>().ToListAsync();
        }

        public async Task<Product> GetProductByIdAsync(string productId)
        {
            var tableClient = _storageService.GetTableClient("Products");
            return await tableClient.GetEntityAsync<Product>("Product", productId);
        }
    }
}
