using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerceApp.Services.NotificationService.Models;

namespace ECommerceApp.Services.NotificationService.Services
{
    public interface INotificationService
    {
        Task<Notification> SendNotificationAsync(SendNotificationRequest request);
        Task<Notification> GetNotificationAsync(Guid notificationId);
        Task<IEnumerable<Notification>> GetCustomerNotificationsAsync(Guid customerId);
        Task<IEnumerable<Notification>> GetPendingNotificationsAsync();
        Task<Notification> MarkAsSentAsync(Guid notificationId);
        Task<Notification> MarkAsFailedAsync(Guid notificationId, string failureReason);
    }

    public class NotificationService : INotificationService
    {
        private readonly Dictionary<Guid, Notification> _notifications = new();
        private readonly Dictionary<Guid, List<Guid>> _customerNotifications = new();

        public Task<Notification> SendNotificationAsync(SendNotificationRequest request)
        {
            var notificationId = Guid.NewGuid();
            var notification = new Notification
            {
                NotificationId = notificationId,
                CustomerId = request.CustomerId,
                NotificationType = request.NotificationType,
                Title = request.Title,
                Message = request.Message,
                Channel = string.Join(", ", request.Channels),
                Status = "Pending",
                ScheduledFor = request.ScheduledFor ?? DateTime.UtcNow
            };

            _notifications[notificationId] = notification;

            if (!_customerNotifications.ContainsKey(request.CustomerId))
                _customerNotifications[request.CustomerId] = new List<Guid>();

            _customerNotifications[request.CustomerId].Add(notificationId);

            // Simulate sending notification
            SimulateNotificationSending(notification);

            return Task.FromResult(notification);
        }

        public Task<Notification> GetNotificationAsync(Guid notificationId)
        {
            return _notifications.TryGetValue(notificationId, out var notification)
                ? Task.FromResult(notification)
                : Task.FromException<Notification>(new KeyNotFoundException("Notification not found"));
        }

        public Task<IEnumerable<Notification>> GetCustomerNotificationsAsync(Guid customerId)
        {
            if (!_customerNotifications.TryGetValue(customerId, out var notificationIds))
                return Task.FromResult((IEnumerable<Notification>)new List<Notification>());

            var notifications = new List<Notification>();
            foreach (var notificationId in notificationIds)
            {
                if (_notifications.TryGetValue(notificationId, out var notification))
                    notifications.Add(notification);
            }

            return Task.FromResult((IEnumerable<Notification>)notifications);
        }

        public Task<IEnumerable<Notification>> GetPendingNotificationsAsync()
        {
            var pending = _notifications.Values
                .Where(n => n.Status == "Pending" && n.ScheduledFor <= DateTime.UtcNow)
                .ToList();

            return Task.FromResult((IEnumerable<Notification>)pending);
        }

        public Task<Notification> MarkAsSentAsync(Guid notificationId)
        {
            if (!_notifications.TryGetValue(notificationId, out var notification))
                return Task.FromException<Notification>(new KeyNotFoundException());

            notification.Status = "Sent";
            notification.SentAt = DateTime.UtcNow;

            return Task.FromResult(notification);
        }

        public Task<Notification> MarkAsFailedAsync(Guid notificationId, string failureReason)
        {
            if (!_notifications.TryGetValue(notificationId, out var notification))
                return Task.FromException<Notification>(new KeyNotFoundException());

            notification.Status = "Failed";
            notification.FailureReason = failureReason;

            return Task.FromResult(notification);
        }

        private void SimulateNotificationSending(Notification notification)
        {
            // Simulate random success/failure
            var random = new Random();
            var isSuccessful = random.Next(0, 100) > 5; // 95% success rate

            if (isSuccessful)
            {
                notification.Status = "Sent";
                notification.SentAt = DateTime.UtcNow;
            }
            else
            {
                notification.Status = "Failed";
                notification.FailureReason = "Unable to deliver to recipient";
            }
        }
    }
}
