using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerceApp.Services.InventoryService.Models;

namespace ECommerceApp.Services.InventoryService.Services
{
    public interface IInventoryService
    {
        Task<Store> CreateStoreAsync(CreateStoreRequest request);
        Task<Store> GetStoreAsync(Guid storeId);
        Task<IEnumerable<Store>> GetAllStoresAsync();
        
        Task<Inventory> CreateInventoryAsync(CreateInventoryRequest request);
        Task<Inventory> GetInventoryAsync(Guid inventoryId);
        Task<Inventory> UpdateInventoryAsync(Guid inventoryId, UpdateInventoryRequest request);
        Task<Inventory> GetInventoryByProductAndStoreAsync(Guid productId, Guid storeId);
        Task<IEnumerable<Inventory>> GetInventoryByProductAsync(Guid productId);
        
        Task<bool> ReserveStockAsync(Guid inventoryId, int quantity);
        Task<bool> ReleaseStockAsync(Guid inventoryId, int quantity);
        Task<bool> ConfirmReservationAsync(Guid inventoryId, int quantity);
        
        Task<StorePrice> SetStorePriceAsync(Guid storeId, SetStorePriceRequest request);
        Task<StorePrice> GetStorePriceAsync(Guid storeId, Guid productId);
        Task<decimal> GetProductPriceAsync(Guid productId, Guid storeId);
    }

    public class InventoryService : IInventoryService
    {
        private readonly Dictionary<Guid, Store> _stores = new();
        private readonly Dictionary<Guid, Inventory> _inventories = new();
        private readonly Dictionary<(Guid storeId, Guid productId), StorePrice> _storePrices = new();

        public Task<Store> CreateStoreAsync(CreateStoreRequest request)
        {
            var storeId = Guid.NewGuid();
            var store = new Store
            {
                StoreId = storeId,
                Name = request.Name,
                Address = request.Address,
                City = request.City,
                Country = request.Country,
                CreatedAt = DateTime.UtcNow
            };

            _stores[storeId] = store;
            return Task.FromResult(store);
        }

        public Task<Store> GetStoreAsync(Guid storeId)
        {
            return _stores.TryGetValue(storeId, out var store)
                ? Task.FromResult(store)
                : Task.FromException<Store>(new KeyNotFoundException($"Store {storeId} not found"));
        }

        public Task<IEnumerable<Store>> GetAllStoresAsync()
        {
            return Task.FromResult(_stores.Values.AsEnumerable());
        }

        public Task<Inventory> CreateInventoryAsync(CreateInventoryRequest request)
        {
            var inventoryId = Guid.NewGuid();
            var inventory = new Inventory
            {
                InventoryId = inventoryId,
                ProductId = request.ProductId,
                StoreId = request.StoreId,
                AvailableQuantity = request.Quantity,
                ReservedQuantity = 0,
                Price = request.Price,
                UpdatedAt = DateTime.UtcNow
            };

            _inventories[inventoryId] = inventory;
            return Task.FromResult(inventory);
        }

        public Task<Inventory> GetInventoryAsync(Guid inventoryId)
        {
            return _inventories.TryGetValue(inventoryId, out var inventory)
                ? Task.FromResult(inventory)
                : Task.FromException<Inventory>(new KeyNotFoundException($"Inventory {inventoryId} not found"));
        }

        public Task<Inventory> UpdateInventoryAsync(Guid inventoryId, UpdateInventoryRequest request)
        {
            if (!_inventories.TryGetValue(inventoryId, out var inventory))
                return Task.FromException<Inventory>(new KeyNotFoundException());

            inventory.AvailableQuantity = request.Quantity;
            inventory.UpdatedAt = DateTime.UtcNow;

            return Task.FromResult(inventory);
        }

        public Task<Inventory> GetInventoryByProductAndStoreAsync(Guid productId, Guid storeId)
        {
            var inventory = _inventories.Values
                .FirstOrDefault(i => i.ProductId == productId && i.StoreId == storeId);

            return inventory != null
                ? Task.FromResult(inventory)
                : Task.FromException<Inventory>(new KeyNotFoundException("Inventory not found"));
        }

        public Task<IEnumerable<Inventory>> GetInventoryByProductAsync(Guid productId)
        {
            return Task.FromResult(
                _inventories.Values.Where(i => i.ProductId == productId).AsEnumerable()
            );
        }

        public Task<bool> ReserveStockAsync(Guid inventoryId, int quantity)
        {
            if (!_inventories.TryGetValue(inventoryId, out var inventory))
                return Task.FromResult(false);

            if (inventory.AvailableQuantity < quantity)
                return Task.FromResult(false);

            inventory.AvailableQuantity -= quantity;
            inventory.ReservedQuantity += quantity;
            inventory.UpdatedAt = DateTime.UtcNow;

            return Task.FromResult(true);
        }

        public Task<bool> ReleaseStockAsync(Guid inventoryId, int quantity)
        {
            if (!_inventories.TryGetValue(inventoryId, out var inventory))
                return Task.FromResult(false);

            if (inventory.ReservedQuantity < quantity)
                return Task.FromResult(false);

            inventory.ReservedQuantity -= quantity;
            inventory.AvailableQuantity += quantity;
            inventory.UpdatedAt = DateTime.UtcNow;

            return Task.FromResult(true);
        }

        public Task<bool> ConfirmReservationAsync(Guid inventoryId, int quantity)
        {
            if (!_inventories.TryGetValue(inventoryId, out var inventory))
                return Task.FromResult(false);

            if (inventory.ReservedQuantity < quantity)
                return Task.FromResult(false);

            inventory.ReservedQuantity -= quantity;
            inventory.UpdatedAt = DateTime.UtcNow;

            return Task.FromResult(true);
        }

        public Task<StorePrice> SetStorePriceAsync(Guid storeId, SetStorePriceRequest request)
        {
            var key = (storeId, request.ProductId);
            var storePriceId = Guid.NewGuid();
            
            var storePrice = new StorePrice
            {
                StorePriceId = storePriceId,
                StoreId = storeId,
                ProductId = request.ProductId,
                Price = request.Price,
                EffectiveFrom = request.EffectiveFrom,
                EffectiveUntil = request.EffectiveUntil
            };

            _storePrices[key] = storePrice;
            return Task.FromResult(storePrice);
        }

        public Task<StorePrice> GetStorePriceAsync(Guid storeId, Guid productId)
        {
            var key = (storeId, productId);
            return _storePrices.TryGetValue(key, out var price)
                ? Task.FromResult(price)
                : Task.FromException<StorePrice>(new KeyNotFoundException("Store price not found"));
        }

        public Task<decimal> GetProductPriceAsync(Guid productId, Guid storeId)
        {
            var key = (storeId, productId);
            if (_storePrices.TryGetValue(key, out var storePrice))
            {
                var now = DateTime.UtcNow;
                if (now >= storePrice.EffectiveFrom && 
                    (storePrice.EffectiveUntil == null || now <= storePrice.EffectiveUntil))
                {
                    return Task.FromResult(storePrice.Price);
                }
            }

            var inventory = _inventories.Values
                .FirstOrDefault(i => i.ProductId == productId && i.StoreId == storeId);

            return inventory != null
                ? Task.FromResult(inventory.Price)
                : Task.FromException<decimal>(new KeyNotFoundException("Product price not found"));
        }
    }
}
