using abcretailapplication.Models;
using abcretailapplication.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace abcretailapplication.Controllers
{
    [Authorize(AuthenticationSchemes = "CustomerAuth")]
    public class CartController : Controller
    {
        private readonly CartService _cartService;
        private readonly ProductService _productService;

        public CartController(CartService cartService, ProductService productService)
        {
            _cartService = cartService;
            _productService = productService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var cart = _cartService.GetCart();
            return View(cart);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(string productId, int quantity = 1, string returnUrl = null)
        {
            await _cartService.AddToCartAsync(productId, quantity);
            TempData["Message"] = "Product added to cart!";

            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            
            return RedirectToAction("Index", "Shop");
        }

        [HttpPost]
        public async Task<IActionResult> BuyNow(string productId, int quantity = 1)
        {
            var product = await _productService.GetProductByIdAsync(productId);
            if (product == null)
            {
                return NotFound();
            }

            var order = new Order
            {
                Items = new List<OrderItem>
                {
                    new()
                    {
                        RowKey = product.RowKey,
                        ProductName = product.Name,
                        Price = product.Price,
                        Quantity = quantity
                    }
                }
            };

            _cartService.CalculateOrderTotals(order);

            TempData["BuyNowOrder"] = JsonSerializer.Serialize(order);

            return RedirectToAction("Checkout");
        }

        [HttpGet]
        public IActionResult Checkout()
        {
            Order model;
            if (TempData.ContainsKey("BuyNowOrder"))
            {
                var orderJson = TempData["BuyNowOrder"] as string;
                model = JsonSerializer.Deserialize<Order>(orderJson);
                ViewBag.IsBuyNow = true;
                TempData.Keep("BuyNowOrder");
            }
            else
            {
                model = _cartService.GetCart();
                ViewBag.IsBuyNow = false;
                if (model.Items == null || !model.Items.Any())
                {
                    TempData["Warning"] = "Your cart is empty.";
                    return RedirectToAction("Index", "Shop");
                }
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult RemoveFromCart(string productId)
        {
            _cartService.RemoveFromCart(productId);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(string productId, int quantity)
        {
            _cartService.UpdateQuantity(productId, quantity);
            return RedirectToAction("Index");
        }
    }
}