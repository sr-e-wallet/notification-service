# Notification Service

Ứng dụng Notification Service được xây dựng theo kiến trúc Domain-Driven Design (DDD) với .NET 8.

## Kiến trúc

- **Domain Layer**: Entities, Value Objects, Domain Events, Repository Interfaces
- **Application Layer**: Commands, Queries, Handlers (MediatR), DTOs, Application Services
- **Infrastructure Layer**: Repository Implementations, External Services (Redis, MongoDB, Elasticsearch, Kafka, Firebase, Email, SMS)
- **API Layer**: Controllers, SignalR Hubs, Middleware

## Công nghệ sử dụng

- .NET 8
- SignalR (Real-time notifications)
- MongoDB (Database)
- Redis (Caching & Channel Settings)
- Elasticsearch (Centralized Logging)
- Kafka (Message Queue)
- Prometheus (Monitoring)
- Docker & Docker Compose

## Design Patterns

- Domain-Driven Design (DDD)
- Mediator Pattern (MediatR)
- Repository Pattern
- Unit of Work Pattern
- Factory Pattern
- Strategy Pattern

## Tính năng chính

1. **Quản lý kênh thông báo**: Firebase, Email, SMS, WebSocket (SignalR)
2. **Xử lý message từ Kafka**: Phân loại và gửi qua kênh tương ứng
3. **Tracking trạng thái**: Theo dõi lifecycle của message (Pending → Sent → Failed → Retry)
4. **API Reports**: Báo cáo, thống kê, tracking real-time
5. **Retry mechanism**: Tự động retry message thất bại
6. **Health checks**: Monitoring service health
7. **Centralized logging**: Elasticsearch
8. **Metrics**: Prometheus

## Cấu trúc dự án

```
notification-service/
├── src/
│   ├── NotificationService.Domain/
│   ├── NotificationService.Application/
│   ├── NotificationService.Infrastructure/
│   └── NotificationService.API/
├── docker-compose.yml
└── README.md
```

## Chạy ứng dụng

### Với Docker Compose

```bash
docker-compose up -d
```

### Endpoints

- API: http://localhost:5000
- SignalR Hub: http://localhost:5000/notificationHub
- Health Check: http://localhost:5000/health
- Prometheus Metrics: http://localhost:5000/metrics

## Environment Variables

Xem file `.env.example` để biết các biến môi trường cần thiết.
