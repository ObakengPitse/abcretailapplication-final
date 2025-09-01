using abcretailapplication.Models;
using abcretailapplication.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace abcretailapplication.Controllers
{
    public class AdminController : Controller
    {
        private readonly AuthService _authService;
        private readonly AzureStorageService _storageService;
        private readonly CustomerService _customerService;
        private readonly ProductService _productService;
        private readonly OrderService _orderService;

        public AdminController(AuthService authService, AzureStorageService storageService, CustomerService customerService, ProductService productService, OrderService orderService)
        {
            _authService = authService;
            _storageService = storageService;
            _customerService = customerService;
            _productService = productService;
            _orderService = orderService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            var admin = await _authService.LoginAdminAsync(username, password);
            if (admin == null)
            {
                ModelState.AddModelError("", "Invalid username or password");
                return View();
            }

            // Set authentication cookie
            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, admin.RowKey),
            new Claim(ClaimTypes.Name, admin.Username),
            new Claim(ClaimTypes.Role, admin.IsSuperAdmin ? "SuperAdmin" : "Admin")
        };

            var identity = new ClaimsIdentity(claims, "AdminAuth");
            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync("AdminAuth", principal);

            return Redirect("/Admin/Dashboard");
        }

        [Authorize(AuthenticationSchemes = "AdminAuth", Roles = "SuperAdmin,Admin")]
        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            ViewBag.TotalCustomers = await _customerService.GetTotalCustomersAsync();
            ViewBag.TotalProducts = await _productService.GetTotalProductsAsync();
            ViewBag.TotalOrders = await _orderService.GetTotalOrdersAsync();
            ViewBag.PendingOrders = await _orderService.GetPendingOrdersCountAsync();
            return View();
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public IActionResult CreateAdmin()
        {
            return View();
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        public async Task<IActionResult> CreateAdmin(Admin admin, string password)
        {
            try
            {
                await _authService.CreateAdminAsync(admin, password);
                return RedirectToAction("Admins", new { message = "Admin created successfully" });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(admin);
            }
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> Admins()
        {
            var tableClient = _storageService.GetTableClient("Admins");
            var admins = await tableClient.QueryAsync<Admin>().ToListAsync();
            return View(admins);
        }
        
        [Authorize(AuthenticationSchemes = "AdminAuth", Roles = "SuperAdmin,Admin")]
        [HttpGet]
        public async Task<IActionResult> Products()
        {
            var products = await _productService.GetAllProductsAsync();
            return View(products);
        }

        [Authorize(AuthenticationSchemes = "AdminAuth", Roles = "SuperAdmin,Admin")]
        [HttpGet]
        public IActionResult CreateProduct()
        {
            return View();
        }

        [Authorize(AuthenticationSchemes = "AdminAuth", Roles = "SuperAdmin,Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateProduct(Product product)
        {
            if (ModelState.IsValid)
            {
                await _productService.AddProductAsync(product);
                return RedirectToAction("Products");
            }
            return View(product);
        }

        [Authorize(AuthenticationSchemes = "AdminAuth", Roles = "SuperAdmin,Admin")]
        [HttpGet]
        public async Task<IActionResult> EditProduct(string id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        [Authorize(AuthenticationSchemes = "AdminAuth", Roles = "SuperAdmin,Admin")]
        [HttpPost]
        public async Task<IActionResult> EditProduct(Product product)
        {
            if (ModelState.IsValid)
            {
                await _productService.UpdateProductAsync(product);
                return RedirectToAction("Products");
            }
            return View(product);
        }

        [Authorize(AuthenticationSchemes = "AdminAuth", Roles = "SuperAdmin,Admin")]
        [HttpPost]
        public async Task<IActionResult> DeleteProduct(string id)
        {
            await _productService.DeleteProductAsync(id);
            return RedirectToAction("Products");
        }
        
        [Authorize(AuthenticationSchemes = "AdminAuth", Roles = "SuperAdmin,Admin")]
        [HttpGet]
        public async Task<IActionResult> ManageProducts()
        {
            var products = await _productService.GetAllProductsAsync();
            return View(products);
        }


        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("AdminAuth");
            return RedirectToAction("Login", "Admin");
        }
    }
}
