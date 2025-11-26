using System;
using System.Collections.Generic;

namespace ECommerceApp.Services.QuoteWishlistService.Models
{
    public class Wishlist
    {
        public Guid WishlistId { get; set; }
        public Guid CustomerId { get; set; }
        public List<WishlistItem> Items { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class WishlistItem
    {
        public Guid WishlistItemId { get; set; }
        public Guid ProductId { get; set; }
        public decimal PriceWhenAdded { get; set; }
        public DateTime AddedAt { get; set; }
    }

    public class Quote
    {
        public Guid QuoteId { get; set; }
        public Guid CustomerId { get; set; }
        public Guid StoreId { get; set; }
        public List<QuoteLineItem> LineItems { get; set; } = new();
        public decimal QuotedTotalPrice { get; set; }
        public string Status { get; set; } // Requested, Quoted, Accepted, Rejected, Expired
        public DateTime RequestedAt { get; set; }
        public DateTime? QuotedAt { get; set; }
        public DateTime? ValidUntil { get; set; }
    }

    public class QuoteLineItem
    {
        public Guid QuoteLineItemId { get; set; }
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal RequestedPrice { get; set; }
        public decimal? QuotedPrice { get; set; }
        public decimal Total => (QuotedPrice ?? RequestedPrice) * Quantity;
    }

    public class AddToWishlistRequest
    {
        public Guid ProductId { get; set; }
        public decimal CurrentPrice { get; set; }
    }

    public class RequestQuoteRequest
    {
        public Guid StoreId { get; set; }
        public List<QuoteRequestLineItem> LineItems { get; set; }
    }

    public class QuoteRequestLineItem
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal RequestedPrice { get; set; }
    }

    public class ProvideQuoteRequest
    {
        public List<ProvidedQuoteLineItem> LineItems { get; set; }
    }

    public class ProvidedQuoteLineItem
    {
        public Guid QuoteLineItemId { get; set; }
        public decimal QuotedPrice { get; set; }
    }
}
