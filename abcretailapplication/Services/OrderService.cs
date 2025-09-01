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
            var ordersTableClient = _storageService.GetTableClient("Orders");
            var orderItemsTableClient = _storageService.GetTableClient("OrderItems");

            // Calculate total and update product quantities
            decimal total = 0;
            foreach (var item in order.Items)
            {
                var product = await _productService.GetProductByIdAsync(item.RowKey);
                if (product.Quantity < item.Quantity)
                    throw new Exception($"Insufficient quantity for product {product.Name}");

                // Update product quantity
                product.Quantity -= item.Quantity;
                await _productService.UpdateProductAsync(product, null);

                item.Price = product.Price;
                item.ProductName = product.Name;
                total += item.Price * item.Quantity;
            }

            order.SubtotalAmount = total;
            order.CustomerId = customerId;

            // Save the main order record
            await ordersTableClient.AddEntityAsync(order);

            // Save each order item as a separate entity
            foreach (var item in order.Items)
            {
                item.PartitionKey = order.RowKey; // Group items by OrderId
                item.RowKey = item.RowKey; // Uniquely identify item within the order
                item.RowKey = order.RowKey;
                await orderItemsTableClient.AddEntityAsync(item);
            }

            // Add order to queue for processing
            var queueClient = _storageService.GetQueueClient("order-queue");
            var message = JsonSerializer.Serialize(new { OrderId = order.RowKey, CustomerId = customerId });
            await queueClient.SendMessageAsync(Convert.ToBase64String(Encoding.UTF8.GetBytes(message)));

            return order;
        }

        public async Task<List<Order>> GetCustomerOrdersAsync(string customerId)
        {
            var ordersTableClient = _storageService.GetTableClient("Orders");
            var orderItemsTableClient = _storageService.GetTableClient("OrderItems");

            var orders = await ordersTableClient.QueryAsync<Order>(o => o.CustomerId == customerId).ToListAsync();

            foreach (var order in orders)
            {
                order.Items = await orderItemsTableClient.QueryAsync<OrderItem>(i => i.PartitionKey == order.RowKey).ToListAsync();
            }

            return orders;
        }

        public async Task<List<Order>> GetAllOrdersAsync()
        {
            var ordersTableClient = _storageService.GetTableClient("Orders");
            var orderItemsTableClient = _storageService.GetTableClient("OrderItems");

            var orders = await ordersTableClient.QueryAsync<Order>().ToListAsync();

            foreach (var order in orders)
            {
                order.Items = await orderItemsTableClient.QueryAsync<OrderItem>(i => i.PartitionKey == order.RowKey).ToListAsync();
            }

            return orders;
        }

        public async Task<int> GetTotalOrdersAsync()
        {
            var orders = await GetAllOrdersAsync();
            return orders.Count;
        }

        public async Task<int> GetPendingOrdersCountAsync()
        {
            var ordersTableClient = _storageService.GetTableClient("Orders");
            var pendingOrders = await ordersTableClient.QueryAsync<Order>(o => o.Status == "Pending").ToListAsync();
            return pendingOrders.Count;
        }

        public async Task<Order> GetOrderByIdAsync(string orderId, string partitionKey = "Order")
        {
            var ordersTableClient = _storageService.GetTableClient("Orders");
            try
            {
                Response<Order> response = await ordersTableClient.GetEntityAsync<Order>(partitionKey, orderId);
                var order = response.Value;

                if (order != null)
                {
                    // Now, fetch the associated order items
                    var orderItemsTableClient = _storageService.GetTableClient("OrderItems");
                    order.Items = await orderItemsTableClient.QueryAsync<OrderItem>(i => i.PartitionKey == orderId).ToListAsync();
                }

                return order;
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
