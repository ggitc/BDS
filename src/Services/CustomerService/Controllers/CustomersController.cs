using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ECommerceApp.Services.CustomerService.Models;
using ECommerceApp.Services.CustomerService.Services;
using ECommerceApp.Shared.Infrastructure.Models;
using ECommerceApp.Shared.Infrastructure.EventBus;
using ECommerceApp.Shared.Events;

namespace ECommerceApp.Services.CustomerService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        private readonly IEventPublisher _eventPublisher;

        public CustomersController(ICustomerService customerService, IEventPublisher eventPublisher)
        {
            _customerService = customerService;
            _eventPublisher = eventPublisher;
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<Customer>>> CreateCustomer([FromBody] CreateCustomerRequest request)
        {
            try
            {
                var customer = await _customerService.CreateCustomerAsync(request);

                var customerRegisteredEvent = new CustomerRegisteredEvent
                {
                    CustomerId = customer.CustomerId,
                    Email = customer.Email,
                    FirstName = customer.FirstName,
                    LastName = customer.LastName,
                    PhoneNumber = customer.PhoneNumber
                };

                await _eventPublisher.PublishAsync(customerRegisteredEvent);

                return CreatedAtAction(nameof(GetCustomer), new { customerId = customer.CustomerId },
                    ApiResponse<Customer>.Ok(customer));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<Customer>.Error(ex.Message));
            }
        }

        [HttpGet("{customerId}")]
        public async Task<ActionResult<ApiResponse<Customer>>> GetCustomer(Guid customerId)
        {
            try
            {
                var customer = await _customerService.GetCustomerAsync(customerId);
                return Ok(ApiResponse<Customer>.Ok(customer));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<Customer>.Error("Customer not found"));
            }
        }

        [HttpPut("{customerId}")]
        public async Task<ActionResult<ApiResponse<Customer>>> UpdateCustomer(
            Guid customerId, [FromBody] UpdateCustomerRequest request)
        {
            try
            {
                var customer = await _customerService.UpdateCustomerAsync(customerId, request);

                var customerProfileUpdatedEvent = new CustomerProfileUpdatedEvent
                {
                    CustomerId = customer.CustomerId,
                    FirstName = customer.FirstName,
                    LastName = customer.LastName,
                    PhoneNumber = customer.PhoneNumber
                };

                await _eventPublisher.PublishAsync(customerProfileUpdatedEvent);

                return Ok(ApiResponse<Customer>.Ok(customer));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<Customer>.Error("Customer not found"));
            }
        }

        [HttpGet("{customerId}/preferences")]
        public async Task<ActionResult<ApiResponse<CustomerPreferences>>> GetPreferences(Guid customerId)
        {
            try
            {
                var preferences = await _customerService.GetPreferencesAsync(customerId);
                return Ok(ApiResponse<CustomerPreferences>.Ok(preferences));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<CustomerPreferences>.Error("Preferences not found"));
            }
        }

        [HttpPut("{customerId}/preferences")]
        public async Task<ActionResult<ApiResponse<CustomerPreferences>>> UpdatePreferences(
            Guid customerId, [FromBody] UpdatePreferencesRequest request)
        {
            try
            {
                var preferences = await _customerService.UpdatePreferencesAsync(customerId, request);

                var preferencesUpdatedEvent = new CustomerPreferencesUpdatedEvent
                {
                    CustomerId = customerId,
                    ReceiveNotifications = preferences.ReceiveNotifications,
                    ReceiveOffers = preferences.ReceiveOffers,
                    ReceiveProductUpdates = preferences.ReceiveProductUpdates
                };

                await _eventPublisher.PublishAsync(preferencesUpdatedEvent);

                return Ok(ApiResponse<CustomerPreferences>.Ok(preferences));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<CustomerPreferences>.Error("Preferences not found"));
            }
        }

        [HttpDelete("{customerId}")]
        public async Task<ActionResult<ApiResponse>> DeleteCustomer(Guid customerId)
        {
            try
            {
                await _customerService.DeleteCustomerAsync(customerId);
                return Ok(ApiResponse.Ok("Customer deleted successfully"));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse.Error("Customer not found"));
            }
        }
    }
}
