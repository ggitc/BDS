using System;

namespace ECommerceApp.Shared.Events
{
    public class CustomerRegisteredEvent : DomainEvent
    {
        public Guid CustomerId { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
    }

    public class CustomerProfileUpdatedEvent : DomainEvent
    {
        public Guid CustomerId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
    }

    public class CustomerPreferencesUpdatedEvent : DomainEvent
    {
        public Guid CustomerId { get; set; }
        public bool ReceiveNotifications { get; set; }
        public bool ReceiveOffers { get; set; }
        public bool ReceiveProductUpdates { get; set; }
    }
}
