using System;
using System.Collections.Generic;

namespace ECommerceApp.Shared.Events
{
    public class CartCreatedEvent : DomainEvent
    {
        public Guid CartId { get; set; }
        public Guid CustomerId { get; set; }
        public Guid StoreId { get; set; }
    }

    public class CartItemAddedEvent : DomainEvent
    {
        public Guid CartId { get; set; }
        public Guid CustomerId { get; set; }
        public Guid ProductId { get; set; }
        public Guid StoreId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class CartItemRemovedEvent : DomainEvent
    {
        public Guid CartId { get; set; }
        public Guid CustomerId { get; set; }
        public Guid ProductId { get; set; }
    }

    public class CartClearedEvent : DomainEvent
    {
        public Guid CartId { get; set; }
        public Guid CustomerId { get; set; }
    }

    public class CheckoutInitiatedEvent : DomainEvent
    {
        public Guid CartId { get; set; }
        public Guid OrderId { get; set; }
        public Guid CustomerId { get; set; }
        public Guid StoreId { get; set; }
        public List<OrderLineItem> LineItems { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class OrderLineItem
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
