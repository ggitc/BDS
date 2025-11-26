using System;

namespace ECommerceApp.Services.NotificationService.Models
{
    public class Notification
    {
        public Guid NotificationId { get; set; }
        public Guid CustomerId { get; set; }
        public string NotificationType { get; set; } // Order, Product, Pricing, Offer
        public string Title { get; set; }
        public string Message { get; set; }
        public string Channel { get; set; } // Email, SMS, Push
        public string Status { get; set; } // Pending, Sent, Failed
        public DateTime ScheduledFor { get; set; }
        public DateTime? SentAt { get; set; }
        public string FailureReason { get; set; }
    }

    public class NotificationTemplate
    {
        public Guid TemplateId { get; set; }
        public string NotificationType { get; set; }
        public string Channel { get; set; }
        public string Subject { get; set; }
        public string BodyTemplate { get; set; }
    }

    public class SendNotificationRequest
    {
        public Guid CustomerId { get; set; }
        public string NotificationType { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string[] Channels { get; set; } // Email, SMS, Push
        public DateTime? ScheduledFor { get; set; }
    }
}
