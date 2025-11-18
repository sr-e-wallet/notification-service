# API Usage Guide - Notification Service

## Base URL
```
http://localhost:5000
```

## Authentication
*(Hiện tại chưa implement authentication. Có thể thêm JWT authentication nếu cần)*

---

## REST API Endpoints

### 1. Send Notification

Gửi một notification mới.

**Endpoint:** `POST /api/notifications`

**Request Body:**
```json
{
  "type": 1,
  "channel": 1,
  "userId": "user123",
  "email": "user@example.com",
  "phoneNumber": "+84123456789",
  "deviceToken": "firebase-device-token-here",
  "title": "Payment Successful",
  "body": "Your payment of $100 has been processed successfully.",
  "data": {
    "orderId": "ORDER-123",
    "amount": "100",
    "currency": "USD"
  },
  "scheduledAt": null,
  "metadata": {
    "source": "payment-service",
    "priority": "high"
  }
}
```

**Field Descriptions:**
- `type`: NotificationType enum (1=System, 2=Payment, 3=Order, 4=Promotion, 5=Alert, 99=Custom)
- `channel`: NotificationChannel enum (1=Firebase, 2=Email, 3=SMS, 4=WebSocket)
- `userId`: ID của người nhận (required)
- `email`: Email address (required nếu channel=Email)
- `phoneNumber`: Phone number (required nếu channel=SMS)
- `deviceToken`: Firebase device token (required nếu channel=Firebase)
- `title`: Tiêu đề notification (required)
- `body`: Nội dung notification (required)
- `data`: Custom data as key-value pairs
- `scheduledAt`: Thời gian gửi theo lịch (null = gửi ngay)
- `metadata`: Metadata tùy chọn

**Response:** `201 Created`
```json
{
  "id": "notification-id-guid"
}
```

**cURL Example:**
```bash
curl -X POST http://localhost:5000/api/notifications \
  -H "Content-Type: application/json" \
  -d '{
    "type": 2,
    "channel": 1,
    "userId": "user123",
    "deviceToken": "your-firebase-token",
    "title": "Payment Successful",
    "body": "Your payment has been processed.",
    "data": {
      "orderId": "ORDER-123"
    }
  }'
```

---

### 2. Get Notification by ID

Lấy thông tin chi tiết của một notification.

**Endpoint:** `GET /api/notifications/{id}`

**Response:** `200 OK`
```json
{
  "id": "notification-id-guid",
  "type": 2,
  "channel": 1,
  "userId": "user123",
  "email": null,
  "phoneNumber": null,
  "deviceToken": "firebase-token",
  "title": "Payment Successful",
  "body": "Your payment has been processed.",
  "data": {
    "orderId": "ORDER-123"
  },
  "status": 2,
  "retryCount": 0,
  "maxRetryCount": 3,
  "scheduledAt": null,
  "sentAt": "2024-01-15T10:30:00Z",
  "errorMessage": null,
  "metadata": {},
  "createdAt": "2024-01-15T10:29:50Z",
  "updatedAt": "2024-01-15T10:30:00Z",
  "statusLogs": [
    {
      "status": 0,
      "message": "Notification created",
      "timestamp": "2024-01-15T10:29:50Z"
    },
    {
      "status": 1,
      "message": "Marked as pending for sending",
      "timestamp": "2024-01-15T10:29:51Z"
    },
    {
      "status": 2,
      "message": "Successfully sent",
      "timestamp": "2024-01-15T10:30:00Z"
    }
  ]
}
```

**Status Values:**
- 0: Created
- 1: Pending
- 2: Sent
- 3: Failed
- 4: Retry
- 5: Cancelled

**cURL Example:**
```bash
curl http://localhost:5000/api/notifications/your-notification-id
```

---

### 3. Get Notifications (Paginated)

Lấy danh sách notifications với phân trang và filter.

**Endpoint:** `GET /api/notifications`

**Query Parameters:**
- `pageNumber` (default: 1): Số trang
- `pageSize` (default: 20): Số items mỗi trang
- `status`: Filter theo status (0-5)
- `channel`: Filter theo channel (1-4)
- `fromDate`: Filter từ ngày (ISO 8601)
- `toDate`: Filter đến ngày (ISO 8601)

**Response:** `200 OK`
```json
{
  "items": [
    {
      "id": "notification-1",
      "type": 2,
      "channel": 1,
      "userId": "user123",
      "title": "Payment Successful",
      "body": "Your payment has been processed.",
      "status": 2,
      "createdAt": "2024-01-15T10:29:50Z"
    }
  ],
  "totalCount": 150,
  "pageNumber": 1,
  "pageSize": 20,
  "totalPages": 8,
  "hasPreviousPage": false,
  "hasNextPage": true
}
```

**cURL Examples:**
```bash
# Get first page
curl "http://localhost:5000/api/notifications?pageNumber=1&pageSize=20"

# Filter by status (Sent)
curl "http://localhost:5000/api/notifications?status=2"

# Filter by channel and date range
curl "http://localhost:5000/api/notifications?channel=1&fromDate=2024-01-01&toDate=2024-01-31"

# Combined filters
curl "http://localhost:5000/api/notifications?pageNumber=1&pageSize=50&status=3&channel=2"
```

---

### 4. Retry Failed Notification

Retry một notification đã failed.

**Endpoint:** `POST /api/notifications/{id}/retry`

**Response:** `200 OK`
```json
{
  "message": "Notification queued for retry"
}
```

**Error Response:** `400 Bad Request`
```json
{
  "message": "Cannot retry this notification"
}
```

**cURL Example:**
```bash
curl -X POST http://localhost:5000/api/notifications/your-notification-id/retry
```

---

### 5. Get Notification Statistics

Lấy thống kê tổng quan về notifications.

**Endpoint:** `GET /api/notifications/statistics`

**Query Parameters:**
- `fromDate`: Từ ngày (ISO 8601)
- `toDate`: Đến ngày (ISO 8601)

**Response:** `200 OK`
```json
{
  "totalNotifications": 1500,
  "sentNotifications": 1350,
  "failedNotifications": 50,
  "pendingNotifications": 100,
  "notificationsByChannel": {
    "1": 800,
    "2": 400,
    "3": 200,
    "4": 100
  },
  "notificationsByStatus": {
    "0": 20,
    "1": 100,
    "2": 1350,
    "3": 50,
    "4": 0,
    "5": 0
  },
  "notificationsByDate": {
    "2024-01-15": 150,
    "2024-01-14": 200,
    "2024-01-13": 180
  }
}
```

**cURL Examples:**
```bash
# All time statistics
curl http://localhost:5000/api/notifications/statistics

# Statistics for specific date range
curl "http://localhost:5000/api/notifications/statistics?fromDate=2024-01-01&toDate=2024-01-31"
```

---

## SignalR WebSocket API

### Connection

Connect to SignalR hub để nhận real-time notifications.

**Hub URL:** `http://localhost:5000/notificationHub`

### JavaScript Client Example

```javascript
// Install: npm install @microsoft/signalr

import * as signalR from '@microsoft/signalr';

// Create connection
const connection = new signalR.HubConnectionBuilder()
    .withUrl("http://localhost:5000/notificationHub?userId=user123")
    .withAutomaticReconnect()
    .build();

// Listen for notifications
connection.on("ReceiveNotification", (notification) => {
    console.log("Received notification:", notification);
    // Handle notification in your UI
    displayNotification(notification);
});

// Start connection
connection.start()
    .then(() => console.log("Connected to notification hub"))
    .catch(err => console.error("Connection error:", err));

// Subscribe to specific user
connection.invoke("SubscribeToUser", "user123")
    .catch(err => console.error("Subscribe error:", err));

// Unsubscribe
connection.invoke("UnsubscribeFromUser", "user123")
    .catch(err => console.error("Unsubscribe error:", err));

// Close connection when done
connection.stop();
```

### C# Client Example

```csharp
using Microsoft.AspNetCore.SignalR.Client;

var connection = new HubConnectionBuilder()
    .WithUrl("http://localhost:5000/notificationHub?userId=user123")
    .WithAutomaticReconnect()
    .Build();

connection.On<object>("ReceiveNotification", (notification) =>
{
    Console.WriteLine($"Received notification: {notification}");
});

await connection.StartAsync();
await connection.InvokeAsync("SubscribeToUser", "user123");

// Keep connection open...

await connection.StopAsync();
```

---

## Kafka Integration

### Sending Messages to Kafka

Gửi message đến Kafka topic `notifications` để service tự động xử lý.

**Topic:** `notifications`

**Message Format:**
```json
{
  "type": 2,
  "userId": "user123",
  "email": "user@example.com",
  "phoneNumber": "+84123456789",
  "deviceToken": "firebase-token",
  "title": "Order Confirmation",
  "body": "Your order has been confirmed.",
  "data": {
    "orderId": "ORDER-456",
    "status": "confirmed"
  },
  "metadata": {
    "source": "order-service"
  }
}
```

### Python Producer Example

```python
from kafka import KafkaProducer
import json

producer = KafkaProducer(
    bootstrap_servers=['localhost:9092'],
    value_serializer=lambda v: json.dumps(v).encode('utf-8')
)

message = {
    "type": 2,
    "userId": "user123",
    "email": "user@example.com",
    "title": "Order Confirmation",
    "body": "Your order has been confirmed.",
    "data": {
        "orderId": "ORDER-456"
    }
}

producer.send('notifications', value=message)
producer.flush()
```

### Node.js Producer Example

```javascript
const { Kafka } = require('kafkajs');

const kafka = new Kafka({
  clientId: 'my-app',
  brokers: ['localhost:9092']
});

const producer = kafka.producer();

const run = async () => {
  await producer.connect();
  
  await producer.send({
    topic: 'notifications',
    messages: [
      {
        value: JSON.stringify({
          type: 2,
          userId: 'user123',
          email: 'user@example.com',
          title: 'Order Confirmation',
          body: 'Your order has been confirmed.',
          data: {
            orderId: 'ORDER-456'
          }
        })
      }
    ]
  });
  
  await producer.disconnect();
};

run();
```

---

## Health Check

**Endpoint:** `GET /health`

**Response:** `200 OK` (Healthy)
```json
{
  "status": "Healthy",
  "checks": [
    {
      "name": "mongodb",
      "status": "Healthy"
    },
    {
      "name": "redis",
      "status": "Healthy"
    },
    {
      "name": "kafka",
      "status": "Healthy"
    }
  ]
}
```

**Response:** `503 Service Unavailable` (Unhealthy)
```json
{
  "status": "Unhealthy",
  "checks": [
    {
      "name": "mongodb",
      "status": "Unhealthy",
      "description": "Connection timeout"
    }
  ]
}
```

---

## Prometheus Metrics

**Endpoint:** `GET /metrics`

Expose metrics trong Prometheus format để monitoring.

**Example Metrics:**
```
# HELP http_requests_total Total number of HTTP requests
# TYPE http_requests_total counter
http_requests_total{method="POST",endpoint="/api/notifications"} 1500

# HELP notification_sent_total Total notifications sent
# TYPE notification_sent_total counter
notification_sent_total{channel="firebase"} 800
notification_sent_total{channel="email"} 400

# HELP notification_failed_total Total failed notifications
# TYPE notification_failed_total counter
notification_failed_total{channel="firebase"} 20
```

---

## Error Handling

Tất cả API endpoints trả về các HTTP status codes chuẩn:

- `200 OK`: Request thành công
- `201 Created`: Resource đã được tạo
- `400 Bad Request`: Validation error hoặc invalid request
- `404 Not Found`: Resource không tồn tại
- `500 Internal Server Error`: Lỗi server

**Error Response Format:**
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Title": ["Title is required"],
    "Body": ["Body is required"]
  }
}
```

---

## Rate Limiting

*(Chưa implement, có thể thêm nếu cần)*

Suggested implementation:
- 100 requests/minute per IP
- 1000 requests/hour per user

---

## Best Practices

1. **Idempotency**: Sử dụng unique ID để tránh duplicate notifications
2. **Retry Logic**: Implement exponential backoff cho retries
3. **Error Handling**: Luôn handle errors gracefully
4. **Logging**: Log tất cả API calls cho troubleshooting
5. **Monitoring**: Monitor metrics và set up alerts
6. **Validation**: Validate input trước khi gửi request
7. **Connection Management**: Reuse SignalR connections, đừng tạo mới mỗi lần

---

## Testing với Postman

Import Postman collection (tạo file riêng nếu cần):

```json
{
  "info": {
    "name": "Notification Service API",
    "schema": "https://schema.getpostman.com/json/collection/v2.1.0/collection.json"
  },
  "item": [
    {
      "name": "Send Notification",
      "request": {
        "method": "POST",
        "url": "http://localhost:5000/api/notifications",
        "body": {
          "mode": "raw",
          "raw": "{\n  \"type\": 2,\n  \"channel\": 1,\n  \"userId\": \"user123\",\n  \"deviceToken\": \"test-token\",\n  \"title\": \"Test\",\n  \"body\": \"Test notification\"\n}"
        }
      }
    }
  ]
}
```
