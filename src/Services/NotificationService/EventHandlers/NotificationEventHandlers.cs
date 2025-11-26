using System.Threading.Tasks;
using ECommerceApp.Services.NotificationService.Models;
using ECommerceApp.Services.NotificationService.Services;
using ECommerceApp.Shared.Events;
using ECommerceApp.Shared.Infrastructure.EventBus;

namespace ECommerceApp.Services.NotificationService.EventHandlers
{
    /// <summary>
    /// Handles order-related events and sends appropriate notifications to customers
    /// </summary>
    public class OrderEventHandler : 
        IEventHandler<OrderCreatedEvent>,
        IEventHandler<OrderConfirmedEvent>,
        IEventHandler<OrderShippedEvent>,
        IEventHandler<OrderDeliveredEvent>
    {
        private readonly INotificationService _notificationService;

        public OrderEventHandler(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public async Task HandleAsync(OrderCreatedEvent domainEvent)
        {
            var request = new SendNotificationRequest
            {
                CustomerId = domainEvent.CustomerId,
                NotificationType = "Order",
                Title = "Order Confirmation",
                Message = $"Your order {domainEvent.OrderId} has been created with total amount ${domainEvent.TotalAmount:F2}",
                Channels = new[] { "Email", "SMS" }
            };

            await _notificationService.SendNotificationAsync(request);
        }

        public async Task HandleAsync(OrderConfirmedEvent domainEvent)
        {
            var request = new SendNotificationRequest
            {
                CustomerId = domainEvent.CustomerId,
                NotificationType = "Order",
                Title = "Order Confirmed",
                Message = $"Your order {domainEvent.OrderId} has been confirmed and is being prepared for shipment",
                Channels = new[] { "Email" }
            };

            await _notificationService.SendNotificationAsync(request);
        }

        public async Task HandleAsync(OrderShippedEvent domainEvent)
        {
            var request = new SendNotificationRequest
            {
                CustomerId = domainEvent.CustomerId,
                NotificationType = "Order",
                Title = "Order Shipped",
                Message = $"Your order {domainEvent.OrderId} has been shipped! Tracking number: {domainEvent.TrackingNumber}",
                Channels = new[] { "Email", "SMS" }
            };

            await _notificationService.SendNotificationAsync(request);
        }

        public async Task HandleAsync(OrderDeliveredEvent domainEvent)
        {
            var request = new SendNotificationRequest
            {
                CustomerId = domainEvent.CustomerId,
                NotificationType = "Order",
                Title = "Order Delivered",
                Message = $"Your order {domainEvent.OrderId} has been delivered successfully!",
                Channels = new[] { "Email", "SMS" }
            };

            await _notificationService.SendNotificationAsync(request);
        }

        public string GetSubscriptionName() => "OrderEventHandler";
    }

    /// <summary>
    /// Handles pricing-related events and notifies customers of price changes
    /// </summary>
    public class PricingEventHandler : IEventHandler<ProductPricingUpdatedEvent>
    {
        private readonly INotificationService _notificationService;

        public PricingEventHandler(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public async Task HandleAsync(ProductPricingUpdatedEvent domainEvent)
        {
            var priceChange = domainEvent.NewPrice - domainEvent.OldPrice;
            var message = priceChange < 0
                ? $"Good news! Product {domainEvent.ProductId} price has been reduced from ${domainEvent.OldPrice:F2} to ${domainEvent.NewPrice:F2}"
                : $"Product {domainEvent.ProductId} price has been updated to ${domainEvent.NewPrice:F2}";

            var request = new SendNotificationRequest
            {
                CustomerId = new System.Guid(), // This would come from wishlist or cart
                NotificationType = "Pricing",
                Title = "Price Update",
                Message = message,
                Channels = new[] { "Email" }
            };

            await _notificationService.SendNotificationAsync(request);
        }

        public string GetSubscriptionName() => "PricingEventHandler";
    }

    /// <summary>
    /// Handles payment-related events
    /// </summary>
    public class PaymentEventHandler :
        IEventHandler<PaymentProcessedEvent>,
        IEventHandler<PaymentFailedEvent>
    {
        private readonly INotificationService _notificationService;

        public PaymentEventHandler(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public async Task HandleAsync(PaymentProcessedEvent domainEvent)
        {
            var request = new SendNotificationRequest
            {
                CustomerId = domainEvent.CustomerId,
                NotificationType = "Order",
                Title = "Payment Successful",
                Message = $"Payment of ${domainEvent.Amount:F2} for order {domainEvent.OrderId} has been processed successfully",
                Channels = new[] { "Email" }
            };

            await _notificationService.SendNotificationAsync(request);
        }

        public async Task HandleAsync(PaymentFailedEvent domainEvent)
        {
            var request = new SendNotificationRequest
            {
                CustomerId = domainEvent.CustomerId,
                NotificationType = "Order",
                Title = "Payment Failed",
                Message = $"Payment for order {domainEvent.OrderId} failed: {domainEvent.FailureReason}. Please try again.",
                Channels = new[] { "Email", "SMS" }
            };

            await _notificationService.SendNotificationAsync(request);
        }

        public string GetSubscriptionName() => "PaymentEventHandler";
    }
}
