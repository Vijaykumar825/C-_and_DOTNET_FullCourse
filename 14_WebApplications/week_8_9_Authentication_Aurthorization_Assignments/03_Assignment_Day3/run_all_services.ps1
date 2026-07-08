$services = @("ApiGateway", "UserService", "ProductService", "OrderService", "PaymentService")

Write-Host "Starting all E-Commerce Microservices..." -ForegroundColor Green

foreach ($service in $services) {
    Write-Host "Starting $service..." -ForegroundColor Cyan
    Start-Process -FilePath "dotnet" -ArgumentList "run --project $service" -WindowStyle Normal
}

Write-Host "All services have been started in separate windows." -ForegroundColor Green
Write-Host "ApiGateway: http://localhost:5000"
Write-Host "UserService: http://localhost:5001"
Write-Host "ProductService: http://localhost:5002"
Write-Host "OrderService: http://localhost:5003"
Write-Host "PaymentService: http://localhost:5004"
