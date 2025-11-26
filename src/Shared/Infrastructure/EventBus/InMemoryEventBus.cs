using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ECommerceApp.Shared.Events;
using ECommerceApp.Shared.Infrastructure.EventBus;

namespace ECommerceApp.Shared.Infrastructure.RabbitMQ
{
    /// <summary>
    /// In-memory event bus implementation for demonstration.
    /// In production, replace with RabbitMQ or Azure Service Bus
    /// </summary>
    public class InMemoryEventBus : IEventPublisher, IEventSubscriber
    {
        private readonly Dictionary<Type, List<Delegate>> _subscribers = new();

        public Task PublishAsync<T>(T domainEvent) where T : DomainEvent
        {
            var eventType = typeof(T);
            if (_subscribers.TryGetValue(eventType, out var handlers))
            {
                foreach (var handler in handlers)
                {
                    if (handler is Func<T, Task> taskHandler)
                    {
                        _ = taskHandler(domainEvent); // Fire and forget for demo
                    }
                }
            }

            return Task.CompletedTask;
        }

        public Task PublishBatchAsync<T>(params T[] domainEvents) where T : DomainEvent
        {
            var tasks = new List<Task>();
            foreach (var domainEvent in domainEvents)
            {
                tasks.Add(PublishAsync(domainEvent));
            }

            return Task.WhenAll(tasks);
        }

        public Task SubscribeAsync<T>(IEventHandler<T> handler) where T : DomainEvent
        {
            var eventType = typeof(T);
            if (!_subscribers.ContainsKey(eventType))
                _subscribers[eventType] = new List<Delegate>();

            Func<T, Task> taskHandler = async (T @event) =>
            {
                await handler.HandleAsync(@event);
            };

            _subscribers[eventType].Add(taskHandler);

            return Task.CompletedTask;
        }
    }
}
