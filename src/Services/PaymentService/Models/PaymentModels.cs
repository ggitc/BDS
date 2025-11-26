using System;

namespace ECommerceApp.Services.PaymentService.Models
{
    public class Payment
    {
        public Guid PaymentId { get; set; }
        public Guid OrderId { get; set; }
        public Guid CustomerId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } // CreditCard, DebitCard, PayPal, BankTransfer
        public string Status { get; set; } // Pending, Processing, Success, Failed, Refunded
        public string TransactionId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ProcessedAt { get; set; }
        public string FailureReason { get; set; }
    }

    public class Refund
    {
        public Guid RefundId { get; set; }
        public Guid PaymentId { get; set; }
        public Guid OrderId { get; set; }
        public Guid CustomerId { get; set; }
        public decimal RefundAmount { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; } // Pending, Processed, Failed
        public DateTime CreatedAt { get; set; }
        public DateTime? ProcessedAt { get; set; }
    }

    public class InitiatePaymentRequest
    {
        public Guid OrderId { get; set; }
        public Guid CustomerId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
    }

    public class ProcessPaymentRequest
    {
        public string CardNumber { get; set; }
        public string CardholderName { get; set; }
        public string ExpiryDate { get; set; }
        public string CVV { get; set; }
    }

    public class InitiateRefundRequest
    {
        public decimal RefundAmount { get; set; }
        public string Reason { get; set; }
    }
}
