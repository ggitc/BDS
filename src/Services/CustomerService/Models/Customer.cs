using System;

namespace ECommerceApp.Services.CustomerService.Models
{
    public class Customer
    {
        public Guid CustomerId { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime RegisteredAt { get; set; }
        public DateTime? LastUpdatedAt { get; set; }
        public bool IsActive { get; set; } = true;
        public CustomerPreferences Preferences { get; set; }
    }

    public class CustomerPreferences
    {
        public Guid PreferencesId { get; set; }
        public Guid CustomerId { get; set; }
        public bool ReceiveNotifications { get; set; } = true;
        public bool ReceiveOffers { get; set; } = true;
        public bool ReceiveProductUpdates { get; set; } = true;
        public DateTime UpdatedAt { get; set; }
    }

    public class CreateCustomerRequest
    {
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
    }

    public class UpdateCustomerRequest
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
    }

    public class UpdatePreferencesRequest
    {
        public bool ReceiveNotifications { get; set; }
        public bool ReceiveOffers { get; set; }
        public bool ReceiveProductUpdates { get; set; }
    }
}
