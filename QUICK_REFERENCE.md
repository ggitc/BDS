# Quick Reference Guide

## Service Ports & URLs

| Service | Port | Swagger | Base URL |
|---------|------|---------|----------|
| Customer | 5001 | http://localhost:5001/swagger | http://localhost:5001 |
| Catalog | 5002 | http://localhost:5002/swagger | http://localhost:5002 |
| Inventory | 5003 | http://localhost:5003/swagger | http://localhost:5003 |
| Cart | 5004 | http://localhost:5004/swagger | http://localhost:5004 |
| Payment | 5005 | http://localhost:5005/swagger | http://localhost:5005 |
| Notification | 5006 | http://localhost:5006/swagger | http://localhost:5006 |
| Quote/Wishlist | 5007 | http://localhost:5007/swagger | http://localhost:5007 |

## Core Endpoints

### Customers
```
POST   /api/customers                          Create customer
GET    /api/customers/{id}                     Get customer
PUT    /api/customers/{id}                     Update customer
DELETE /api/customers/{id}                     Delete customer
GET    /api/customers/{id}/preferences         Get preferences
PUT    /api/customers/{id}/preferences         Update preferences
```

### Products & Brands
```
POST   /api/brands                             Create brand
GET    /api/brands/{id}                        Get brand
GET    /api/brands                             List brands
POST   /api/products                           Create product
GET    /api/products/{id}                      Get product
GET    /api/products                           List products
PUT    /api/products/{id}                      Update product
DELETE /api/products/{id}                      Delete product
```

### Inventory & Stores
```
POST   /api/stores                             Create store
GET    /api/stores/{id}                        Get store
GET    /api/stores                             List stores
POST   /api/inventory                          Create inventory
GET    /api/inventory/{id}                     Get inventory
PUT    /api/inventory/{id}                     Update inventory
POST   /api/inventory/{id}/reserve             Reserve stock
POST   /api/inventory/{id}/release             Release stock
POST   /api/inventory/stores/{storeId}/pricing Set store price
GET    /api/inventory/stores/{storeId}/products/{productId}/price Get price
```

### Cart & Checkout
```
POST   /api/carts/customers/{customerId}      Create cart
GET    /api/carts/{cartId}                     Get cart
GET    /api/carts/customers/{customerId}      Get customer cart
POST   /api/carts/{cartId}/items               Add item
DELETE /api/carts/{cartId}/items/{productId}  Remove item
DELETE /api/carts/{cartId}                     Clear cart
POST   /api/carts/{cartId}/checkout            Checkout
```

### Payments
```
POST   /api/payments/initiate                  Initiate payment
POST   /api/payments/{id}/process              Process payment
GET    /api/payments/{id}                      Get payment
GET    /api/payments/orders/{orderId}          Get order payments
POST   /api/payments/{id}/refund               Refund payment
GET    /api/payments/refunds/{refundId}        Get refund
```

### Notifications
```
POST   /api/notifications/send                 Send notification
GET    /api/notifications/{id}                 Get notification
GET    /api/notifications/customers/{id}      Get customer notifications
GET    /api/notifications/pending              Get pending notifications
```

### Wishlist & Quotes
```
GET    /api/wishlists/customers/{id}          Get wishlist
POST   /api/wishlists/customers/{id}/items    Add to wishlist
DELETE /api/wishlists/customers/{id}/items/{productId} Remove from wishlist
POST   /api/quotes/request                     Request quote
GET    /api/quotes/{id}                        Get quote
POST   /api/quotes/{id}/provide                Provide quote
POST   /api/quotes/{id}/accept                 Accept quote
POST   /api/quotes/{id}/reject                 Reject quote
GET    /api/quotes/customers/{id}             Get customer quotes
```

## Docker Commands

```powershell
# Build all services
docker-compose build

# Start all services
docker-compose up

# Start in background
docker-compose up -d

# Stop services
docker-compose down

# View logs
docker-compose logs -f service-name

# Rebuild and restart
docker-compose up --build

# Clean everything
docker-compose down -v
```

## Sample Request/Response

### Create Customer
**Request:**
```http
POST /api/customers HTTP/1.1
Host: localhost:5001
Content-Type: application/json

{
  "email": "customer@example.com",
  "firstName": "John",
  "lastName": "Doe",
  "phoneNumber": "+1-555-0123"
}
```

**Response:**
```json
{
  "success": true,
  "data": {
    "customerId": "12345678-1234-1234-1234-123456789012",
    "email": "customer@example.com",
    "firstName": "John",
    "lastName": "Doe",
    "phoneNumber": "+1-555-0123",
    "registeredAt": "2025-01-15T10:30:00Z",
    "isActive": true,
    "preferences": {
      "preferencesId": "87654321-4321-4321-4321-210987654321",
      "customerId": "12345678-1234-1234-1234-123456789012",
      "receiveNotifications": true,
      "receiveOffers": true,
      "receiveProductUpdates": true,
      "updatedAt": "2025-01-15T10:30:00Z"
    }
  },
  "message": null,
  "timestamp": "2025-01-15T10:30:00Z"
}
```

## Event Types

### Order Lifecycle Events
- OrderCreatedEvent
- OrderConfirmedEvent
- OrderShippedEvent
- OrderDeliveredEvent
- OrderCancelledEvent

### Payment Events
- PaymentInitiatedEvent
- PaymentProcessedEvent
- PaymentFailedEvent
- PaymentRefundedEvent

### Inventory Events
- InventoryCreatedEvent
- StockUpdatedEvent
- StockReservedEvent
- StockReleasedEvent
- StorePricingUpdatedEvent

### Customer Events
- CustomerRegisteredEvent
- CustomerProfileUpdatedEvent
- CustomerPreferencesUpdatedEvent

### Notification Events
- OrderNotificationEvent
- ProductNotificationEvent
- PricingNotificationEvent
- OfferNotificationEvent
- NotificationSentEvent
- NotificationFailedEvent

## Configuration Guide

### appsettings.json
```json
{
  "ServiceName": "ECommerceApp-Service",
  "Services": {
    "CustomerService": "http://localhost:5001",
    "CatalogService": "http://localhost:5002",
    "InventoryService": "http://localhost:5003",
    "CartService": "http://localhost:5004",
    "PaymentService": "http://localhost:5005",
    "NotificationService": "http://localhost:5006",
    "QuoteWishlistService": "http://localhost:5007"
  },
  "RabbitMQ": {
    "HostName": "localhost",
    "Port": 5672,
    "UserName": "guest",
    "Password": "guest"
  },
  "Cors": {
    "AllowedOrigins": ["http://localhost:3000"],
    "AllowedMethods": ["GET", "POST", "PUT", "DELETE"],
    "AllowedHeaders": ["*"]
  }
}
```

## Environment Variables

```bash
# Service Configuration
ASPNETCORE_ENVIRONMENT=Development
ASPNETCORE_URLS=http://+:8080

# Database
ConnectionStrings__DefaultConnection=Server=localhost;Database=ECommerceDB;User Id=sa;Password=P@ssw0rd123!

# RabbitMQ
RabbitMQ__HostName=localhost
RabbitMQ__Port=5672
RabbitMQ__UserName=guest
RabbitMQ__Password=guest

# Logging
Logging__LogLevel__Default=Information
```

## Troubleshooting

| Issue | Solution |
|-------|----------|
| Port already in use | Change port in `ASPNETCORE_URLS` or kill process on port |
| Service won't connect | Verify service is running on correct port |
| Events not publishing | Check event publisher registration in DI |
| Database error | Verify connection string and DB is running |
| CORS error | Add origin to CORS policy in appsettings |
| Docker build fails | Run `docker system prune` to clean up |

## Performance Tips

1. **Enable Caching**
   - Cache frequently accessed products
   - Cache store prices
   - TTL: 5-60 minutes

2. **Database Optimization**
   - Add indexes on frequently queried fields
   - Use query projection (LINQ Select)
   - Implement connection pooling

3. **API Gateway**
   - Use rate limiting
   - Implement request caching
   - Add compression

4. **Horizontal Scaling**
   - Use load balancer
   - Keep services stateless
   - Use distributed session

## Useful Links

- **Swagger UI**: http://localhost:PORT/swagger
- **Health Check**: http://localhost:PORT/health
- **Ready Check**: http://localhost:PORT/ready
- **RabbitMQ Management**: http://localhost:15672

## Default Credentials

| Service | Username | Password |
|---------|----------|----------|
| RabbitMQ | guest | guest |
| SQL Server | sa | P@ssw0rd123! |

## File Locations

- **Events**: `src/Shared/Events/*.cs`
- **Services**: `src/Services/*/Services/*.cs`
- **Controllers**: `src/Services/*/Controllers/*.cs`
- **Models**: `src/Services/*/Models/*.cs`
- **Configuration**: `appsettings.json`
- **Docker**: `docker-compose.yml`
- **Kubernetes**: `k8s-deployment.yaml`

## Key Concepts

### Event-Driven Architecture
- Services publish events instead of direct calls
- Subscribers react to events asynchronously
- Enables loose coupling and high scalability

### Microservices
- Each service owns its data
- Services are independently deployable
- Services communicate via events/APIs

### Database Per Service
- Each service has its own database
- Data consistency via events
- Eventual consistency model

### Event Sourcing
- Store all changes as events
- Rebuild state from events
- Audit trail of all changes

---

**Last Updated**: November 26, 2025
**Version**: 1.0
