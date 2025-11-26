using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ECommerceApp.Services.PaymentService.Models;
using ECommerceApp.Services.PaymentService.Services;
using ECommerceApp.Shared.Infrastructure.Models;
using ECommerceApp.Shared.Infrastructure.EventBus;
using ECommerceApp.Shared.Events;

namespace ECommerceApp.Services.PaymentService.Controllers
{
    [ApiController]
    [Route("api/payments")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly IEventPublisher _eventPublisher;

        public PaymentsController(IPaymentService paymentService, IEventPublisher eventPublisher)
        {
            _paymentService = paymentService;
            _eventPublisher = eventPublisher;
        }

        [HttpPost("initiate")]
        public async Task<ActionResult<ApiResponse<Payment>>> InitiatePayment([FromBody] InitiatePaymentRequest request)
        {
            try
            {
                var payment = await _paymentService.InitiatePaymentAsync(request);

                var paymentInitiatedEvent = new PaymentInitiatedEvent
                {
                    PaymentId = payment.PaymentId,
                    OrderId = payment.OrderId,
                    CustomerId = payment.CustomerId,
                    Amount = payment.Amount,
                    PaymentMethod = payment.PaymentMethod
                };

                await _eventPublisher.PublishAsync(paymentInitiatedEvent);

                return CreatedAtAction(nameof(GetPayment), new { paymentId = payment.PaymentId },
                    ApiResponse<Payment>.Ok(payment));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<Payment>.Error(ex.Message));
            }
        }

        [HttpPost("{paymentId}/process")]
        public async Task<ActionResult<ApiResponse<Payment>>> ProcessPayment(
            Guid paymentId, [FromBody] ProcessPaymentRequest request)
        {
            try
            {
                var payment = await _paymentService.ProcessPaymentAsync(paymentId, request);

                if (payment.Status == "Success")
                {
                    var paymentProcessedEvent = new PaymentProcessedEvent
                    {
                        PaymentId = payment.PaymentId,
                        OrderId = payment.OrderId,
                        CustomerId = payment.CustomerId,
                        Amount = payment.Amount,
                        TransactionId = payment.TransactionId,
                        Status = payment.Status
                    };

                    await _eventPublisher.PublishAsync(paymentProcessedEvent);
                }
                else
                {
                    var paymentFailedEvent = new PaymentFailedEvent
                    {
                        PaymentId = payment.PaymentId,
                        OrderId = payment.OrderId,
                        CustomerId = payment.CustomerId,
                        Amount = payment.Amount,
                        FailureReason = payment.FailureReason
                    };

                    await _eventPublisher.PublishAsync(paymentFailedEvent);
                }

                return Ok(ApiResponse<Payment>.Ok(payment));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<Payment>.Error("Payment not found"));
            }
        }

        [HttpGet("{paymentId}")]
        public async Task<ActionResult<ApiResponse<Payment>>> GetPayment(Guid paymentId)
        {
            try
            {
                var payment = await _paymentService.GetPaymentAsync(paymentId);
                return Ok(ApiResponse<Payment>.Ok(payment));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<Payment>.Error("Payment not found"));
            }
        }

        [HttpGet("orders/{orderId}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<Payment>>>> GetOrderPayments(Guid orderId)
        {
            try
            {
                var payments = await _paymentService.GetPaymentsByOrderAsync(orderId);
                return Ok(ApiResponse<IEnumerable<Payment>>.Ok(payments));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<IEnumerable<Payment>>.Error(ex.Message));
            }
        }

        [HttpPost("{paymentId}/refund")]
        public async Task<ActionResult<ApiResponse<Refund>>> InitiateRefund(
            Guid paymentId, [FromBody] InitiateRefundRequest request)
        {
            try
            {
                var refund = await _paymentService.InitiateRefundAsync(paymentId, request);

                var paymentRefundedEvent = new PaymentRefundedEvent
                {
                    PaymentId = paymentId,
                    OrderId = refund.OrderId,
                    CustomerId = refund.CustomerId,
                    RefundAmount = refund.RefundAmount,
                    Reason = refund.Reason
                };

                await _eventPublisher.PublishAsync(paymentRefundedEvent);

                return Ok(ApiResponse<Refund>.Ok(refund));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<Refund>.Error("Payment not found"));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<Refund>.Error(ex.Message));
            }
        }

        [HttpGet("refunds/{refundId}")]
        public async Task<ActionResult<ApiResponse<Refund>>> GetRefund(Guid refundId)
        {
            try
            {
                var refund = await _paymentService.GetRefundAsync(refundId);
                return Ok(ApiResponse<Refund>.Ok(refund));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<Refund>.Error("Refund not found"));
            }
        }
    }
}
