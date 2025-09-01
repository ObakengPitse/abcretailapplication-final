﻿using abcretailapplication.Models;
using abcretailapplication.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;

namespace abcretailapplication.Controllers
{
    [Authorize(AuthenticationSchemes = "CustomerAuth")]
    public class ShopController : Controller
    {
        private readonly ProductService _productService;
        private readonly OrderService _orderService;
        private readonly CartService _cartService;

        public ShopController(ProductService productService, OrderService orderService, CartService cartService)
        {
            _productService = productService;
            _orderService = orderService;
            _cartService = cartService;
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
        public async Task<IActionResult> PlaceOrder()
        {
            var cart = _cartService.GetCart();
            if (cart.Items == null || !cart.Items.Any())
            {
                ModelState.AddModelError("", "Your cart is empty.");
                return RedirectToAction("Index", "Cart");
            }

            try
            {
                var customerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var createdOrder = await _orderService.CreateOrderAsync(cart, customerId);
                _cartService.ClearCart();
                return RedirectToAction("OrderConfirmation", new { id = createdOrder.RowKey });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Could not place order: {ex.Message}";
                return RedirectToAction("Index", "Cart");
            }
        }

        [HttpPost]
        public async Task<IActionResult> PlaceBuyNowOrder()
        {
            if (!TempData.ContainsKey("BuyNowOrder"))
            {
                TempData["Error"] = "Your session has expired. Please try again.";
                return RedirectToAction("Index", "Shop");
            }

            var orderJson = TempData["BuyNowOrder"] as string;
            var order = JsonSerializer.Deserialize<Order>(orderJson);

            if (order.Items == null || !order.Items.Any())
            {
                TempData["Error"] = "There was a problem with your order. Please try again.";
                return RedirectToAction("Index", "Shop");
            }

            try
            {
                var customerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var createdOrder = await _orderService.CreateOrderAsync(order, customerId);
                return RedirectToAction("OrderConfirmation", new { id = createdOrder.RowKey });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Could not place order: {ex.Message}";
                TempData.Keep("BuyNowOrder");
                return RedirectToAction("Checkout", "Cart");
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

        [HttpGet]
        public async Task<IActionResult> OrderDetail(string id)
        {
            var customerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var order = await _orderService.GetOrderByIdAsync(id);

            if (order == null || order.CustomerId != customerId)
            {
                return NotFound();
            }

            return View(order);
        }
    }
}
