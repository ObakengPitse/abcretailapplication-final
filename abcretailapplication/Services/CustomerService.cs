using abcretailapplication.Models;
using Azure.Data.Tables;
using Azure;
using System.Linq.Expressions;

namespace abcretailapplication.Services
{
    public interface ICustomerService
    {
        Task<Customer> GetCustomerAsync(string id);
        Task<IEnumerable<Customer>> GetAllCustomersAsync();
        Task<IEnumerable<Customer>> GetCustomersByQueryAsync(Expression<Func<Customer, bool>> filter);
        Task<Customer> CreateCustomerAsync(Customer customer);
        Task<Customer> UpdateCustomerAsync(Customer customer);
        Task DeleteCustomerAsync(string id);
    }

    public class CustomerService : ICustomerService
    {
        private readonly TableClient _tableClient;

        public CustomerService(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("AzureTableStorage");
            var tableServiceClient = new TableServiceClient(connectionString);
            _tableClient = tableServiceClient.GetTableClient("Customers");
            _tableClient.CreateIfNotExists();
        }

        public async Task<Customer> GetCustomerAsync(string id)
        {
            try
            {
                var response = await _tableClient.GetEntityAsync<Customer>("Customer", id);
                return response.Value;
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                return null;
            }
        }

        public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
        {
            var customers = new List<Customer>();
            await foreach (var customer in _tableClient.QueryAsync<Customer>(c => c.PartitionKey == "Customer"))
            {
                customers.Add(customer);
            }
            return customers;
        }

        public async Task<IEnumerable<Customer>> GetCustomersByQueryAsync(Expression<Func<Customer, bool>> filter)
        {
            var customers = new List<Customer>();
            await foreach (var customer in _tableClient.QueryAsync(filter))
            {
                customers.Add(customer);
            }
            return customers;
        }

        public async Task<Customer> CreateCustomerAsync(Customer customer)
        {
            customer.PartitionKey = "Customer";
            customer.RowKey = customer.RowKey;
            await _tableClient.AddEntityAsync(customer);
            return customer;
        }

        public async Task<Customer> UpdateCustomerAsync(Customer customer)
        {
            customer.PartitionKey = "Customer";
            customer.RowKey = customer.RowKey;
            await _tableClient.UpdateEntityAsync(customer, ETag.All, TableUpdateMode.Replace);
            return customer;
        }

        public async Task DeleteCustomerAsync(string id)
        {
            await _tableClient.DeleteEntityAsync("Customer", id);
        }
    }
}
