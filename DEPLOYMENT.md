# Deployment Guide - Notification Service

## Prerequisites

- Docker và Docker Compose
- .NET 8 SDK (cho development)
- MongoDB, Redis, Elasticsearch, Kafka (hoặc sử dụng Docker Compose)

## Quick Start với Docker Compose

### 1. Clone repository và điều hướng đến thư mục

```bash
cd notification-service
```

### 2. Cấu hình môi trường

Copy file `.env.example` thành `.env` và cập nhật các giá trị:

```bash
cp .env.example .env
```

### 3. Cấu hình Firebase (Optional)

Nếu sử dụng Firebase notifications, đặt file credentials JSON vào thư mục gốc:

```bash
# Đặt file firebase-credentials.json vào thư mục src/NotificationService.API/
```

### 4. Khởi chạy tất cả services

```bash
# Windows PowerShell
.\run.ps1

# Linux/Mac
chmod +x run.sh
./run.sh
```

Hoặc sử dụng Docker Compose trực tiếp:

```bash
docker-compose up -d
```

### 5. Kiểm tra health

```bash
curl http://localhost:5000/health
```

## Endpoints

| Service | URL | Description |
|---------|-----|-------------|
| API | http://localhost:5000 | REST API |
| Swagger UI | http://localhost:5000/swagger | API Documentation |
| SignalR Hub | http://localhost:5000/notificationHub | WebSocket Hub |
| Health Check | http://localhost:5000/health | Service Health |
| Metrics | http://localhost:5000/metrics | Prometheus Metrics |
| Prometheus | http://localhost:9090 | Prometheus UI |
| Elasticsearch | http://localhost:9200 | Elasticsearch |
| MongoDB | localhost:27017 | MongoDB |
| Redis | localhost:6379 | Redis |
| Kafka | localhost:9092 | Kafka Broker |

## API Examples

### Send Notification

```bash
curl -X POST http://localhost:5000/api/notifications \
  -H "Content-Type: application/json" \
  -d '{
    "type": 1,
    "channel": 1,
    "userId": "user123",
    "deviceToken": "firebase-device-token",
    "title": "Test Notification",
    "body": "This is a test notification",
    "data": {
      "key": "value"
    }
  }'
```

### Get Notifications

```bash
curl http://localhost:5000/api/notifications?pageNumber=1&pageSize=20
```

### Get Notification by ID

```bash
curl http://localhost:5000/api/notifications/{id}
```

### Retry Failed Notification

```bash
curl -X POST http://localhost:5000/api/notifications/{id}/retry
```

### Get Statistics

```bash
curl http://localhost:5000/api/notifications/statistics
```

## SignalR Client Example

```javascript
const connection = new signalR.HubConnectionBuilder()
    .withUrl("http://localhost:5000/notificationHub?userId=user123")
    .build();

connection.on("ReceiveNotification", (notification) => {
    console.log("Received notification:", notification);
});

await connection.start();
```

## Kafka Message Format

Send messages to Kafka topic `notifications`:

```json
{
  "type": 1,
  "userId": "user123",
  "email": "user@example.com",
  "phoneNumber": "+1234567890",
  "deviceToken": "firebase-token",
  "title": "Notification Title",
  "body": "Notification Body",
  "data": {
    "customKey": "customValue"
  },
  "metadata": {
    "source": "payment-service"
  }
}
```

## Monitoring

### Prometheus Queries

```promql
# Total notifications sent
sum(rate(http_requests_total[5m]))

# Failed notifications
sum(rate(http_requests_total{status="failed"}[5m]))

# Response time
histogram_quantile(0.95, rate(http_request_duration_seconds_bucket[5m]))
```

### Elasticsearch Logs

Access logs at: http://localhost:9200/notification-logs-*/_search

## Troubleshooting

### View logs

```bash
docker-compose logs -f notification-service
```

### Restart specific service

```bash
docker-compose restart notification-service
```

### Stop all services

```bash
docker-compose down
```

### Clean up volumes

```bash
docker-compose down -v
```

## Production Deployment

### 1. Build Docker image

```bash
docker build -t notification-service:latest .
```

### 2. Push to registry

```bash
docker tag notification-service:latest your-registry/notification-service:latest
docker push your-registry/notification-service:latest
```

### 3. Deploy to Kubernetes (example)

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: notification-service
spec:
  replicas: 3
  template:
    spec:
      containers:
      - name: notification-service
        image: your-registry/notification-service:latest
        ports:
        - containerPort: 80
        env:
        - name: MongoDb__ConnectionString
          valueFrom:
            secretKeyRef:
              name: notification-secrets
              key: mongo-connection
```

## Configuration

Tất cả cấu hình có thể được override qua environment variables:

```bash
MongoDb__ConnectionString=mongodb://mongodb:27017
MongoDb__DatabaseName=notification_service
Redis__ConnectionString=redis:6379
Kafka__BootstrapServers=kafka:9092
Kafka__Topic=notifications
```

## Security Considerations

1. **Không commit credentials**: Sử dụng secrets management
2. **Enable HTTPS**: Cấu hình SSL certificates cho production
3. **API Authentication**: Thêm authentication middleware
4. **Rate Limiting**: Implement rate limiting cho APIs
5. **Network Security**: Sử dụng VPC/network policies

## Performance Tuning

1. **MongoDB Indexes**: Đã tạo sẵn indexes cho queries
2. **Redis Caching**: Channel settings được cache trong Redis
3. **Kafka Partitions**: Cấu hình partitions cho horizontal scaling
4. **Connection Pooling**: Sử dụng connection pooling cho database
