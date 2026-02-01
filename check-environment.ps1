Write-Host "=== Проверка окружения для TradeAutoService ===" -ForegroundColor Green

# Проверка .NET SDK
Write-Host "1. Проверка .NET SDK..." -ForegroundColor Yellow
dotnet --version

# Проверка проектов
Write-Host "`n2. Проверка структуры проектов..." -ForegroundColor Yellow
Get-ChildItem -Directory -Path "src" | ForEach-Object {
    Write-Host "  Найден проект: $_"
}

# Проверка NuGet пакетов
Write-Host "`n3. Проверка восстановления пакетов..." -ForegroundColor Yellow
dotnet restore TradeAutoService.sln

# Проверка сборки
Write-Host "`n4. Проверка сборки проекта..." -ForegroundColor Yellow
dotnet build TradeAutoService.sln --configuration Debug --no-restore

Write-Host "`n=== Проверка завершена ===" -ForegroundColor Green
