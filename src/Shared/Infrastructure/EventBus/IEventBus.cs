using System.Threading.Tasks;
using ECommerceApp.Shared.Events;

namespace ECommerceApp.Shared.Infrastructure.EventBus
{
    /// <summary>
    /// Interface for event publishing across the system
    /// </summary>
    public interface IEventPublisher
    {
        Task PublishAsync<T>(T domainEvent) where T : DomainEvent;
        Task PublishBatchAsync<T>(params T[] domainEvents) where T : DomainEvent;
    }

    /// <summary>
    /// Interface for subscribing to domain events
    /// </summary>
    public interface IEventSubscriber
    {
        Task SubscribeAsync<T>(IEventHandler<T> handler) where T : DomainEvent;
    }

    /// <summary>
    /// Interface for handling specific domain events
    /// </summary>
    public interface IEventHandler<T> where T : DomainEvent
    {
        Task HandleAsync(T domainEvent);
        string GetSubscriptionName();
    }
}
