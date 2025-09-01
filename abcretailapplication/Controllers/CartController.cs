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

            var order = new Order
            {
                Items =
                [
                    new OrderItem
                    {
                        RowKey = product.RowKey,
                        ProductName = product.Name,
                        Price = product.Price,
                        Quantity = quantity
                    }
                ]
            };

            _cartService.CalculateOrderTotals(order);

            TempData["BuyNowOrder"] = JsonSerializer.Serialize(order);

            return RedirectToAction("Checkout", new { isBuyNow = true });
        }

        [HttpGet]
        public IActionResult Checkout(bool isBuyNow = false)
        {
            Order order;
            ViewBag.IsBuyNow = isBuyNow;

            if (isBuyNow)
            {
                if (TempData["BuyNowOrder"] is string orderJson)
                {
                    order = JsonSerializer.Deserialize<Order>(orderJson);
                    // Keep the data available for the next request, which is placing the order.
                    TempData.Keep("BuyNowOrder");
                }
                else
                {
                    // This can happen if the user bookmarks/refreshes the BuyNow checkout URL.
                    TempData["Warning"] = "Your 'Buy Now' session has expired. Please try again.";
                    return RedirectToAction("Index", "Shop");
                }
            }
            else
            {
                // This is a regular checkout from the main cart.
                order = _cartService.GetCart();
            }

            // Centralized check for an empty order
            if (order == null || !order.Items.Any())
            {
                TempData["Warning"] = "Your cart is empty.";
                return RedirectToAction("Index", "Shop");
            }

            return View(order);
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