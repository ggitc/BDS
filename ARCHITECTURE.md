# Architecture Overview

## Microservices Architecture Diagram

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                              API Gateway / Load Balancer                      │
└────────┬────────────────────────────────────────────────────────────────────┘
         │
    ┌────┴────────────────────────────────────────────────────────────────────────┐
    │                                                                              │
    │   ┌──────────────┐  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐  │
    │   │  Customer    │  │   Catalog    │  │  Inventory   │  │     Cart     │  │
    │   │   Service    │  │   Service    │  │   Service    │  │   Service    │  │
    │   │  (5001)      │  │   (5002)     │  │   (5003)     │  │   (5004)     │  │
    │   └──────────────┘  └──────────────┘  └──────────────┘  └──────────────┘  │
    │                                                                              │
    │   ┌──────────────┐  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐  │
    │   │   Payment    │  │ Notification │  │Quote &       │  │  Order       │  │
    │   │   Service    │  │   Service    │  │Wishlist      │  │  Service     │  │
    │   │  (5005)      │  │   (5006)     │  │(5007)        │  │  (TBD)       │  │
    │   └──────────────┘  └──────────────┘  └──────────────┘  └──────────────┘  │
    │                                                                              │
    └────────────────────────┬────────────────────────────────────────────────────┘
                             │
                    ┌────────▼────────┐
                    │  Event Bus      │
                    │  (RabbitMQ/In   │
                    │   Memory)       │
                    └────────┬────────┘
                             │
         ┌───────────────────┼───────────────────┐
         │                   │                   │
    ┌────▼────┐         ┌────▼────┐         ┌────▼────┐
    │   SQL   │         │  Redis  │         │ Message │
    │ Server  │         │ Cache   │         │ Broker  │
    └─────────┘         └─────────┘         └─────────┘
```

## Service Relationships

### Customer Service
- **Consumes**: No events (entry point)
- **Produces**: CustomerRegisteredEvent, CustomerProfileUpdatedEvent, CustomerPreferencesUpdatedEvent
- **Dependencies**: None

### Catalog Service
- **Consumes**: No events
- **Produces**: ProductCreatedEvent, ProductUpdatedEvent, BrandCreatedEvent, ProductPricingUpdatedEvent
- **Dependencies**: None

### Inventory Service
- **Consumes**: No events (can listen to product events for validation)
- **Produces**: StockUpdatedEvent, StockReservedEvent, StockReleasedEvent, StorePricingUpdatedEvent, StoreCreatedEvent
- **Dependencies**: None

### Cart Service
- **Consumes**: No events initially
- **Produces**: CartCreatedEvent, CartItemAddedEvent, CartItemRemovedEvent, CartClearedEvent, CheckoutInitiatedEvent
- **Dependencies**: Inventory Service (to verify prices)

### Payment Service
- **Consumes**: CheckoutInitiatedEvent (indirect)
- **Produces**: PaymentInitiatedEvent, PaymentProcessedEvent, PaymentFailedEvent, PaymentRefundedEvent
- **Dependencies**: None

### Notification Service
- **Consumes**: ALL events (Order, Payment, Product, Inventory, etc.)
- **Produces**: NotificationSentEvent, NotificationFailedEvent
- **Dependencies**: All services (event listeners)

### Quote & Wishlist Service
- **Consumes**: ProductPricingUpdatedEvent (to notify customers)
- **Produces**: WishlistItemAddedEvent, WishlistItemRemovedEvent, QuoteRequestedEvent, QuoteProvidedEvent, QuoteAcceptedEvent, QuoteRejectedEvent
- **Dependencies**: None

## Event Flow Examples

### New Customer Registration
```
Customer Service → CustomerRegisteredEvent → [Notification Service, Other Services]
```

### Product Purchase Flow
```
1. Customer adds product → CartItemAddedEvent
2. Customer initiates checkout → CheckoutInitiatedEvent
3. Payment Service processes → PaymentProcessedEvent or PaymentFailedEvent
4. Inventory Service reserves stock → StockReservedEvent
5. Order Service creates order → OrderCreatedEvent
6. Notification Service sends notifications → NotificationSentEvent
```

### Price Update Flow
```
Catalog/Inventory → ProductPricingUpdatedEvent → [
    Notification Service (sends notifications),
    Quote Service (updates quotes),
    Wishlist Service (notifies customers)
]
```

## Technology Stack

### Backend
- **.NET 8** - Latest framework
- **ASP.NET Core** - Web API framework
- **Entity Framework Core** - ORM
- **RabbitMQ / Azure Service Bus** - Message broker
- **Serilog** - Logging

### Database
- **SQL Server** - Primary data store
- **PostgreSQL** - Alternative (each service can choose)
- **MongoDB** - Document store option for specific services

### Caching & In-Memory
- **Redis** - Distributed cache
- **In-Memory Cache** - Local caching

### Infrastructure
- **Docker** - Containerization
- **Kubernetes** - Orchestration
- **nginx** - API Gateway (alternative: AWS API Gateway, Azure APIM)

### Development Tools
- **Visual Studio 2022** - IDE
- **Swagger/OpenAPI** - API documentation
- **Postman** - API testing

## Deployment Strategy

### Development
- Docker Compose with in-memory event bus
- Local SQL Server or Docker SQL Server
- RabbitMQ in Docker (optional)

### Staging
- Kubernetes cluster
- Managed database
- Cloud message broker
- Load balancer

### Production
- Multi-region Kubernetes
- Database replication
- High-availability message broker
- CDN for static content
- Monitoring and alerting

## Scalability Considerations

1. **Horizontal Scaling**
   - Each service can scale independently
   - Load balancing across instances
   - Database connection pooling

2. **Vertical Scaling**
   - Increase resource allocation
   - Optimize queries and indexes
   - Cache optimization

3. **Event Bus Scalability**
   - RabbitMQ clustering
   - Message queuing and batching
   - Dead letter queues

4. **Data Layer Scaling**
   - Database sharding
   - Read replicas
   - CQRS pattern

## Security Considerations

1. **API Gateway**
   - Rate limiting
   - Request validation
   - API key management

2. **Service-to-Service Communication**
   - mTLS
   - Service authentication
   - Authorization policies

3. **Data Security**
   - Encryption at rest
   - Encryption in transit
   - PII protection

4. **Event Security**
   - Message encryption
   - Event authentication
   - Audit logging

## Monitoring & Observability

1. **Logging**
   - Centralized log aggregation (ELK Stack, Application Insights)
   - Structured logging
   - Log levels and filtering

2. **Tracing**
   - Distributed tracing (Jaeger, Application Insights)
   - Request correlation IDs
   - Service dependency mapping

3. **Metrics**
   - Performance metrics
   - Business metrics
   - Infrastructure metrics

4. **Alerting**
   - Health checks
   - SLA monitoring
   - Anomaly detection
