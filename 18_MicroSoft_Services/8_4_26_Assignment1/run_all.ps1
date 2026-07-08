# PowerShell script to run all microservices

$services = @(
    "AuthService",
    "StudentService",
    "BatchService",
    "CourseService",
    "EnrollmentService",
    "TrainerService",
    "PaymentService",
    "APIGateway",
    "WebMVCApp"
)

foreach ($service in $services) {
    Write-Host "Starting $service..." -ForegroundColor Green
    Start-Process dotnet "run --project $service/$service.csproj" -NoNewWindow
}

Write-Host "All services started. API Gateway is at http://localhost:5000" -ForegroundColor Cyan
