# Build the solution
Write-Host "Building Notification Service..." -ForegroundColor Green
dotnet restore NotificationService.sln
dotnet build NotificationService.sln -c Release

if ($LASTEXITCODE -eq 0) {
    Write-Host "Build successful!" -ForegroundColor Green
} else {
    Write-Host "Build failed!" -ForegroundColor Red
    exit 1
}
