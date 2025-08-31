using abcretailapplication.Models;
using abcretailapplication.Services;

namespace abcretailapplication.DataSeeding
{
    public class AdminSeeder
    {
        private readonly AzureStorageService _storageService;
        private readonly AuthService _authService;

        public AdminSeeder(AzureStorageService storageService, AuthService authService)
        {
            _storageService = storageService;
            _authService = authService;
        }

        public async Task SeedSuperAdminAsync()
        {
            var tableClient = _storageService.GetTableClient("Admins");

            // Check if super admin already exists
            var existingAdmin = await tableClient.QueryAsync<Admin>(a => a.Username == "superadmin").FirstOrDefaultAsync();
            if (existingAdmin != null)
                return;

            // Create super admin
            var superAdmin = new Admin
            {
                Username = "superadmin",
                //Email = "admin@example.com",
                IsSuperAdmin = true
            };

            await _authService.CreateAdminAsync(superAdmin, "Admin123!", true);
        }
    }
}
