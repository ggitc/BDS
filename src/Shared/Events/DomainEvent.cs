using System;

namespace ECommerceApp.Shared.Events
{
    /// <summary>
    /// Base class for all domain events in the system
    /// </summary>
    public abstract class DomainEvent
    {
        public Guid EventId { get; } = Guid.NewGuid();
        public DateTime OccurredAt { get; } = DateTime.UtcNow;
        public string EventType => GetType().Name;
        public int Version { get; set; } = 1;
        
        public override string ToString()
        {
            return $"{EventType} - {EventId} @ {OccurredAt:yyyy-MM-dd HH:mm:ss.fff}";
        }
    }
}
