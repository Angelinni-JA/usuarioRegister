# Script para configurar la base de datos del proyecto Perfiles

Write-Host "=== Configuración de Base de Datos - Camilo Angel ===" -ForegroundColor Cyan
Write-Host ""

# Navegar a la carpeta del proyecto API
Set-Location -Path "Perfiles.API"

Write-Host "1. Instalando herramientas de Entity Framework..." -ForegroundColor Yellow
dotnet tool install --global dotnet-ef

Write-Host ""
Write-Host "2. Creando migración inicial..." -ForegroundColor Yellow
dotnet ef migrations add InitialCreate

Write-Host ""
Write-Host "3. Aplicando migración a la base de datos..." -ForegroundColor Yellow
dotnet ef database update

Write-Host ""
Write-Host "4. Creando carpeta para imágenes..." -ForegroundColor Yellow
$imagePath = "wwwroot\image"
if (!(Test-Path $imagePath)) {
    New-Item -ItemType Directory -Path $imagePath -Force
    Write-Host "Carpeta creada: $imagePath" -ForegroundColor Green
} else {
    Write-Host "La carpeta ya existe: $imagePath" -ForegroundColor Green
}

Write-Host ""
Write-Host "=== Configuración completada exitosamente ===" -ForegroundColor Green
Write-Host ""
Write-Host "Para ejecutar la aplicación:" -ForegroundColor Cyan
Write-Host "1. Backend:  cd Perfiles.API && dotnet run" -ForegroundColor White
Write-Host "2. Frontend: cd Perfiles.front && dotnet run" -ForegroundColor White
Write-Host ""
Write-Host "URLs:" -ForegroundColor Cyan
Write-Host "- API:      https://localhost:7298" -ForegroundColor White
Write-Host "- Swagger:  https://localhost:7298/swagger" -ForegroundColor White
Write-Host "- Frontend: https://localhost:7299" -ForegroundColor White
Write-Host ""

# Volver a la carpeta raíz
Set-Location -Path ".."
