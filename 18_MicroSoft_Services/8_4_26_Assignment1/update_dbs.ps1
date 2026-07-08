# PowerShell script to update all microservice databases

$services = @(
    "AuthService",
    "StudentService",
    "BatchService",
    "CourseService",
    "EnrollmentService",
    "TrainerService",
    "PaymentService"
)

foreach ($service in $services) {
    Write-Host "Updating database for $service..." -ForegroundColor Green
    dotnet ef database update --project "$service/$service.csproj"
}

Write-Host "All databases updated successfully!" -ForegroundColor Cyan
