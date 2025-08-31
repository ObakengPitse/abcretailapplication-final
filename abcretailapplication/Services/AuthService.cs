using abcretailapplication.Models;

namespace abcretailapplication.Services
{
    public class AuthService
    {
        private readonly AzureStorageService _storageService;
        private readonly IConfiguration _configuration;

        public AuthService(AzureStorageService storageService, IConfiguration configuration)
        {
            _storageService = storageService;
            _configuration = configuration;
        }

        public async Task<Customer> RegisterCustomerAsync(Customer customer, string password)
        {
            var tableClient = _storageService.GetTableClient("Customers");

            // Check if email already exists
            var existingCustomer = await tableClient.QueryAsync<Customer>(c => c.Email == customer.Email).FirstOrDefaultAsync();
            if (existingCustomer != null)
                throw new Exception("Email already registered");

            // Hash password
            customer.PasswordHash = HashPassword(password);

            // Save customer
            await tableClient.AddEntityAsync(customer);
            return customer;
        }

        public async Task<Customer> LoginCustomerAsync(string email, string password)
        {
            var tableClient = _storageService.GetTableClient("Customers");
            var customer = await tableClient.QueryAsync<Customer>(c => c.Email == email).FirstOrDefaultAsync();

            if (customer == null || !VerifyPassword(password, customer.PasswordHash))
                return null;

            return customer;
        }

        public async Task<Admin> LoginAdminAsync(string username, string password)
        {
            var tableClient = _storageService.GetTableClient("Admins");
            var admin = await tableClient.QueryAsync<Admin>(a => a.Username == username).FirstOrDefaultAsync();

            if (admin == null || !VerifyPassword(password, admin.PasswordHash))
                return null;

            return admin;
        }

        public async Task<Admin> CreateAdminAsync(Admin admin, string password, bool isSuperAdmin = false)
        {
            var tableClient = _storageService.GetTableClient("Admins");

            // Check if username already exists
            var existingAdmin = await tableClient.QueryAsync<Admin>(a => a.Username == admin.Username).FirstOrDefaultAsync();
            if (existingAdmin != null)
                throw new Exception("Username already exists");

            // Hash password and set properties
            admin.PasswordHash = HashPassword(password);
            admin.IsSuperAdmin = isSuperAdmin;

            // Save admin
            await tableClient.AddEntityAsync(admin);
            return admin;
        }

        private string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        private bool VerifyPassword(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }
    }

}
