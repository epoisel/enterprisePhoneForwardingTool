# Start the backend API
Set-Location -Path "backend\PhoneForwardAPI"
Write-Host "Starting Ten4 Phone Forward API..." -ForegroundColor Green
Write-Host "API will be available at: https://localhost:7000" -ForegroundColor Cyan
Write-Host "Swagger docs at: https://localhost:7000/swagger" -ForegroundColor Cyan
Write-Host ""
Write-Host "Press Ctrl+C to stop the server" -ForegroundColor Yellow
Write-Host ""
dotnet run

