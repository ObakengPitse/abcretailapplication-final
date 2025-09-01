using abcretailapplication.Models;
using abcretailapplication.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace abcretailapplication.Controllers
{
    public class AccountController : Controller
    {
        private readonly AuthService _authService;

        public AccountController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(Customer customer, string password)
        {
            try
            {
                await _authService.RegisterCustomerAsync(customer, password);
                return RedirectToAction("Login", new { message = "Registration successful. Please login." });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(customer);
            }
        }

        [HttpGet]
        public IActionResult Login(string message = null)
        {
            ViewBag.Message = message;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var customer = await _authService.LoginCustomerAsync(email, password);
            if (customer == null)
            {
                ModelState.AddModelError("", "Invalid email or password");
                return View();
            }

            // Set authentication cookie
            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, customer.RowKey),
            new Claim(ClaimTypes.Email, customer.Email),
            new Claim(ClaimTypes.Role, "Customer")
        };

            var identity = new ClaimsIdentity(claims, "CustomerAuth");
            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync("CustomerAuth", principal);

            return RedirectToAction("Index", "Shop");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CustomerAuth");
            return RedirectToAction("Index", "Home");
        }
    }
}
