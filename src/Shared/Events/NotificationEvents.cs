using System;

namespace ECommerceApp.Shared.Events
{
    public class NotificationEvent : DomainEvent
    {
        public Guid NotificationId { get; set; }
        public Guid CustomerId { get; set; }
        public string NotificationType { get; set; } // Order, Product, Pricing, Offer
        public string Title { get; set; }
        public string Message { get; set; }
        public string Channel { get; set; } // Email, SMS, Push
        public DateTime ScheduledFor { get; set; }
    }

    public class OrderNotificationEvent : NotificationEvent
    {
        public Guid OrderId { get; set; }
        public string OrderStatus { get; set; }
    }

    public class ProductNotificationEvent : NotificationEvent
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; }
    }

    public class PricingNotificationEvent : NotificationEvent
    {
        public Guid ProductId { get; set; }
        public decimal OldPrice { get; set; }
        public decimal NewPrice { get; set; }
    }

    public class OfferNotificationEvent : NotificationEvent
    {
        public Guid OfferId { get; set; }
        public decimal DiscountPercentage { get; set; }
        public DateTime ValidUntil { get; set; }
    }

    public class NotificationSentEvent : DomainEvent
    {
        public Guid NotificationId { get; set; }
        public Guid CustomerId { get; set; }
        public string Channel { get; set; }
        public DateTime SentAt { get; set; }
    }

    public class NotificationFailedEvent : DomainEvent
    {
        public Guid NotificationId { get; set; }
        public Guid CustomerId { get; set; }
        public string Channel { get; set; }
        public string FailureReason { get; set; }
    }
}
