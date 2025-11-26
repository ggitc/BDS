using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerceApp.Services.CartService.Models;

namespace ECommerceApp.Services.CartService.Services
{
    public interface ICartService
    {
        Task<Cart> CreateCartAsync(Guid customerId, Guid storeId);
        Task<Cart> GetCartAsync(Guid cartId);
        Task<Cart> GetCartByCustomerAsync(Guid customerId);
        Task<Cart> AddItemToCartAsync(Guid cartId, AddToCartRequest request);
        Task<Cart> RemoveItemFromCartAsync(Guid cartId, Guid productId);
        Task<Cart> ClearCartAsync(Guid cartId);
        Task<Order> CheckoutAsync(Guid cartId, CheckoutRequest request);
    }

    public class CartService : ICartService
    {
        private readonly Dictionary<Guid, Cart> _carts = new();
        private readonly Dictionary<Guid, Order> _orders = new();
        private readonly Dictionary<Guid, Cart> _customerCarts = new();

        public Task<Cart> CreateCartAsync(Guid customerId, Guid storeId)
        {
            var cartId = Guid.NewGuid();
            var cart = new Cart
            {
                CartId = cartId,
                CustomerId = customerId,
                StoreId = storeId,
                CreatedAt = DateTime.UtcNow
            };

            _carts[cartId] = cart;
            _customerCarts[customerId] = cart;
            return Task.FromResult(cart);
        }

        public Task<Cart> GetCartAsync(Guid cartId)
        {
            return _carts.TryGetValue(cartId, out var cart)
                ? Task.FromResult(cart)
                : Task.FromException<Cart>(new KeyNotFoundException($"Cart {cartId} not found"));
        }

        public Task<Cart> GetCartByCustomerAsync(Guid customerId)
        {
            return _customerCarts.TryGetValue(customerId, out var cart)
                ? Task.FromResult(cart)
                : Task.FromException<Cart>(new KeyNotFoundException($"Cart for customer {customerId} not found"));
        }

        public Task<Cart> AddItemToCartAsync(Guid cartId, AddToCartRequest request)
        {
            if (!_carts.TryGetValue(cartId, out var cart))
                return Task.FromException<Cart>(new KeyNotFoundException());

            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == request.ProductId);
            if (existingItem != null)
            {
                existingItem.Quantity += request.Quantity;
            }
            else
            {
                cart.Items.Add(new CartItem
                {
                    CartItemId = Guid.NewGuid(),
                    ProductId = request.ProductId,
                    Quantity = request.Quantity,
                    UnitPrice = request.UnitPrice
                });
            }

            cart.TotalAmount = cart.Items.Sum(i => i.Total);
            cart.UpdatedAt = DateTime.UtcNow;

            return Task.FromResult(cart);
        }

        public Task<Cart> RemoveItemFromCartAsync(Guid cartId, Guid productId)
        {
            if (!_carts.TryGetValue(cartId, out var cart))
                return Task.FromException<Cart>(new KeyNotFoundException());

            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                cart.Items.Remove(item);
            }

            cart.TotalAmount = cart.Items.Sum(i => i.Total);
            cart.UpdatedAt = DateTime.UtcNow;

            return Task.FromResult(cart);
        }

        public Task<Cart> ClearCartAsync(Guid cartId)
        {
            if (!_carts.TryGetValue(cartId, out var cart))
                return Task.FromException<Cart>(new KeyNotFoundException());

            cart.Items.Clear();
            cart.TotalAmount = 0;
            cart.UpdatedAt = DateTime.UtcNow;

            return Task.FromResult(cart);
        }

        public Task<Order> CheckoutAsync(Guid cartId, CheckoutRequest request)
        {
            if (!_carts.TryGetValue(cartId, out var cart))
                return Task.FromException<Order>(new KeyNotFoundException("Cart not found"));

            if (cart.Items.Count == 0)
                return Task.FromException<Order>(new InvalidOperationException("Cannot checkout with empty cart"));

            var orderId = Guid.NewGuid();
            var order = new Order
            {
                OrderId = orderId,
                CustomerId = cart.CustomerId,
                StoreId = request.StoreId,
                Items = cart.Items.Select(i => new OrderItem
                {
                    OrderItemId = Guid.NewGuid(),
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList(),
                TotalAmount = cart.TotalAmount,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            _orders[orderId] = order;
            _carts.Remove(cartId);
            _customerCarts.Remove(cart.CustomerId);

            return Task.FromResult(order);
        }
    }
}
