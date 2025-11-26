using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ECommerceApp.Services.CartService.Models;
using ECommerceApp.Services.CartService.Services;
using ECommerceApp.Shared.Infrastructure.Models;
using ECommerceApp.Shared.Infrastructure.EventBus;
using ECommerceApp.Shared.Events;

namespace ECommerceApp.Services.CartService.Controllers
{
    [ApiController]
    [Route("api/carts")]
    public class CartsController : ControllerBase
    {
        private readonly ICartService _cartService;
        private readonly IEventPublisher _eventPublisher;

        public CartsController(ICartService cartService, IEventPublisher eventPublisher)
        {
            _cartService = cartService;
            _eventPublisher = eventPublisher;
        }

        [HttpPost("customers/{customerId}")]
        public async Task<ActionResult<ApiResponse<Cart>>> CreateCart(Guid customerId, [FromQuery] Guid storeId)
        {
            try
            {
                var cart = await _cartService.CreateCartAsync(customerId, storeId);

                var cartCreatedEvent = new CartCreatedEvent
                {
                    CartId = cart.CartId,
                    CustomerId = cart.CustomerId,
                    StoreId = cart.StoreId
                };

                await _eventPublisher.PublishAsync(cartCreatedEvent);

                return CreatedAtAction(nameof(GetCart), new { cartId = cart.CartId },
                    ApiResponse<Cart>.Ok(cart));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<Cart>.Error(ex.Message));
            }
        }

        [HttpGet("{cartId}")]
        public async Task<ActionResult<ApiResponse<Cart>>> GetCart(Guid cartId)
        {
            try
            {
                var cart = await _cartService.GetCartAsync(cartId);
                return Ok(ApiResponse<Cart>.Ok(cart));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<Cart>.Error("Cart not found"));
            }
        }

        [HttpGet("customers/{customerId}")]
        public async Task<ActionResult<ApiResponse<Cart>>> GetCustomerCart(Guid customerId)
        {
            try
            {
                var cart = await _cartService.GetCartByCustomerAsync(customerId);
                return Ok(ApiResponse<Cart>.Ok(cart));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<Cart>.Error("Cart not found for customer"));
            }
        }

        [HttpPost("{cartId}/items")]
        public async Task<ActionResult<ApiResponse<Cart>>> AddToCart(Guid cartId, [FromBody] AddToCartRequest request)
        {
            try
            {
                var cart = await _cartService.AddItemToCartAsync(cartId, request);

                var cartItemAddedEvent = new CartItemAddedEvent
                {
                    CartId = cart.CartId,
                    CustomerId = cart.CustomerId,
                    ProductId = request.ProductId,
                    StoreId = cart.StoreId,
                    Quantity = request.Quantity,
                    UnitPrice = request.UnitPrice
                };

                await _eventPublisher.PublishAsync(cartItemAddedEvent);

                return Ok(ApiResponse<Cart>.Ok(cart));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<Cart>.Error("Cart not found"));
            }
        }

        [HttpDelete("{cartId}/items/{productId}")]
        public async Task<ActionResult<ApiResponse<Cart>>> RemoveFromCart(Guid cartId, Guid productId)
        {
            try
            {
                var cart = await _cartService.RemoveItemFromCartAsync(cartId, productId);

                var cartItemRemovedEvent = new CartItemRemovedEvent
                {
                    CartId = cart.CartId,
                    CustomerId = cart.CustomerId,
                    ProductId = productId
                };

                await _eventPublisher.PublishAsync(cartItemRemovedEvent);

                return Ok(ApiResponse<Cart>.Ok(cart));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<Cart>.Error("Cart not found"));
            }
        }

        [HttpDelete("{cartId}")]
        public async Task<ActionResult<ApiResponse<Cart>>> ClearCart(Guid cartId)
        {
            try
            {
                var cart = await _cartService.ClearCartAsync(cartId);

                var cartClearedEvent = new CartClearedEvent
                {
                    CartId = cart.CartId,
                    CustomerId = cart.CustomerId
                };

                await _eventPublisher.PublishAsync(cartClearedEvent);

                return Ok(ApiResponse<Cart>.Ok(cart));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<Cart>.Error("Cart not found"));
            }
        }

        [HttpPost("{cartId}/checkout")]
        public async Task<ActionResult<ApiResponse<Order>>> Checkout(Guid cartId, [FromBody] CheckoutRequest request)
        {
            try
            {
                var order = await _cartService.CheckoutAsync(cartId, request);

                var lineItems = new List<OrderLineItem>();
                foreach (var item in order.Items)
                {
                    lineItems.Add(new OrderLineItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice
                    });
                }

                var checkoutInitiatedEvent = new CheckoutInitiatedEvent
                {
                    CartId = cartId,
                    OrderId = order.OrderId,
                    CustomerId = order.CustomerId,
                    StoreId = order.StoreId,
                    LineItems = lineItems,
                    TotalAmount = order.TotalAmount
                };

                await _eventPublisher.PublishAsync(checkoutInitiatedEvent);

                return Ok(ApiResponse<Order>.Ok(order));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<Order>.Error(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<Order>.Error(ex.Message));
            }
        }
    }
}
