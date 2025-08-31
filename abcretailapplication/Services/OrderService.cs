using abcretailapplication.Models;
using Azure;
using System.Text.Json;
using System.Text;

namespace abcretailapplication.Services
{
    public class OrderService
    {
        private readonly AzureStorageService _storageService;
        private readonly ProductService _productService;

        public OrderService(AzureStorageService storageService, ProductService productService)
        {
            _storageService = storageService;
            _productService = productService;
        }

        public async Task<Order> CreateOrderAsync(Order order, string customerId)
        {
            var tableClient = _storageService.GetTableClient("Orders");

            // Calculate total and update product quantities
            double total = 0;
            foreach (var item in order.Items)
            {
                var product = await _productService.GetProductByIdAsync(item.ProductId);
                if (product.Quantity < item.Quantity)
                    throw new Exception($"Insufficient quantity for product {product.Name}");

                // Update product quantity
                product.Quantity -= item.Quantity;
                await _productService.UpdateProductAsync(product, null);

                item.Price = product.Price;
                item.ProductName = product.Name;
                total += item.Price * item.Quantity;
            }

            order.TotalAmount = total;
            order.CustomerId = customerId;

            await tableClient.AddEntityAsync(order);

            // Add order to queue for processing
            var queueClient = _storageService.GetQueueClient("order-queue");
            var message = JsonSerializer.Serialize(new { OrderId = order.Id, CustomerId = customerId });
            await queueClient.SendMessageAsync(Convert.ToBase64String(Encoding.UTF8.GetBytes(message)));

            return order;
        }

        public async Task<List<Order>> GetCustomerOrdersAsync(string customerId)
        {
            var tableClient = _storageService.GetTableClient("Orders");
            return await tableClient.QueryAsync<Order>(o => o.CustomerId == customerId).ToListAsync();
        }

        public async Task<List<Order>> GetAllOrdersAsync()
        {
            var tableClient = _storageService.GetTableClient("Orders");
            return await tableClient.QueryAsync<Order>().ToListAsync();
        }

        public async Task<Order> GetOrderByIdAsync(string orderId, string partitionKey = "Order")
        {
            var tableClient = _storageService.GetTableClient("Orders");
            try
            {
                Response<Order> response = await tableClient.GetEntityAsync<Order>(partitionKey, orderId);
                return response.Value;
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                return null;
            }
        }

        public async Task UpdateOrderStatusAsync(string orderId, string status)
        {
            var tableClient = _storageService.GetTableClient("Orders");
            var order = await tableClient.GetEntityAsync<Order>("Order", orderId);
            order.Value.Status = status;
            await tableClient.UpdateEntityAsync(order.Value, ETag.All);
        }
    }
}
