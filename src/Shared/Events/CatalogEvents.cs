using System;

namespace ECommerceApp.Shared.Events
{
    public class ProductCreatedEvent : DomainEvent
    {
        public Guid ProductId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Guid BrandId { get; set; }
        public string BrandName { get; set; }
        public decimal BasePrice { get; set; }
    }

    public class ProductUpdatedEvent : DomainEvent
    {
        public Guid ProductId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal BasePrice { get; set; }
    }

    public class BrandCreatedEvent : DomainEvent
    {
        public Guid BrandId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class ProductPricingUpdatedEvent : DomainEvent
    {
        public Guid ProductId { get; set; }
        public decimal OldPrice { get; set; }
        public decimal NewPrice { get; set; }
    }
}
