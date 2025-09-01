using abcretailapplication.Helpers;
using abcretailapplication.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace abcretailapplication.Services
{
    public class CartService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ProductService _productService;
        private const string CartSessionKey = "ShoppingCart";
        private const decimal TaxRate = 0.15m; // 15% tax
        private const decimal DeliveryFee = 50.00m; // Fixed delivery fee

        private ISession Session => _httpContextAccessor.HttpContext.Session;

        public CartService(IHttpContextAccessor httpContextAccessor, ProductService productService)
        {
            _httpContextAccessor = httpContextAccessor;
            _productService = productService;
        }

        public async Task AddToCartAsync(string productId, int quantity)
        {
            var cart = GetCart();
            var cartItem = cart.Items.FirstOrDefault(i => i.RowKey == productId);

            if (cartItem != null)
            {
                cartItem.Quantity += quantity;
            }
            else
            {
                var product = await _productService.GetProductByIdAsync(productId);
                if (product != null)
                {
                    cart.Items.Add(new OrderItem
                    {
                        RowKey = product.RowKey,
                        ProductName = product.Name,
                        Price = product.Price,
                        Quantity = quantity
                    });
                }
            }
            UpdateCartInSession(cart);
        }

        public void RemoveFromCart(string productId)
        {
            var cart = GetCart();
            var itemToRemove = cart.Items.FirstOrDefault(i => i.RowKey == productId);
            if (itemToRemove != null)
            {
                cart.Items.Remove(itemToRemove);
                UpdateCartInSession(cart);
            }
        }

        public void UpdateQuantity(string productId, int quantity)
        {
            var cart = GetCart();
            var cartItem = cart.Items.FirstOrDefault(i => i.RowKey == productId);

            if (cartItem != null)
            {
                if (quantity > 0)
                {
                    cartItem.Quantity = quantity;
                }
                else
                {
                    cart.Items.Remove(cartItem);
                }
                UpdateCartInSession(cart);
            }
        }

        public Order GetCart()
        {
            var cart = Session.Get<Order>(CartSessionKey);
            if (cart == null)
            {
                cart = new Order { Items = new List<OrderItem>() };
                UpdateCartInSession(cart);
            }
            return cart;
        }

        public void ClearCart()
        {
            Session.Remove(CartSessionKey);
        }

        public Order CalculateOrderTotals(Order order)
        {
            order.SubtotalAmount = order.Items.Sum(item => item.Price * item.Quantity);
            order.Tax = order.SubtotalAmount * (decimal)TaxRate;
            order.DeliveryFee = order.Items.Any() ? (decimal)DeliveryFee : 0;
            order.GrandTotal = order.SubtotalAmount + order.Tax + order.DeliveryFee;
            return order;
        }

        private void UpdateCartInSession(Order cart)
        {
            CalculateOrderTotals(cart);
            Session.Set(CartSessionKey, cart);
        }
    }
}