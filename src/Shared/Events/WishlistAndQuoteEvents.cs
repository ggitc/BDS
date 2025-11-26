using System;
using System.Collections.Generic;

namespace ECommerceApp.Shared.Events
{
    public class WishlistItemAddedEvent : DomainEvent
    {
        public Guid WishlistId { get; set; }
        public Guid CustomerId { get; set; }
        public Guid ProductId { get; set; }
        public decimal CurrentPrice { get; set; }
    }

    public class WishlistItemRemovedEvent : DomainEvent
    {
        public Guid WishlistId { get; set; }
        public Guid CustomerId { get; set; }
        public Guid ProductId { get; set; }
    }

    public class QuoteRequestedEvent : DomainEvent
    {
        public Guid QuoteId { get; set; }
        public Guid CustomerId { get; set; }
        public Guid StoreId { get; set; }
        public List<QuoteLineItem> LineItems { get; set; }
        public DateTime RequestedAt { get; set; }
    }

    public class QuoteLineItem
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal RequestedPrice { get; set; }
    }

    public class QuoteProvidedEvent : DomainEvent
    {
        public Guid QuoteId { get; set; }
        public Guid CustomerId { get; set; }
        public decimal QuotedPrice { get; set; }
        public DateTime ValidUntil { get; set; }
    }

    public class QuoteAcceptedEvent : DomainEvent
    {
        public Guid QuoteId { get; set; }
        public Guid OrderId { get; set; }
        public Guid CustomerId { get; set; }
        public DateTime AcceptedAt { get; set; }
    }

    public class QuoteRejectedEvent : DomainEvent
    {
        public Guid QuoteId { get; set; }
        public Guid CustomerId { get; set; }
        public string Reason { get; set; }
    }
}
