using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ECommerceApp.Services.PaymentService.Models;

namespace ECommerceApp.Services.PaymentService.Services
{
    public interface IPaymentService
    {
        Task<Payment> InitiatePaymentAsync(InitiatePaymentRequest request);
        Task<Payment> ProcessPaymentAsync(Guid paymentId, ProcessPaymentRequest request);
        Task<Payment> GetPaymentAsync(Guid paymentId);
        Task<IEnumerable<Payment>> GetPaymentsByOrderAsync(Guid orderId);
        Task<Refund> InitiateRefundAsync(Guid paymentId, InitiateRefundRequest request);
        Task<Refund> GetRefundAsync(Guid refundId);
    }

    public class PaymentService : IPaymentService
    {
        private readonly Dictionary<Guid, Payment> _payments = new();
        private readonly Dictionary<Guid, Refund> _refunds = new();
        private readonly Dictionary<Guid, List<Guid>> _orderPayments = new();

        public Task<Payment> InitiatePaymentAsync(InitiatePaymentRequest request)
        {
            var paymentId = Guid.NewGuid();
            var payment = new Payment
            {
                PaymentId = paymentId,
                OrderId = request.OrderId,
                CustomerId = request.CustomerId,
                Amount = request.Amount,
                PaymentMethod = request.PaymentMethod,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            _payments[paymentId] = payment;

            if (!_orderPayments.ContainsKey(request.OrderId))
                _orderPayments[request.OrderId] = new List<Guid>();

            _orderPayments[request.OrderId].Add(paymentId);

            return Task.FromResult(payment);
        }

        public Task<Payment> ProcessPaymentAsync(Guid paymentId, ProcessPaymentRequest request)
        {
            if (!_payments.TryGetValue(paymentId, out var payment))
                return Task.FromException<Payment>(new KeyNotFoundException());

            // Simulate payment processing
            var random = new Random();
            var isSuccessful = random.Next(0, 100) > 10; // 90% success rate

            payment.Status = isSuccessful ? "Success" : "Failed";
            payment.TransactionId = Guid.NewGuid().ToString().Substring(0, 16);
            payment.ProcessedAt = DateTime.UtcNow;

            if (!isSuccessful)
                payment.FailureReason = "Card declined by issuing bank";

            return Task.FromResult(payment);
        }

        public Task<Payment> GetPaymentAsync(Guid paymentId)
        {
            return _payments.TryGetValue(paymentId, out var payment)
                ? Task.FromResult(payment)
                : Task.FromException<Payment>(new KeyNotFoundException("Payment not found"));
        }

        public Task<IEnumerable<Payment>> GetPaymentsByOrderAsync(Guid orderId)
        {
            if (!_orderPayments.TryGetValue(orderId, out var paymentIds))
                return Task.FromResult((IEnumerable<Payment>)new List<Payment>());

            var payments = new List<Payment>();
            foreach (var paymentId in paymentIds)
            {
                if (_payments.TryGetValue(paymentId, out var payment))
                    payments.Add(payment);
            }

            return Task.FromResult((IEnumerable<Payment>)payments);
        }

        public Task<Refund> InitiateRefundAsync(Guid paymentId, InitiateRefundRequest request)
        {
            if (!_payments.TryGetValue(paymentId, out var payment))
                return Task.FromException<Refund>(new KeyNotFoundException("Payment not found"));

            if (payment.Status != "Success")
                return Task.FromException<Refund>(
                    new InvalidOperationException("Can only refund successful payments"));

            var refundId = Guid.NewGuid();
            var refund = new Refund
            {
                RefundId = refundId,
                PaymentId = paymentId,
                OrderId = payment.OrderId,
                CustomerId = payment.CustomerId,
                RefundAmount = request.RefundAmount,
                Reason = request.Reason,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            _refunds[refundId] = refund;

            // Simulate refund processing
            refund.Status = "Processed";
            refund.ProcessedAt = DateTime.UtcNow;
            payment.Status = "Refunded";

            return Task.FromResult(refund);
        }

        public Task<Refund> GetRefundAsync(Guid refundId)
        {
            return _refunds.TryGetValue(refundId, out var refund)
                ? Task.FromResult(refund)
                : Task.FromException<Refund>(new KeyNotFoundException("Refund not found"));
        }
    }
}
