# Run the application with Docker Compose
Write-Host "Starting Notification Service with Docker Compose..." -ForegroundColor Green

# Stop and remove existing containers
docker-compose down

# Build and start services
docker-compose up --build -d

if ($LASTEXITCODE -eq 0) {
    Write-Host "`nServices started successfully!" -ForegroundColor Green
    Write-Host "`nAvailable endpoints:" -ForegroundColor Cyan
    Write-Host "  - API: http://localhost:5000" -ForegroundColor White
    Write-Host "  - Swagger: http://localhost:5000/swagger" -ForegroundColor White
    Write-Host "  - SignalR Hub: http://localhost:5000/notificationHub" -ForegroundColor White
    Write-Host "  - Health Check: http://localhost:5000/health" -ForegroundColor White
    Write-Host "  - Prometheus Metrics: http://localhost:5000/metrics" -ForegroundColor White
    Write-Host "  - Prometheus UI: http://localhost:9090" -ForegroundColor White
    Write-Host "  - Elasticsearch: http://localhost:9200" -ForegroundColor White
    Write-Host "`nTo view logs: docker-compose logs -f notification-service" -ForegroundColor Yellow
    Write-Host "To stop: docker-compose down" -ForegroundColor Yellow
} else {
    Write-Host "Failed to start services!" -ForegroundColor Red
    exit 1
}
