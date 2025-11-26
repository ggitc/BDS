using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ECommerceApp.Services.InventoryService.Models;
using ECommerceApp.Services.InventoryService.Services;
using ECommerceApp.Shared.Infrastructure.Models;
using ECommerceApp.Shared.Infrastructure.EventBus;
using ECommerceApp.Shared.Events;

namespace ECommerceApp.Services.InventoryService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StoresController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;
        private readonly IEventPublisher _eventPublisher;

        public StoresController(IInventoryService inventoryService, IEventPublisher eventPublisher)
        {
            _inventoryService = inventoryService;
            _eventPublisher = eventPublisher;
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<Store>>> CreateStore([FromBody] CreateStoreRequest request)
        {
            try
            {
                var store = await _inventoryService.CreateStoreAsync(request);

                var storeCreatedEvent = new StoreCreatedEvent
                {
                    StoreId = store.StoreId,
                    Name = store.Name,
                    Address = store.Address,
                    City = store.City,
                    Country = store.Country
                };

                await _eventPublisher.PublishAsync(storeCreatedEvent);

                return CreatedAtAction(nameof(GetStore), new { storeId = store.StoreId },
                    ApiResponse<Store>.Ok(store));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<Store>.Error(ex.Message));
            }
        }

        [HttpGet("{storeId}")]
        public async Task<ActionResult<ApiResponse<Store>>> GetStore(Guid storeId)
        {
            try
            {
                var store = await _inventoryService.GetStoreAsync(storeId);
                return Ok(ApiResponse<Store>.Ok(store));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<Store>.Error("Store not found"));
            }
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<Store>>>> GetAllStores()
        {
            var stores = await _inventoryService.GetAllStoresAsync();
            return Ok(ApiResponse<IEnumerable<Store>>.Ok(stores));
        }
    }

    [ApiController]
    [Route("api/inventory")]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;
        private readonly IEventPublisher _eventPublisher;

        public InventoryController(IInventoryService inventoryService, IEventPublisher eventPublisher)
        {
            _inventoryService = inventoryService;
            _eventPublisher = eventPublisher;
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<Inventory>>> CreateInventory([FromBody] CreateInventoryRequest request)
        {
            try
            {
                var inventory = await _inventoryService.CreateInventoryAsync(request);

                var inventoryCreatedEvent = new InventoryCreatedEvent
                {
                    InventoryId = inventory.InventoryId,
                    ProductId = inventory.ProductId,
                    StoreId = inventory.StoreId,
                    Quantity = inventory.AvailableQuantity,
                    Price = inventory.Price
                };

                await _eventPublisher.PublishAsync(inventoryCreatedEvent);

                return CreatedAtAction(nameof(GetInventory), new { inventoryId = inventory.InventoryId },
                    ApiResponse<Inventory>.Ok(inventory));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<Inventory>.Error(ex.Message));
            }
        }

        [HttpGet("{inventoryId}")]
        public async Task<ActionResult<ApiResponse<Inventory>>> GetInventory(Guid inventoryId)
        {
            try
            {
                var inventory = await _inventoryService.GetInventoryAsync(inventoryId);
                return Ok(ApiResponse<Inventory>.Ok(inventory));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<Inventory>.Error("Inventory not found"));
            }
        }

        [HttpPut("{inventoryId}")]
        public async Task<ActionResult<ApiResponse<Inventory>>> UpdateInventory(
            Guid inventoryId, [FromBody] UpdateInventoryRequest request)
        {
            try
            {
                var inventory = await _inventoryService.UpdateInventoryAsync(inventoryId, request);

                var stockUpdatedEvent = new StockUpdatedEvent
                {
                    InventoryId = inventory.InventoryId,
                    ProductId = inventory.ProductId,
                    StoreId = inventory.StoreId,
                    NewQuantity = inventory.AvailableQuantity
                };

                await _eventPublisher.PublishAsync(stockUpdatedEvent);

                return Ok(ApiResponse<Inventory>.Ok(inventory));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<Inventory>.Error("Inventory not found"));
            }
        }

        [HttpPost("{inventoryId}/reserve")]
        public async Task<ActionResult<ApiResponse>> ReserveStock(Guid inventoryId, [FromQuery] int quantity)
        {
            try
            {
                var success = await _inventoryService.ReserveStockAsync(inventoryId, quantity);
                if (!success)
                    return BadRequest(ApiResponse.Error("Insufficient stock"));

                var inventory = await _inventoryService.GetInventoryAsync(inventoryId);
                var stockReservedEvent = new StockReservedEvent
                {
                    InventoryId = inventory.InventoryId,
                    ProductId = inventory.ProductId,
                    StoreId = inventory.StoreId,
                    ReservedQuantity = quantity
                };

                await _eventPublisher.PublishAsync(stockReservedEvent);

                return Ok(ApiResponse.Ok("Stock reserved successfully"));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse.Error("Inventory not found"));
            }
        }

        [HttpPost("{inventoryId}/release")]
        public async Task<ActionResult<ApiResponse>> ReleaseStock(Guid inventoryId, [FromQuery] int quantity)
        {
            try
            {
                var success = await _inventoryService.ReleaseStockAsync(inventoryId, quantity);
                if (!success)
                    return BadRequest(ApiResponse.Error("Cannot release stock"));

                var inventory = await _inventoryService.GetInventoryAsync(inventoryId);
                var stockReleasedEvent = new StockReleasedEvent
                {
                    InventoryId = inventory.InventoryId,
                    ProductId = inventory.ProductId,
                    StoreId = inventory.StoreId,
                    ReleasedQuantity = quantity
                };

                await _eventPublisher.PublishAsync(stockReleasedEvent);

                return Ok(ApiResponse.Ok("Stock released successfully"));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse.Error("Inventory not found"));
            }
        }

        [HttpPost("stores/{storeId}/pricing")]
        public async Task<ActionResult<ApiResponse<StorePrice>>> SetStorePrice(
            Guid storeId, [FromBody] SetStorePriceRequest request)
        {
            try
            {
                var storePrice = await _inventoryService.SetStorePriceAsync(storeId, request);

                var pricingUpdatedEvent = new StorePricingUpdatedEvent
                {
                    StoreId = storeId,
                    ProductId = request.ProductId,
                    Price = request.Price,
                    EffectiveFrom = request.EffectiveFrom,
                    EffectiveUntil = request.EffectiveUntil
                };

                await _eventPublisher.PublishAsync(pricingUpdatedEvent);

                return Ok(ApiResponse<StorePrice>.Ok(storePrice));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<StorePrice>.Error(ex.Message));
            }
        }

        [HttpGet("stores/{storeId}/products/{productId}/price")]
        public async Task<ActionResult<ApiResponse<decimal>>> GetProductPrice(Guid storeId, Guid productId)
        {
            try
            {
                var price = await _inventoryService.GetProductPriceAsync(productId, storeId);
                return Ok(ApiResponse<decimal>.Ok(price));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<decimal>.Error("Product price not found"));
            }
        }
    }
}
