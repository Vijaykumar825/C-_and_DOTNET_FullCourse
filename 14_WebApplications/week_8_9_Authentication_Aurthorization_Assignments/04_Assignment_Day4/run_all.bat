@echo off
echo Running InsureSure Microservices...

start cmd /k "cd ApiGateway && dotnet run --urls http://localhost:5000"
start cmd /k "cd IdentityService && dotnet run --urls http://localhost:5001"
start cmd /k "cd CustomerService && dotnet run --urls http://localhost:5002"
start cmd /k "cd PolicyService && dotnet run --urls http://localhost:5003"
start cmd /k "cd ClaimsService && dotnet run --urls http://localhost:5004"
start cmd /k "cd PaymentService && dotnet run --urls http://localhost:5005"
start cmd /k "cd NotificationService && dotnet run --urls http://localhost:5006"

echo All services started!
