# Kiến trúc Notification Service

## Tổng quan

Notification Service được xây dựng theo Domain-Driven Design (DDD) với kiến trúc phân lớp rõ ràng, đảm bảo tính module hóa, dễ bảo trì và mở rộng.

## Kiến trúc tổng thể

```
┌─────────────────────────────────────────────────────────────┐
│                        API Layer                            │
│  (Controllers, SignalR Hubs, Middleware, Health Checks)     │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│                    Application Layer                        │
│     (Commands, Queries, Handlers, DTOs, Validators)         │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│                     Domain Layer                            │
│  (Entities, Value Objects, Domain Events, Repository        │
│   Interfaces, Business Rules)                               │
└─────────────────────────────────────────────────────────────┘
                            ↑
┌─────────────────────────────────────────────────────────────┐
│                  Infrastructure Layer                       │
│  (Repository Implementations, External Services,            │
│   Database, Cache, Message Queue, Notification Channels)    │
└─────────────────────────────────────────────────────────────┘
```

## Chi tiết từng Layer

### 1. Domain Layer (Core Business Logic)

**Entities:**
- `NotificationMessage`: Aggregate root - Quản lý toàn bộ lifecycle của notification
- `NotificationStatusLog`: Entity - Lưu trữ lịch sử thay đổi trạng thái
- `NotificationChannelSetting`: Entity - Cấu hình các kênh gửi thông báo

**Value Objects:**
- `NotificationContent`: Encapsulate nội dung notification (title, body, data)
- `Recipient`: Thông tin người nhận (userId, email, phone, deviceToken)

**Domain Events:**
- `NotificationCreatedEvent`
- `NotificationSentEvent`
- `NotificationFailedEvent`
- `NotificationRetryEvent`
- `NotificationStatusChangedEvent`

**Enums:**
- `NotificationStatus`: Created, Pending, Sent, Failed, Retry, Cancelled
- `NotificationChannel`: Firebase, Email, SMS, WebSocket
- `NotificationType`: System, Payment, Order, Promotion, Alert, Custom

**Repository Interfaces:**
- `INotificationMessageRepository`
- `INotificationChannelSettingRepository`

### 2. Application Layer (Use Cases)

**Commands (CQRS Write Operations):**
- `SendNotificationCommand` → `SendNotificationCommandHandler`
- `RetryNotificationCommand` → `RetryNotificationCommandHandler`

**Queries (CQRS Read Operations):**
- `GetNotificationByIdQuery` → `GetNotificationByIdQueryHandler`
- `GetNotificationsQuery` → `GetNotificationsQueryHandler`
- `GetNotificationStatisticsQuery` → `GetNotificationStatisticsQueryHandler`

**DTOs:**
- `NotificationMessageDto`
- `NotificationChannelSettingDto`
- `NotificationStatisticsDto`
- `PagedResultDto<T>`

**Validators:**
- `SendNotificationCommandValidator` (FluentValidation)

**Interfaces:**
- `INotificationSender`: Abstraction cho việc gửi notification
- `INotificationChannelSettingService`: Service quản lý cấu hình kênh

### 3. Infrastructure Layer (Technical Implementation)

**Repositories:**
- `NotificationMessageRepository`: MongoDB implementation
- `NotificationChannelSettingRepository`: MongoDB implementation

**Notification Channels (Strategy Pattern):**
- `INotificationChannel`: Interface chung
- `FirebaseNotificationChannel`: Gửi qua Firebase Cloud Messaging
- `EmailNotificationChannel`: Gửi qua SMTP (MailKit)
- `SmsNotificationChannel`: Gửi qua SMS provider (Twilio)
- `SignalRNotificationService`: Real-time notifications qua SignalR

**Services:**
- `NotificationSender`: Orchestrate việc gửi notification qua các channels
- `NotificationChannelSettingService`: Quản lý cấu hình với Redis cache
- `KafkaConsumerService`: Background service consume messages từ Kafka

**External Integrations:**
- MongoDB: Primary database
- Redis: Caching channel settings
- Kafka: Message queue
- Elasticsearch: Centralized logging
- Firebase: Push notifications
- SMTP Server: Email notifications
- SMS Provider: SMS notifications

### 4. API Layer (Presentation)

**Controllers:**
- `NotificationsController`: REST API endpoints
  - POST /api/notifications - Send notification
  - GET /api/notifications/{id} - Get by ID
  - GET /api/notifications - Get paginated list
  - POST /api/notifications/{id}/retry - Retry failed notification
  - GET /api/notifications/statistics - Get statistics

**SignalR Hubs:**
- `NotificationHub`: WebSocket hub cho real-time notifications
  - Connection management
  - User grouping
  - Subscribe/Unsubscribe

**Middleware & Features:**
- Serilog request logging
- Prometheus metrics
- Health checks
- CORS
- Swagger/OpenAPI

## Design Patterns được áp dụng

### 1. Domain-Driven Design (DDD)
- Aggregate Root: NotificationMessage
- Value Objects: NotificationContent, Recipient
- Domain Events
- Repository Pattern
- Ubiquitous Language

### 2. CQRS (Command Query Responsibility Segregation)
- Commands: Write operations (SendNotification, RetryNotification)
- Queries: Read operations (GetNotifications, GetStatistics)
- Tách biệt logic đọc/ghi

### 3. Mediator Pattern
- MediatR library
- Decoupling giữa Controllers và Business Logic
- Pipeline behaviors (validation, logging, etc.)

### 4. Repository Pattern
- Abstraction cho data access
- Dependency Inversion (Domain không phụ thuộc Infrastructure)
- Unit of Work

### 5. Strategy Pattern
- `INotificationChannel` interface
- Các implementation khác nhau cho mỗi channel
- Easy to add new channels

### 6. Factory Pattern (Implicit)
- Dependency Injection container acts as factory
- Object creation được quản lý bởi DI

### 7. Observer Pattern
- Domain Events
- Event handlers
- Loosely coupled components

### 8. Dependency Injection
- Constructor injection
- Service lifetime management
- Testability

## Data Flow

### Send Notification Flow

```
1. Kafka Message → KafkaConsumerService
2. Deserialize → Create NotificationMessage Entity
3. Classify message → Determine Channel (Strategy)
4. Save to MongoDB → Repository
5. Mark as Pending → Update status
6. Send via Channel → INotificationChannel
7. Update status (Sent/Failed) → Repository
8. Log to Elasticsearch → Serilog
9. Update Prometheus metrics
10. Send to SignalR clients (if WebSocket channel)
```

### API Request Flow

```
1. HTTP Request → Controller
2. Create Command/Query
3. Validate (FluentValidation)
4. Send to Mediator
5. Handler processes
6. Repository access
7. Return DTO
8. HTTP Response
```

### Channel Setting Flow (with Caching)

```
1. Request channel setting
2. Check Redis cache → HIT? Return cached
3. MISS → Query MongoDB
4. Store in Redis (with TTL)
5. Return setting
```

## Database Schema

### MongoDB Collections

**notifications:**
```json
{
  "_id": "guid",
  "type": "NotificationType enum",
  "channel": "NotificationChannel enum",
  "recipient": {
    "userId": "string",
    "email": "string",
    "phoneNumber": "string",
    "deviceToken": "string"
  },
  "content": {
    "title": "string",
    "body": "string",
    "data": { "key": "value" }
  },
  "status": "NotificationStatus enum",
  "retryCount": "int",
  "maxRetryCount": "int",
  "scheduledAt": "DateTime?",
  "sentAt": "DateTime?",
  "errorMessage": "string?",
  "metadata": { "key": "value" },
  "statusLogs": [
    {
      "status": "enum",
      "message": "string",
      "timestamp": "DateTime"
    }
  ],
  "createdAt": "DateTime",
  "updatedAt": "DateTime?"
}
```

**channel_settings:**
```json
{
  "_id": "guid",
  "channel": "NotificationChannel enum",
  "isEnabled": "bool",
  "configuration": { "key": "value" },
  "priority": "int",
  "createdAt": "DateTime",
  "updatedAt": "DateTime?"
}
```

## Monitoring & Observability

### Metrics (Prometheus)
- Request count
- Response time
- Error rate
- Notification sent count by channel
- Notification failure count
- Retry count

### Logging (Elasticsearch)
- Structured logging with Serilog
- Request/Response logging
- Error logging with stack traces
- Business event logging
- Index pattern: `notification-logs-{yyyy-MM}`

### Health Checks
- MongoDB connectivity
- Redis connectivity
- Kafka connectivity
- Overall service health
- Endpoint: `/health`

## Scalability Considerations

### Horizontal Scaling
- Stateless API design
- Kafka consumer group for load distribution
- Redis for shared cache
- MongoDB replica sets

### Performance Optimization
- Redis caching for frequently accessed data
- MongoDB indexes on common queries
- Async/await throughout
- Background processing for notifications
- Connection pooling

### Fault Tolerance
- Retry mechanism for failed notifications
- Circuit breaker pattern (can be added)
- Health checks for dependencies
- Graceful degradation

## Security Considerations

1. **Input Validation**: FluentValidation
2. **Data Sanitization**: Prevent injection attacks
3. **Secrets Management**: Environment variables, Azure Key Vault
4. **Authentication/Authorization**: Can be added via JWT
5. **Rate Limiting**: Can be added via middleware
6. **HTTPS**: SSL/TLS encryption
7. **CORS**: Configured for allowed origins

## Testing Strategy

- **Unit Tests**: Domain logic, Handlers
- **Integration Tests**: Repository, External services
- **E2E Tests**: API endpoints
- **Load Tests**: Performance under load
- **Mocking**: Moq, NSubstitute for dependencies

## Future Enhancements

1. **Authentication & Authorization**: JWT, OAuth2
2. **Rate Limiting**: Per user/IP
3. **Notification Templates**: Template management
4. **Scheduling**: Advanced scheduling with cron
5. **Analytics Dashboard**: Real-time dashboard
6. **Notification Preferences**: User preference management
7. **Multi-tenancy**: Support multiple tenants
8. **Circuit Breaker**: Resilience patterns
9. **Dead Letter Queue**: For failed messages
10. **Webhook Support**: Callback notifications
