using abcretailapplication.Models;
using Azure;
using Azure.Storage.Blobs;

namespace abcretailapplication.Services;

public class ProductService
{
    private readonly AzureStorageService _storageService;
      

    public ProductService(AzureStorageService storageService)
    {
        _storageService = storageService;
            
    }

    public async Task<Product> AddProductAsync(Product product)
    {
        var tableClient = _storageService.GetTableClient("Products");
        product.PartitionKey = "Product";
        product.RowKey = Guid.NewGuid().ToString();
        product.CreatedAt = DateTime.UtcNow;

        // Upload image if provided
        if (product.ImageFile is { Length: > 0 })
        {
            var blobContainer = _storageService.GetBlobContainerClient("imagestorage");
            var fileName = $"{product.RowKey}_{product.ImageFile.FileName}";
            var blobClient = blobContainer.GetBlobClient(fileName);

            await using (var stream = product.ImageFile.OpenReadStream())
            {
                await blobClient.UploadAsync(stream, true);
            }

            product.ImageUrl = blobClient.Uri.ToString();
        }

        await tableClient.AddEntityAsync(product);
        return product;
    }

    public async Task<Product> UpdateProductAsync(Product product)
    {
        var tableClient = _storageService.GetTableClient("Products");

        // Upload new image if provided
        if (product.ImageFile is { Length: > 0 })
        {
            var blobContainer = _storageService.GetBlobContainerClient("imagestorage");
            var fileName = $"{product.RowKey}_{product.ImageFile.FileName}";
            var blobClient = blobContainer.GetBlobClient(fileName);

            await using (var stream = product.ImageFile.OpenReadStream())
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

    public async Task<int> GetTotalProductsAsync()
    {
        var products = await GetAllProductsAsync();
        return products.Count;
    }

    public async Task<Product> GetProductByIdAsync(string productId)
    {
        var tableClient = _storageService.GetTableClient("Products");
        return await tableClient.GetEntityAsync<Product>("Product", productId);
    }
}