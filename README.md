# E-Commerce Microservices Architecture

A comprehensive event-driven microservice architecture for a modern e-commerce platform built with .NET 8.

## Project Structure

### Services

1. **Customer Service** (Port 5001)
   - Customer registration and profile management
   - Customer preferences
   - User authentication integration point

2. **Catalog Service** (Port 5002)
   - Product management
   - Brand management
   - Product categories and attributes

3. **Inventory Service** (Port 5003)
   - Store management
   - Stock management per store
   - Store-specific pricing
   - Stock reservation and release

4. **Cart Service** (Port 5004)
   - Shopping cart management
   - Checkout process
   - Order creation

5. **Payment Service** (Port 5005)
   - Payment processing
   - Payment method management
   - Refund handling

6. **Notification Service** (Port 5006)
   - Order notifications
   - Product notifications
   - Pricing update notifications
   - Offer notifications
   - Multi-channel support (Email, SMS, Push)

7. **Quote & Wishlist Service** (Port 5007)
   - Customer wishlists
   - Quote requests for products
   - Quote management and acceptance

## Event-Driven Architecture

### Core Events

#### Customer Events
- `CustomerRegisteredEvent`
- `CustomerProfileUpdatedEvent`
- `CustomerPreferencesUpdatedEvent`

#### Catalog Events
- `ProductCreatedEvent`
- `ProductUpdatedEvent`
- `BrandCreatedEvent`
- `ProductPricingUpdatedEvent`

#### Inventory Events
- `InventoryCreatedEvent`
- `StockUpdatedEvent`
- `StockReservedEvent`
- `StockReleasedEvent`
- `StorePricingUpdatedEvent`
- `StoreCreatedEvent`

#### Cart & Checkout Events
- `CartCreatedEvent`
- `CartItemAddedEvent`
- `CartItemRemovedEvent`
- `CartClearedEvent`
- `CheckoutInitiatedEvent`

#### Order Events
- `OrderCreatedEvent`
- `OrderConfirmedEvent`
- `OrderShippedEvent`
- `OrderDeliveredEvent`
- `OrderCancelledEvent`

#### Payment Events
- `PaymentInitiatedEvent`
- `PaymentProcessedEvent`
- `PaymentFailedEvent`
- `PaymentRefundedEvent`

#### Quote & Wishlist Events
- `WishlistItemAddedEvent`
- `WishlistItemRemovedEvent`
- `QuoteRequestedEvent`
- `QuoteProvidedEvent`
- `QuoteAcceptedEvent`
- `QuoteRejectedEvent`

#### Notification Events
- `OrderNotificationEvent`
- `ProductNotificationEvent`
- `PricingNotificationEvent`
- `OfferNotificationEvent`
- `NotificationSentEvent`
- `NotificationFailedEvent`

## Technologies

- **.NET 8** - Latest framework version
- **ASP.NET Core** - Web framework
- **Entity Framework Core** - ORM (can be integrated)
- **MediatR** - CQRS pattern (optional)
- **RabbitMQ** / **Azure Service Bus** - Event messaging
- **Swagger/OpenAPI** - API documentation
- **Serilog** - Structured logging
- **Docker** - Containerization

## Getting Started

### Prerequisites
- .NET 8 SDK
- Docker Desktop (optional)
- RabbitMQ (optional, using in-memory event bus by default)

### Running Individual Services

Each service can be run independently:

```powershell
# Customer Service
cd src/Services/CustomerService
dotnet run --urls "http://localhost:5001"

# Catalog Service
cd src/Services/CatalogService
dotnet run --urls "http://localhost:5002"

# Inventory Service
cd src/Services/InventoryService
dotnet run --urls "http://localhost:5003"

# Cart Service
cd src/Services/CartService
dotnet run --urls "http://localhost:5004"

# Payment Service
cd src/Services/PaymentService
dotnet run --urls "http://localhost:5005"

# Notification Service
cd src/Services/NotificationService
dotnet run --urls "http://localhost:5006"

# Quote & Wishlist Service
cd src/Services/QuoteWishlistService
dotnet run --urls "http://localhost:5007"
```

### Running with Docker

```bash
# Build all services
docker-compose build

# Start all services
docker-compose up
```

## API Endpoints

### Customer Service
- `POST /api/customers` - Create customer
- `GET /api/customers/{customerId}` - Get customer
- `PUT /api/customers/{customerId}` - Update customer
- `GET /api/customers/{customerId}/preferences` - Get preferences
- `PUT /api/customers/{customerId}/preferences` - Update preferences
- `DELETE /api/customers/{customerId}` - Delete customer

### Catalog Service
- `POST /api/brands` - Create brand
- `GET /api/brands/{brandId}` - Get brand
- `GET /api/brands` - Get all brands
- `POST /api/products` - Create product
- `GET /api/products/{productId}` - Get product
- `GET /api/products` - Get all products
- `PUT /api/products/{productId}` - Update product
- `DELETE /api/products/{productId}` - Delete product

### Inventory Service
- `POST /api/stores` - Create store
- `GET /api/stores/{storeId}` - Get store
- `GET /api/stores` - Get all stores
- `POST /api/inventory` - Create inventory
- `GET /api/inventory/{inventoryId}` - Get inventory
- `PUT /api/inventory/{inventoryId}` - Update inventory
- `POST /api/inventory/{inventoryId}/reserve` - Reserve stock
- `POST /api/inventory/{inventoryId}/release` - Release stock
- `POST /api/inventory/stores/{storeId}/pricing` - Set store price
- `GET /api/inventory/stores/{storeId}/products/{productId}/price` - Get product price

### Cart Service
- `POST /api/carts/customers/{customerId}` - Create cart
- `GET /api/carts/{cartId}` - Get cart
- `GET /api/carts/customers/{customerId}` - Get customer cart
- `POST /api/carts/{cartId}/items` - Add to cart
- `DELETE /api/carts/{cartId}/items/{productId}` - Remove from cart
- `DELETE /api/carts/{cartId}` - Clear cart
- `POST /api/carts/{cartId}/checkout` - Checkout

### Payment Service
- `POST /api/payments/initiate` - Initiate payment
- `POST /api/payments/{paymentId}/process` - Process payment
- `GET /api/payments/{paymentId}` - Get payment
- `GET /api/payments/orders/{orderId}` - Get order payments
- `POST /api/payments/{paymentId}/refund` - Refund payment
- `GET /api/payments/refunds/{refundId}` - Get refund

### Notification Service
- `POST /api/notifications/send` - Send notification
- `GET /api/notifications/{notificationId}` - Get notification
- `GET /api/notifications/customers/{customerId}` - Get customer notifications
- `GET /api/notifications/pending` - Get pending notifications

### Quote & Wishlist Service
- `GET /api/wishlists/customers/{customerId}` - Get wishlist
- `POST /api/wishlists/customers/{customerId}/items` - Add to wishlist
- `DELETE /api/wishlists/customers/{customerId}/items/{productId}` - Remove from wishlist
- `POST /api/quotes/request` - Request quote
- `GET /api/quotes/{quoteId}` - Get quote
- `POST /api/quotes/{quoteId}/provide` - Provide quote
- `POST /api/quotes/{quoteId}/accept` - Accept quote
- `POST /api/quotes/{quoteId}/reject` - Reject quote
- `GET /api/quotes/customers/{customerId}` - Get customer quotes

## Event Flow Examples

### Order Processing Flow
1. Customer adds items to cart → `CartItemAddedEvent`
2. Customer checkout → `CheckoutInitiatedEvent`
3. Payment initiated → `PaymentInitiatedEvent`
4. Payment processed → `PaymentProcessedEvent` or `PaymentFailedEvent`
5. Order created → `OrderCreatedEvent`
6. Stock reserved → `StockReservedEvent`
7. Order confirmed → `OrderConfirmedEvent`
8. Notifications sent for order confirmation

### Price Update Flow
1. Store manager updates product price → `StorePricingUpdatedEvent`
2. Notification service sends pricing notifications to customers
3. Customers on wishlist receive price notifications

## Shared Libraries

### Events
- Base `DomainEvent` class for all events
- Specific event classes for each domain

### Infrastructure
- `IEventPublisher` - Event publishing interface
- `IEventSubscriber` - Event subscription interface
- `IEventHandler<T>` - Event handler interface
- `InMemoryEventBus` - Default in-memory implementation
- API response models
- Pagination utilities
- Custom exceptions

## Configuration

### Event Bus Configuration
By default, the system uses an in-memory event bus. To use RabbitMQ:

1. Install RabbitMQ
2. Update `appsettings.json` with RabbitMQ connection details
3. Implement `RabbitMQEventBus` (template provided)
4. Update dependency injection in service startup

### Database Configuration
Each service can use its own database (Database per Service pattern):
- SQL Server
- PostgreSQL
- MongoDB (for document-based services)

## Scalability Considerations

- **Horizontal scaling**: Each service can be scaled independently
- **Load balancing**: Use Kubernetes or Docker Swarm
- **Caching**: Add Redis for frequently accessed data
- **Database replication**: Implement read replicas for high-traffic services
- **Message queue**: Ensure message broker redundancy
- **API Gateway**: Add rate limiting and throttling

## Future Enhancements

- [ ] Authentication & Authorization (JWT)
- [ ] Distributed Tracing (Jaeger/Application Insights)
- [ ] Circuit Breaker Pattern (Polly)
- [ ] Service Mesh (Istio/Linkerd)
- [ ] Advanced Caching strategies
- [ ] Database persistence (EF Core setup)
- [ ] Unit and Integration tests
- [ ] API versioning strategy
- [ ] GraphQL support
- [ ] Real-time notifications (SignalR)

## License

This project is provided as a demonstration of modern microservice architecture patterns.

## Support

For questions or issues, please refer to the documentation or contact the development team.
