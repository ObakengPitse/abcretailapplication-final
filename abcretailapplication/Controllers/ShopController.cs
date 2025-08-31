using abcretailapplication.Models;
using abcretailapplication.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace abcretailapplication.Controllers
{
    [Authorize(AuthenticationSchemes = "CustomerAuth")]
    public class ShopController : Controller
    {
        private readonly ProductService _productService;
        private readonly OrderService _orderService;

        public ShopController(ProductService productService, OrderService orderService)
        {
            _productService = productService;
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllProductsAsync();
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            var product = await _productService.GetProductByIdAsync(id);

            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> PlaceOrder(Order order)
        {
            try
            {
                var customerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                await _orderService.CreateOrderAsync(order, customerId);
                return RedirectToAction("OrderConfirmation", new { id = order.Id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return RedirectToAction("Cart");
            }
        }

        [HttpGet]
        public async Task<IActionResult> OrderHistory()
        {
            var customerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var orders = await _orderService.GetCustomerOrdersAsync(customerId);
            return View(orders);
        }

        [HttpGet]
        public IActionResult OrderConfirmation(string id)
        {
            ViewBag.OrderId = id;
            return View();
        }
    }
}
