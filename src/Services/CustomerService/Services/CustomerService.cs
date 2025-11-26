using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ECommerceApp.Services.CustomerService.Models;

namespace ECommerceApp.Services.CustomerService.Services
{
    public interface ICustomerService
    {
        Task<Customer> CreateCustomerAsync(CreateCustomerRequest request);
        Task<Customer> GetCustomerAsync(Guid customerId);
        Task<Customer> UpdateCustomerAsync(Guid customerId, UpdateCustomerRequest request);
        Task<CustomerPreferences> GetPreferencesAsync(Guid customerId);
        Task<CustomerPreferences> UpdatePreferencesAsync(Guid customerId, UpdatePreferencesRequest request);
        Task DeleteCustomerAsync(Guid customerId);
        Task<bool> CustomerExistsAsync(Guid customerId);
    }

    public class CustomerService : ICustomerService
    {
        private readonly Dictionary<Guid, Customer> _customers = new();
        private readonly Dictionary<Guid, CustomerPreferences> _preferences = new();

        public Task<Customer> CreateCustomerAsync(CreateCustomerRequest request)
        {
            var customerId = Guid.NewGuid();
            var customer = new Customer
            {
                CustomerId = customerId,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                PhoneNumber = request.PhoneNumber,
                RegisteredAt = DateTime.UtcNow,
                Preferences = new CustomerPreferences
                {
                    PreferencesId = Guid.NewGuid(),
                    CustomerId = customerId,
                    UpdatedAt = DateTime.UtcNow
                }
            };

            _customers[customerId] = customer;
            _preferences[customerId] = customer.Preferences;
            return Task.FromResult(customer);
        }

        public Task<Customer> GetCustomerAsync(Guid customerId)
        {
            return _customers.TryGetValue(customerId, out var customer)
                ? Task.FromResult(customer)
                : Task.FromException<Customer>(new KeyNotFoundException($"Customer {customerId} not found"));
        }

        public Task<Customer> UpdateCustomerAsync(Guid customerId, UpdateCustomerRequest request)
        {
            if (!_customers.TryGetValue(customerId, out var customer))
                return Task.FromException<Customer>(new KeyNotFoundException());

            customer.FirstName = request.FirstName;
            customer.LastName = request.LastName;
            customer.PhoneNumber = request.PhoneNumber;
            customer.LastUpdatedAt = DateTime.UtcNow;

            return Task.FromResult(customer);
        }

        public Task<CustomerPreferences> GetPreferencesAsync(Guid customerId)
        {
            return _preferences.TryGetValue(customerId, out var prefs)
                ? Task.FromResult(prefs)
                : Task.FromException<CustomerPreferences>(new KeyNotFoundException());
        }

        public Task<CustomerPreferences> UpdatePreferencesAsync(Guid customerId, UpdatePreferencesRequest request)
        {
            if (!_preferences.TryGetValue(customerId, out var prefs))
                return Task.FromException<CustomerPreferences>(new KeyNotFoundException());

            prefs.ReceiveNotifications = request.ReceiveNotifications;
            prefs.ReceiveOffers = request.ReceiveOffers;
            prefs.ReceiveProductUpdates = request.ReceiveProductUpdates;
            prefs.UpdatedAt = DateTime.UtcNow;

            return Task.FromResult(prefs);
        }

        public Task DeleteCustomerAsync(Guid customerId)
        {
            if (_customers.TryGetValue(customerId, out var customer))
            {
                customer.IsActive = false;
            }
            return Task.CompletedTask;
        }

        public Task<bool> CustomerExistsAsync(Guid customerId)
        {
            return Task.FromResult(_customers.ContainsKey(customerId));
        }
    }
}
