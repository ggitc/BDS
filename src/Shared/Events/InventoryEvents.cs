using System;

namespace ECommerceApp.Shared.Events
{
    public class InventoryCreatedEvent : DomainEvent
    {
        public Guid InventoryId { get; set; }
        public Guid ProductId { get; set; }
        public Guid StoreId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }

    public class StockUpdatedEvent : DomainEvent
    {
        public Guid InventoryId { get; set; }
        public Guid ProductId { get; set; }
        public Guid StoreId { get; set; }
        public int OldQuantity { get; set; }
        public int NewQuantity { get; set; }
    }

    public class StockReservedEvent : DomainEvent
    {
        public Guid InventoryId { get; set; }
        public Guid ProductId { get; set; }
        public Guid StoreId { get; set; }
        public int ReservedQuantity { get; set; }
        public Guid OrderId { get; set; }
    }

    public class StockReleasedEvent : DomainEvent
    {
        public Guid InventoryId { get; set; }
        public Guid ProductId { get; set; }
        public Guid StoreId { get; set; }
        public int ReleasedQuantity { get; set; }
        public Guid OrderId { get; set; }
    }

    public class StorePricingUpdatedEvent : DomainEvent
    {
        public Guid StoreId { get; set; }
        public Guid ProductId { get; set; }
        public decimal Price { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveUntil { get; set; }
    }

    public class StoreCreatedEvent : DomainEvent
    {
        public Guid StoreId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
    }
}
