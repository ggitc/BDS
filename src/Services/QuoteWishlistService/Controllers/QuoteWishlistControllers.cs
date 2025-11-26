using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ECommerceApp.Services.QuoteWishlistService.Models;
using ECommerceApp.Services.QuoteWishlistService.Services;
using ECommerceApp.Shared.Infrastructure.Models;
using ECommerceApp.Shared.Infrastructure.EventBus;
using ECommerceApp.Shared.Events;

namespace ECommerceApp.Services.QuoteWishlistService.Controllers
{
    [ApiController]
    [Route("api/wishlists")]
    public class WishlistsController : ControllerBase
    {
        private readonly IWishlistService _wishlistService;
        private readonly IEventPublisher _eventPublisher;

        public WishlistsController(IWishlistService wishlistService, IEventPublisher eventPublisher)
        {
            _wishlistService = wishlistService;
            _eventPublisher = eventPublisher;
        }

        [HttpGet("customers/{customerId}")]
        public async Task<ActionResult<ApiResponse<Wishlist>>> GetWishlist(Guid customerId)
        {
            try
            {
                var wishlist = await _wishlistService.GetWishlistAsync(customerId);
                return Ok(ApiResponse<Wishlist>.Ok(wishlist));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<Wishlist>.Error(ex.Message));
            }
        }

        [HttpPost("customers/{customerId}/items")]
        public async Task<ActionResult<ApiResponse<Wishlist>>> AddToWishlist(
            Guid customerId, [FromBody] AddToWishlistRequest request)
        {
            try
            {
                var wishlist = await _wishlistService.AddItemAsync(customerId, request);

                var wishlistItemAddedEvent = new WishlistItemAddedEvent
                {
                    WishlistId = wishlist.WishlistId,
                    CustomerId = customerId,
                    ProductId = request.ProductId,
                    CurrentPrice = request.CurrentPrice
                };

                await _eventPublisher.PublishAsync(wishlistItemAddedEvent);

                return Ok(ApiResponse<Wishlist>.Ok(wishlist));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<Wishlist>.Error(ex.Message));
            }
        }

        [HttpDelete("customers/{customerId}/items/{productId}")]
        public async Task<ActionResult<ApiResponse<Wishlist>>> RemoveFromWishlist(Guid customerId, Guid productId)
        {
            try
            {
                var wishlist = await _wishlistService.RemoveItemAsync(customerId, productId);

                var wishlistItemRemovedEvent = new WishlistItemRemovedEvent
                {
                    WishlistId = wishlist.WishlistId,
                    CustomerId = customerId,
                    ProductId = productId
                };

                await _eventPublisher.PublishAsync(wishlistItemRemovedEvent);

                return Ok(ApiResponse<Wishlist>.Ok(wishlist));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<Wishlist>.Error(ex.Message));
            }
        }
    }

    [ApiController]
    [Route("api/quotes")]
    public class QuotesController : ControllerBase
    {
        private readonly IQuoteService _quoteService;
        private readonly IEventPublisher _eventPublisher;

        public QuotesController(IQuoteService quoteService, IEventPublisher eventPublisher)
        {
            _quoteService = quoteService;
            _eventPublisher = eventPublisher;
        }

        [HttpPost("request")]
        public async Task<ActionResult<ApiResponse<Quote>>> RequestQuote(
            [FromQuery] Guid customerId, [FromBody] RequestQuoteRequest request)
        {
            try
            {
                var quote = await _quoteService.RequestQuoteAsync(customerId, request);

                var quoteRequestedEvent = new QuoteRequestedEvent
                {
                    QuoteId = quote.QuoteId,
                    CustomerId = customerId,
                    StoreId = request.StoreId,
                    LineItems = quote.LineItems.ConvertAll(li => new WishlistAndQuoteEvents.QuoteLineItem
                    {
                        ProductId = li.ProductId,
                        Quantity = li.Quantity,
                        RequestedPrice = li.RequestedPrice
                    }),
                    RequestedAt = quote.RequestedAt
                };

                await _eventPublisher.PublishAsync(quoteRequestedEvent);

                return CreatedAtAction(nameof(GetQuote), new { quoteId = quote.QuoteId },
                    ApiResponse<Quote>.Ok(quote));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<Quote>.Error(ex.Message));
            }
        }

        [HttpGet("{quoteId}")]
        public async Task<ActionResult<ApiResponse<Quote>>> GetQuote(Guid quoteId)
        {
            try
            {
                var quote = await _quoteService.GetQuoteAsync(quoteId);
                return Ok(ApiResponse<Quote>.Ok(quote));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<Quote>.Error("Quote not found"));
            }
        }

        [HttpPost("{quoteId}/provide")]
        public async Task<ActionResult<ApiResponse<Quote>>> ProvideQuote(
            Guid quoteId, [FromBody] ProvideQuoteRequest request)
        {
            try
            {
                var quote = await _quoteService.ProvideQuoteAsync(quoteId, request);

                var quoteProvidedEvent = new QuoteProvidedEvent
                {
                    QuoteId = quote.QuoteId,
                    CustomerId = quote.CustomerId,
                    QuotedPrice = quote.QuotedTotalPrice,
                    ValidUntil = quote.ValidUntil.Value
                };

                await _eventPublisher.PublishAsync(quoteProvidedEvent);

                return Ok(ApiResponse<Quote>.Ok(quote));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<Quote>.Error("Quote not found"));
            }
        }

        [HttpPost("{quoteId}/accept")]
        public async Task<ActionResult<ApiResponse<Quote>>> AcceptQuote(Guid quoteId)
        {
            try
            {
                var quote = await _quoteService.AcceptQuoteAsync(quoteId);

                var quoteAcceptedEvent = new QuoteAcceptedEvent
                {
                    QuoteId = quote.QuoteId,
                    OrderId = Guid.NewGuid(), // This would be generated by order service
                    CustomerId = quote.CustomerId,
                    AcceptedAt = DateTime.UtcNow
                };

                await _eventPublisher.PublishAsync(quoteAcceptedEvent);

                return Ok(ApiResponse<Quote>.Ok(quote));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<Quote>.Error("Quote not found"));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<Quote>.Error(ex.Message));
            }
        }

        [HttpPost("{quoteId}/reject")]
        public async Task<ActionResult<ApiResponse<Quote>>> RejectQuote(
            Guid quoteId, [FromQuery] string reason)
        {
            try
            {
                var quote = await _quoteService.RejectQuoteAsync(quoteId, reason);

                var quoteRejectedEvent = new QuoteRejectedEvent
                {
                    QuoteId = quote.QuoteId,
                    CustomerId = quote.CustomerId,
                    Reason = reason
                };

                await _eventPublisher.PublishAsync(quoteRejectedEvent);

                return Ok(ApiResponse<Quote>.Ok(quote));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<Quote>.Error("Quote not found"));
            }
        }

        [HttpGet("customers/{customerId}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<Quote>>>> GetCustomerQuotes(Guid customerId)
        {
            try
            {
                var quotes = await _quoteService.GetCustomerQuotesAsync(customerId);
                return Ok(ApiResponse<IEnumerable<Quote>>.Ok(quotes));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<IEnumerable<Quote>>.Error(ex.Message));
            }
        }
    }
}
