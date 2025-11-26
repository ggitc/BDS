using System;

namespace ECommerceApp.Shared.Events
{
    public class OrderCreatedEvent : DomainEvent
    {
        public Guid OrderId { get; set; }
        public Guid CustomerId { get; set; }
        public Guid StoreId { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }
    }

    public class OrderConfirmedEvent : DomainEvent
    {
        public Guid OrderId { get; set; }
        public Guid CustomerId { get; set; }
        public Guid StoreId { get; set; }
        public DateTime ConfirmedAt { get; set; }
    }

    public class OrderShippedEvent : DomainEvent
    {
        public Guid OrderId { get; set; }
        public Guid CustomerId { get; set; }
        public string TrackingNumber { get; set; }
        public DateTime ShippedAt { get; set; }
    }

    public class OrderDeliveredEvent : DomainEvent
    {
        public Guid OrderId { get; set; }
        public Guid CustomerId { get; set; }
        public DateTime DeliveredAt { get; set; }
    }

    public class OrderCancelledEvent : DomainEvent
    {
        public Guid OrderId { get; set; }
        public Guid CustomerId { get; set; }
        public string CancellationReason { get; set; }
    }
}
