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

        public AdminController(AuthService authService, AzureStorageService storageService)
        {
            _authService = authService;
            _storageService = storageService;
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
        public IActionResult Dashboard()
        {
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

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("AdminAuth");
            return RedirectToAction("Login", "Admin");
        }
    }
}
