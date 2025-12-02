# Script para ejecutar el Backend y Frontend simultáneamente

Write-Host "=== Iniciando Camilo Angel ===" -ForegroundColor Cyan
Write-Host ""

# Función para ejecutar comandos en nuevas ventanas de PowerShell
function Start-InNewWindow {
    param (
        [string]$Title,
        [string]$Command,
        [string]$Path
    )
    
    $fullCommand = "cd '$Path'; $Command; Read-Host 'Presiona Enter para cerrar'"
    Start-Process powershell -ArgumentList "-NoExit", "-Command", $fullCommand -WindowStyle Normal
}

# Obtener la ruta actual
$currentPath = Get-Location

# Iniciar Backend
Write-Host "Iniciando Backend API..." -ForegroundColor Yellow
$backendPath = Join-Path $currentPath "Perfiles.API"
Start-InNewWindow -Title "Backend API" -Command "dotnet run" -Path $backendPath

# Esperar 5 segundos para que el backend inicie
Write-Host "Esperando que el backend inicie..." -ForegroundColor Yellow
Start-Sleep -Seconds 5

# Iniciar Frontend
Write-Host "Iniciando Frontend..." -ForegroundColor Yellow
$frontendPath = Join-Path $currentPath "Perfiles.front"
Start-InNewWindow -Title "Frontend Blazor" -Command "dotnet run" -Path $frontendPath

Write-Host ""
Write-Host "=== Aplicación iniciada ===" -ForegroundColor Green
Write-Host ""
Write-Host "URLs de acceso:" -ForegroundColor Cyan
Write-Host "- API:      https://localhost:7298" -ForegroundColor White
Write-Host "- Swagger:  https://localhost:7298/swagger" -ForegroundColor White
Write-Host "- Frontend: https://localhost:7299" -ForegroundColor White
Write-Host ""
Write-Host "Presiona Ctrl+C en las ventanas de PowerShell para detener los servicios" -ForegroundColor Yellow
Write-Host ""
