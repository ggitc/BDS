using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ECommerceApp.Services.NotificationService.Models;
using ECommerceApp.Services.NotificationService.Services;
using ECommerceApp.Shared.Infrastructure.Models;
using ECommerceApp.Shared.Infrastructure.EventBus;
using ECommerceApp.Shared.Events;

namespace ECommerceApp.Services.NotificationService.Controllers
{
    [ApiController]
    [Route("api/notifications")]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _notificationService;
        private readonly IEventPublisher _eventPublisher;

        public NotificationsController(INotificationService notificationService, IEventPublisher eventPublisher)
        {
            _notificationService = notificationService;
            _eventPublisher = eventPublisher;
        }

        [HttpPost("send")]
        public async Task<ActionResult<ApiResponse<Notification>>> SendNotification([FromBody] SendNotificationRequest request)
        {
            try
            {
                var notification = await _notificationService.SendNotificationAsync(request);

                if (notification.Status == "Sent")
                {
                    var notificationSentEvent = new NotificationSentEvent
                    {
                        NotificationId = notification.NotificationId,
                        CustomerId = notification.CustomerId,
                        Channel = notification.Channel,
                        SentAt = notification.SentAt.Value
                    };

                    await _eventPublisher.PublishAsync(notificationSentEvent);
                }
                else if (notification.Status == "Failed")
                {
                    var notificationFailedEvent = new NotificationFailedEvent
                    {
                        NotificationId = notification.NotificationId,
                        CustomerId = notification.CustomerId,
                        Channel = notification.Channel,
                        FailureReason = notification.FailureReason
                    };

                    await _eventPublisher.PublishAsync(notificationFailedEvent);
                }

                return CreatedAtAction(nameof(GetNotification), new { notificationId = notification.NotificationId },
                    ApiResponse<Notification>.Ok(notification));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<Notification>.Error(ex.Message));
            }
        }

        [HttpGet("{notificationId}")]
        public async Task<ActionResult<ApiResponse<Notification>>> GetNotification(Guid notificationId)
        {
            try
            {
                var notification = await _notificationService.GetNotificationAsync(notificationId);
                return Ok(ApiResponse<Notification>.Ok(notification));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<Notification>.Error("Notification not found"));
            }
        }

        [HttpGet("customers/{customerId}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<Notification>>>> GetCustomerNotifications(Guid customerId)
        {
            try
            {
                var notifications = await _notificationService.GetCustomerNotificationsAsync(customerId);
                return Ok(ApiResponse<IEnumerable<Notification>>.Ok(notifications));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<IEnumerable<Notification>>.Error(ex.Message));
            }
        }

        [HttpGet("pending")]
        public async Task<ActionResult<ApiResponse<IEnumerable<Notification>>>> GetPendingNotifications()
        {
            try
            {
                var notifications = await _notificationService.GetPendingNotificationsAsync();
                return Ok(ApiResponse<IEnumerable<Notification>>.Ok(notifications));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<IEnumerable<Notification>>.Error(ex.Message));
            }
        }
    }
}
