# Start the frontend UI
Set-Location -Path "frontend"
Write-Host "Starting Ten4 Phone Forward UI..." -ForegroundColor Green
Write-Host "UI will be available at: http://localhost:5173" -ForegroundColor Cyan
Write-Host ""
Write-Host "Press Ctrl+C to stop the server" -ForegroundColor Yellow
Write-Host ""
npm run dev

