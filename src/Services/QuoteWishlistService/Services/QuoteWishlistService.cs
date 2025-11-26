using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerceApp.Services.QuoteWishlistService.Models;

namespace ECommerceApp.Services.QuoteWishlistService.Services
{
    public interface IWishlistService
    {
        Task<Wishlist> GetOrCreateWishlistAsync(Guid customerId);
        Task<Wishlist> AddItemAsync(Guid customerId, AddToWishlistRequest request);
        Task<Wishlist> RemoveItemAsync(Guid customerId, Guid productId);
        Task<Wishlist> GetWishlistAsync(Guid customerId);
    }

    public interface IQuoteService
    {
        Task<Quote> RequestQuoteAsync(Guid customerId, RequestQuoteRequest request);
        Task<Quote> GetQuoteAsync(Guid quoteId);
        Task<Quote> ProvideQuoteAsync(Guid quoteId, ProvideQuoteRequest request);
        Task<Quote> AcceptQuoteAsync(Guid quoteId);
        Task<Quote> RejectQuoteAsync(Guid quoteId, string reason);
        Task<IEnumerable<Quote>> GetCustomerQuotesAsync(Guid customerId);
    }

    public class WishlistService : IWishlistService
    {
        private readonly Dictionary<Guid, Wishlist> _wishlists = new();

        public Task<Wishlist> GetOrCreateWishlistAsync(Guid customerId)
        {
            if (!_wishlists.TryGetValue(customerId, out var wishlist))
            {
                wishlist = new Wishlist
                {
                    WishlistId = Guid.NewGuid(),
                    CustomerId = customerId,
                    CreatedAt = DateTime.UtcNow
                };
                _wishlists[customerId] = wishlist;
            }

            return Task.FromResult(wishlist);
        }

        public async Task<Wishlist> AddItemAsync(Guid customerId, AddToWishlistRequest request)
        {
            var wishlist = await GetOrCreateWishlistAsync(customerId);

            if (!wishlist.Items.Any(i => i.ProductId == request.ProductId))
            {
                wishlist.Items.Add(new WishlistItem
                {
                    WishlistItemId = Guid.NewGuid(),
                    ProductId = request.ProductId,
                    PriceWhenAdded = request.CurrentPrice,
                    AddedAt = DateTime.UtcNow
                });
                wishlist.UpdatedAt = DateTime.UtcNow;
            }

            return wishlist;
        }

        public async Task<Wishlist> RemoveItemAsync(Guid customerId, Guid productId)
        {
            var wishlist = await GetOrCreateWishlistAsync(customerId);
            var item = wishlist.Items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                wishlist.Items.Remove(item);
                wishlist.UpdatedAt = DateTime.UtcNow;
            }

            return wishlist;
        }

        public async Task<Wishlist> GetWishlistAsync(Guid customerId)
        {
            return await GetOrCreateWishlistAsync(customerId);
        }
    }

    public class QuoteService : IQuoteService
    {
        private readonly Dictionary<Guid, Quote> _quotes = new();
        private readonly Dictionary<Guid, List<Guid>> _customerQuotes = new();

        public Task<Quote> RequestQuoteAsync(Guid customerId, RequestQuoteRequest request)
        {
            var quoteId = Guid.NewGuid();
            var quote = new Quote
            {
                QuoteId = quoteId,
                CustomerId = customerId,
                StoreId = request.StoreId,
                LineItems = request.LineItems.Select(li => new QuoteLineItem
                {
                    QuoteLineItemId = Guid.NewGuid(),
                    ProductId = li.ProductId,
                    Quantity = li.Quantity,
                    RequestedPrice = li.RequestedPrice
                }).ToList(),
                Status = "Requested",
                RequestedAt = DateTime.UtcNow,
                ValidUntil = DateTime.UtcNow.AddDays(7)
            };

            _quotes[quoteId] = quote;

            if (!_customerQuotes.ContainsKey(customerId))
                _customerQuotes[customerId] = new List<Guid>();

            _customerQuotes[customerId].Add(quoteId);

            return Task.FromResult(quote);
        }

        public Task<Quote> GetQuoteAsync(Guid quoteId)
        {
            return _quotes.TryGetValue(quoteId, out var quote)
                ? Task.FromResult(quote)
                : Task.FromException<Quote>(new KeyNotFoundException("Quote not found"));
        }

        public Task<Quote> ProvideQuoteAsync(Guid quoteId, ProvideQuoteRequest request)
        {
            if (!_quotes.TryGetValue(quoteId, out var quote))
                return Task.FromException<Quote>(new KeyNotFoundException());

            foreach (var providedItem in request.LineItems)
            {
                var lineItem = quote.LineItems.FirstOrDefault(li => li.QuoteLineItemId == providedItem.QuoteLineItemId);
                if (lineItem != null)
                {
                    lineItem.QuotedPrice = providedItem.QuotedPrice;
                }
            }

            quote.QuotedTotalPrice = quote.LineItems.Sum(li => li.Total);
            quote.Status = "Quoted";
            quote.QuotedAt = DateTime.UtcNow;

            return Task.FromResult(quote);
        }

        public Task<Quote> AcceptQuoteAsync(Guid quoteId)
        {
            if (!_quotes.TryGetValue(quoteId, out var quote))
                return Task.FromException<Quote>(new KeyNotFoundException());

            if (quote.Status != "Quoted")
                return Task.FromException<Quote>(
                    new InvalidOperationException("Only quoted quotes can be accepted"));

            quote.Status = "Accepted";
            return Task.FromResult(quote);
        }

        public Task<Quote> RejectQuoteAsync(Guid quoteId, string reason)
        {
            if (!_quotes.TryGetValue(quoteId, out var quote))
                return Task.FromException<Quote>(new KeyNotFoundException());

            quote.Status = "Rejected";
            return Task.FromResult(quote);
        }

        public Task<IEnumerable<Quote>> GetCustomerQuotesAsync(Guid customerId)
        {
            if (!_customerQuotes.TryGetValue(customerId, out var quoteIds))
                return Task.FromResult((IEnumerable<Quote>)new List<Quote>());

            var quotes = new List<Quote>();
            foreach (var quoteId in quoteIds)
            {
                if (_quotes.TryGetValue(quoteId, out var quote))
                    quotes.Add(quote);
            }

            return Task.FromResult((IEnumerable<Quote>)quotes);
        }
    }
}
