using abcretailapplication.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace abcretailapplication.Controllers
{
    [Authorize(AuthenticationSchemes = "CustomerAuth")]
    public class CartController : Controller
    {
        private readonly CartService _cartService;

        public CartController(CartService cartService)
        {
            _cartService = cartService;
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
            await _cartService.AddToCartAsync(productId, quantity);
            // Redirect to the cart page to begin checkout
            return RedirectToAction("Index"); // This redirects to Cart/Index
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