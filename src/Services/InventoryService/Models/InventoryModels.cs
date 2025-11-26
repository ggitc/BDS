using System;

namespace ECommerceApp.Services.InventoryService.Models
{
    public class Store
    {
        public Guid StoreId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
    }

    public class Inventory
    {
        public Guid InventoryId { get; set; }
        public Guid ProductId { get; set; }
        public Guid StoreId { get; set; }
        public int AvailableQuantity { get; set; }
        public int ReservedQuantity { get; set; }
        public int TotalQuantity => AvailableQuantity + ReservedQuantity;
        public decimal Price { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class StorePrice
    {
        public Guid StorePriceId { get; set; }
        public Guid StoreId { get; set; }
        public Guid ProductId { get; set; }
        public decimal Price { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveUntil { get; set; }
    }

    public class CreateStoreRequest
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
    }

    public class CreateInventoryRequest
    {
        public Guid ProductId { get; set; }
        public Guid StoreId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }

    public class UpdateInventoryRequest
    {
        public int Quantity { get; set; }
    }

    public class SetStorePriceRequest
    {
        public Guid ProductId { get; set; }
        public decimal Price { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveUntil { get; set; }
    }
}
